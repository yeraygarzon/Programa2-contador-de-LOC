using ContadorLoc.Dominio;

namespace ContadorLoc.Tests;

/// <summary>Ayudas compartidas por las pruebas.</summary>
internal static class Utilidades
{
    public static string RutaEjemplo => Path.Combine(AppContext.BaseDirectory, "datos", "Ejemplo.cs");

    /// <summary>Cuenta un texto cuyas líneas se separan con \n.</summary>
    public static ResultadoConteo Contar(string codigo) => ContadorDeLoc.Contar(codigo.Split('\n'));

    public static ResultadoConteo ContarEjemplo() => ContadorDeLoc.Contar(File.ReadAllLines(RutaEjemplo));

    public static (string Nombre, int Loc)[] Clases(ResultadoConteo r) =>
        r.Clases.Select(c => (c.Nombre, c.Loc)).ToArray();

    public static (string Clase, string Nombre, int Loc)[] Metodos(ResultadoConteo r) =>
        r.Metodos.Select(m => (m.Clase, m.Nombre, m.Loc)).ToArray();

    /// <summary>Convierte un resultado en texto para compararlo con otro.</summary>
    public static string Resumen(ResultadoConteo r) =>
        string.Join("|", r.Clases.Select(c => $"{c.Nombre}:{c.Loc}:{c.CantidadMetodos}"))
        + "#" + string.Join("|", r.Metodos.Select(m => $"{m.Clase}.{m.Nombre}:{m.Loc}"))
        + "#" + r.TotalLoc;

    /// <summary>Crea un archivo temporal con las líneas dadas y lo borra al hacer Dispose.</summary>
    public sealed class ArchivoTemporal : IDisposable
    {
        public string Ruta { get; }

        public ArchivoTemporal(string extension, params string[] lineas)
        {
            Ruta = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N") + extension);
            File.WriteAllLines(Ruta, lineas);
        }

        public void Dispose()
        {
            if (File.Exists(Ruta))
            {
                File.Delete(Ruta);
            }
        }
    }
}
