using System.Diagnostics;
using System.Globalization;
using ContadorLoc.Aplicacion;
using ContadorLoc.Dominio;
using ContadorLoc.Infraestructura;
using Xunit;

namespace ContadorLoc.Tests;

// Las pruebas que redirigen la consola van en una colección para que no corran en paralelo.
[Collection("Consola")]
public class ProgramaYRendimientoTests
{
    [Fact] // CP-38
    public void Rendimiento_DiezMilLineas_MenosDeUnSegundo()
    {
        var lineas = new List<string>();
        for (int i = 0; i < 2000; i++)
        {
            lineas.AddRange(new[] { $"class C{i}", "{", "    void M() { }", "}", "" });
        }
        using var archivo = new Utilidades.ArchivoTemporal(".cs", lineas.ToArray());

        var reloj = Stopwatch.StartNew();
        var resultado = ContadorDeLoc.Contar(LectorArchivoFuente.Leer(archivo.Ruta));
        reloj.Stop();

        Assert.Equal(8000, resultado.TotalLoc);
        Assert.Equal(2000, resultado.Clases.Count);
        Assert.Equal(2000, resultado.Metodos.Count);
        Assert.True(reloj.ElapsedMilliseconds < 1000, $"Tardó {reloj.ElapsedMilliseconds} ms");
    }

    [Fact] // CP-39
    public void DosEjecuciones_DanElMismoResultado()
    {
        string primero = Utilidades.Resumen(Utilidades.ContarEjemplo());
        string segundo = Utilidades.Resumen(Utilidades.ContarEjemplo());
        Assert.Equal(primero, segundo);
    }

    [Fact] // CP-40
    public void Programa_ArchivoValido_MuestraTablasYTotalesYDevuelveCero()
    {
        (int codigo, string salida, _) = EjecutarPrograma(Utilidades.RutaEjemplo);

        Assert.Equal(0, codigo);
        Assert.Contains("Calculadora.Sumar", salida);
        Assert.Contains("Clases = 2", salida);
        Assert.Contains("Métodos = 5", salida);
        Assert.Contains("Total LOC = 30", salida);
    }

    [Fact] // CP-41
    public void Programa_ArchivoInexistente_MuestraErrorYDevuelveUno()
    {
        (int codigo, _, string error) = EjecutarPrograma("no-existe-" + Guid.NewGuid().ToString("N") + ".cs");

        Assert.Equal(1, codigo);
        Assert.StartsWith("Error:", error);
    }

    [Fact] // CP-42
    public void Programa_ArchivoVacio_MuestraErrorYDevuelveUno()
    {
        using var archivo = new Utilidades.ArchivoTemporal(".cs");

        (int codigo, _, string error) = EjecutarPrograma(archivo.Ruta);

        Assert.Equal(1, codigo);
        Assert.StartsWith("Error:", error);
    }

    [Fact] // CP-43
    public void Programa_LaSalidaNoDependeDeLaCultura()
    {
        var anterior = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
            string conInvariante = EjecutarPrograma(Utilidades.RutaEjemplo).salida;
            CultureInfo.CurrentCulture = new CultureInfo("es-CO");
            string conEsCo = EjecutarPrograma(Utilidades.RutaEjemplo).salida;
            Assert.Equal(conInvariante, conEsCo);
        }
        finally
        {
            CultureInfo.CurrentCulture = anterior;
        }
    }

    private static (int codigo, string salida, string error) EjecutarPrograma(string ruta)
    {
        var salidaOriginal = Console.Out;
        var errorOriginal = Console.Error;
        var salida = new StringWriter();
        var error = new StringWriter();
        Console.SetOut(salida);
        Console.SetError(error);
        try
        {
            int codigo = Programa.Main(new[] { ruta });
            return (codigo, salida.ToString(), error.ToString());
        }
        finally
        {
            Console.SetOut(salidaOriginal);
            Console.SetError(errorOriginal);
        }
    }
}
