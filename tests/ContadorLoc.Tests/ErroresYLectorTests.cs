using ContadorLoc.Dominio;
using ContadorLoc.Infraestructura;
using Xunit;

namespace ContadorLoc.Tests;

public class ErroresYLectorTests
{
    // --- Errores al analizar el código ---

    [Fact] // CP-29
    public void LlaveSinAbrir_IndicaLaLinea()
    {
        var ex = Assert.Throws<ErrorDeConteoException>(() => Utilidades.Contar("}"));
        Assert.Contains("línea 1", ex.Message);
    }

    [Fact] // CP-30
    public void LlavesSinCerrar_LanzaError()
    {
        var ex = Assert.Throws<ErrorDeConteoException>(() => Utilidades.Contar("class A\n{"));
        Assert.Contains("llaves sin cerrar", ex.Message);
    }

    [Fact] // CP-31
    public void ComentarioDeBloqueSinCerrar_LanzaError()
    {
        var ex = Assert.Throws<ErrorDeConteoException>(() => Utilidades.Contar("/* abc"));
        Assert.Contains("comentario de bloque", ex.Message);
    }

    [Fact] // CP-32
    public void TextoLiteralSinCerrar_LanzaError()
    {
        var ex = Assert.Throws<ErrorDeConteoException>(() => Utilidades.Contar("var s = @\"abc"));
        Assert.Contains("texto literal", ex.Message);
    }

    // --- Lectura del archivo ---

    [Fact] // CP-33
    public void Leer_ExtensionDistintaDeCs_LanzaError()
    {
        var ex = Assert.Throws<ErrorDeConteoException>(() => LectorArchivoFuente.Leer("datos.txt"));
        Assert.Contains(".cs", ex.Message);
    }

    [Fact] // CP-34
    public void Leer_ArchivoInexistente_LanzaError()
    {
        var ruta = "no-existe-" + Guid.NewGuid().ToString("N") + ".cs";
        var ex = Assert.Throws<ErrorDeConteoException>(() => LectorArchivoFuente.Leer(ruta));
        Assert.Contains("no encontrado", ex.Message);
    }

    [Fact] // CP-35
    public void Leer_ArchivoVacioOEnBlanco_LanzaError()
    {
        using var vacio = new Utilidades.ArchivoTemporal(".cs");
        using var enBlanco = new Utilidades.ArchivoTemporal(".cs", "", "   ");

        Assert.Contains("no contiene código",
            Assert.Throws<ErrorDeConteoException>(() => LectorArchivoFuente.Leer(vacio.Ruta)).Message);
        Assert.Contains("no contiene código",
            Assert.Throws<ErrorDeConteoException>(() => LectorArchivoFuente.Leer(enBlanco.Ruta)).Message);
    }

    [Fact] // CP-36
    public void Leer_MasDeDiezMilLineas_LanzaError()
    {
        using var archivo = new Utilidades.ArchivoTemporal(".cs", Enumerable.Repeat("int x;", 10_001).ToArray());
        var ex = Assert.Throws<ErrorDeConteoException>(() => LectorArchivoFuente.Leer(archivo.Ruta));
        Assert.Contains("supera", ex.Message);
    }

    [Fact] // CP-37
    public void Leer_ArchivoValido_DevuelveSusLineas()
    {
        string[] lineas = LectorArchivoFuente.Leer(Utilidades.RutaEjemplo);
        Assert.Equal(41, lineas.Length);
        Assert.Equal("using System;", lineas[0]);
    }
}
