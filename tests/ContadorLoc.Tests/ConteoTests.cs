using Xunit;

namespace ContadorLoc.Tests;

public class ConteoTests
{
    // --- Valores conocidos: datos/Ejemplo.cs ---

    [Fact] // CP-01
    public void Ejemplo_TotalEs30() =>
        Assert.Equal(30, Utilidades.ContarEjemplo().TotalLoc);

    [Fact] // CP-02
    public void Ejemplo_LocPorClase()
    {
        var r = Utilidades.ContarEjemplo();
        Assert.Equal(new[] { ("Calculadora", 19), ("Mensajes", 7) }, Utilidades.Clases(r));
    }

    [Fact] // CP-03
    public void Ejemplo_LocPorMetodo()
    {
        var r = Utilidades.ContarEjemplo();
        var esperado = new[]
        {
            ("Calculadora", "Calculadora", 4),
            ("Calculadora", "Sumar", 5),
            ("Calculadora", "Doble", 1),
            ("Calculadora", "Url", 4),
            ("Mensajes", "Saludar", 4)
        };
        Assert.Equal(esperado, Utilidades.Metodos(r));
    }

    [Fact] // CP-04
    public void Ejemplo_TotalesYMetodosPorClase()
    {
        var r = Utilidades.ContarEjemplo();
        Assert.Equal(2, r.Clases.Count);
        Assert.Equal(5, r.Metodos.Count);
        Assert.Equal(new[] { 4, 1 }, r.Clases.Select(c => c.CantidadMetodos).ToArray());
    }

    // --- Reglas del estándar de conteo (E1 a E10). Las líneas se separan con \n ---

    [Theory]
    [InlineData("CP-05 E1 blancos", "\n   \nint x;", 1)]
    [InlineData("CP-06 E2 comentarios de línea", "// hola\n/// doc\nint x;", 1)]
    [InlineData("CP-07 E3 bloque de varias líneas", "/* a\nb\nc */\nint x;", 1)]
    [InlineData("CP-08 E3 bloque en una línea", "/* a */", 0)]
    [InlineData("CP-09 E3 código después del bloque", "/* a */ int x;", 1)]
    [InlineData("CP-10 E4 comentario al final", "int x; // c", 1)]
    [InlineData("CP-11 E5 llaves solas", "class A\n{\n}", 3)]
    [InlineData("CP-12 E6 using, namespace y atributo", "using System;\nnamespace N;\n[Obsolete]\nclass A { }", 4)]
    [InlineData("CP-13 E7 sentencia en varias líneas", "int x =\n    1 +\n    2;", 3)]
    [InlineData("CP-14 E8 // dentro de un texto", "var u = \"http://x\";", 1)]
    [InlineData("CP-15 E8 /* dentro de un texto", "var s = \"/* no\";\nint y;", 2)]
    [InlineData("CP-16 E9 texto literal de varias líneas", "var s = @\"a\n\n// b\nc\";\nint z;", 5)]
    [InlineData("CP-17 E10 directivas", "#region R\nclass A { }\n#endregion", 3)]
    public void Estandar_TotalLoc(string caso, string codigo, int esperado)
    {
        int real = Utilidades.Contar(codigo).TotalLoc;
        Assert.True(real == esperado, $"{caso}: esperado {esperado}, real {real}");
    }

    // --- Detección de clases y métodos ---

    [Fact] // CP-18
    public void Metodo_ConCuerpoDeExpresion()
    {
        var r = Utilidades.Contar("class A\n{\n    int D(int x) => x * 2;\n}");
        Assert.Equal(new[] { ("A", "D", 1) }, Utilidades.Metodos(r));
        Assert.Equal(new[] { ("A", 4) }, Utilidades.Clases(r));
    }

    [Fact] // CP-19
    public void Propiedades_NoSonMetodos()
    {
        var r = Utilidades.Contar("class A\n{\n    public int P { get; set; }\n    public int Q => 5;\n}");
        Assert.Empty(r.Metodos);
        Assert.Equal(new[] { ("A", 5) }, Utilidades.Clases(r));
    }

    [Fact] // CP-20
    public void ConstructorYOperador_SonMetodos()
    {
        var r = Utilidades.Contar(
            "class A\n{\n    public A() { }\n    public static A operator +(A a, A b) => a;\n}");
        Assert.Equal(new[] { ("A", "A", 1), ("A", "operator +", 1) }, Utilidades.Metodos(r));
    }

    [Fact] // CP-21
    public void AtributoSobreMetodo_NoSumaASuLoc()
    {
        var r = Utilidades.Contar("class A\n{\n    [Fact]\n    void M()\n    {\n    }\n}");
        Assert.Equal(new[] { ("A", "M", 3) }, Utilidades.Metodos(r));
        Assert.Equal(new[] { ("A", 7) }, Utilidades.Clases(r));
    }

    [Fact] // CP-22
    public void ComentarioSobreMetodo_NoSumaASuLoc()
    {
        var r = Utilidades.Contar("class A\n{\n    // c\n    void M() { }\n}");
        Assert.Equal(new[] { ("A", "M", 1) }, Utilidades.Metodos(r));
        Assert.Equal(new[] { ("A", 4) }, Utilidades.Clases(r));
    }

    [Fact] // CP-23
    public void ClasesAnidadas_SeReportanComoExternaInterna()
    {
        var r = Utilidades.Contar("class A\n{\n    class B\n    {\n        void M() { }\n    }\n}");
        Assert.Equal(new[] { ("A", 7), ("A.B", 4) }, Utilidades.Clases(r));
        Assert.Equal(new[] { ("A.B", "M", 1) }, Utilidades.Metodos(r));
    }

    [Fact] // CP-24
    public void GenericosConWhereClass_NoConfundenElTipo()
    {
        var metodo = Utilidades.Contar("class A\n{\n    void M<T>() where T : class\n    {\n    }\n}");
        Assert.Equal(new[] { ("A", 6) }, Utilidades.Clases(metodo));
        Assert.Equal(new[] { ("A", "M", 3) }, Utilidades.Metodos(metodo));

        var clase = Utilidades.Contar("class G<T> where T : class\n{\n}");
        Assert.Equal(new[] { ("G", 3) }, Utilidades.Clases(clase));
    }

    [Fact] // CP-25
    public void LambdaYFuncionLocal_QuedanDentroDelMetodo()
    {
        var codigo = "class A\n{\n    void M()\n    {\n        Func<int,int> f = x => { return x; };\n"
                   + "        int L() { return 1; }\n    }\n}";
        var r = Utilidades.Contar(codigo);
        Assert.Equal(new[] { ("A", "M", 5) }, Utilidades.Metodos(r));
    }

    [Fact] // CP-26
    public void InterfazSinCuerpo_NoCuentaComoMetodo()
    {
        var r = Utilidades.Contar("interface I\n{\n    void F();\n}");
        Assert.Equal(new[] { ("I", 4) }, Utilidades.Clases(r));
        Assert.Empty(r.Metodos);
    }

    [Fact] // CP-27
    public void StructEnumYRecord_SonClases()
    {
        var r = Utilidades.Contar("struct S { }\nenum E { A, B }\nrecord R(int X) { }");
        Assert.Equal(new[] { ("S", 1), ("E", 1), ("R", 1) }, Utilidades.Clases(r));
        Assert.Empty(r.Metodos);
    }

    [Fact] // CP-28
    public void LlavesEnComentariosYTextos_NoAlteranLaEstructura()
    {
        var r = Utilidades.Contar("class A\n{\n    // }\n    string s = \"}\";\n}");
        Assert.Equal(new[] { ("A", 4) }, Utilidades.Clases(r));
        Assert.Empty(r.Metodos);
    }
}
