# Casos de prueba — Programa 2 (Contador de LOC)

Verifica que cada caso cubra un requisito de tu `requisitos.md` y una regla de tu estándar de conteo (E1 a E10). Si tu estándar es otro, cambia los casos afectados, no el estándar.

Los resultados esperados de los casos 18 a 28 se calcularon a mano con el estándar. Después los comparé con una implementación aparte del pseudocódigo y coinciden.

| ID | Requisito / regla | Qué verifica | Entrada | Resultado esperado |
|---|---|---|---|---|
| CP-01 | RF-02 | Total del programa | datos/Ejemplo.cs | Total LOC = 30 |
| CP-02 | RF-03 | LOC por clase | datos/Ejemplo.cs | Calculadora 19; Mensajes 7 |
| CP-03 | RF-04 | LOC por método | datos/Ejemplo.cs | Calculadora 4, Sumar 5, Doble 1, Url 4, Saludar 4 |
| CP-04 | RF-05 | Cantidades | datos/Ejemplo.cs | 2 clases, 5 métodos; métodos por clase 4 y 1 |
| CP-05 | E1 | Líneas en blanco no cuentan | (blanco), espacios, `int x;` | 1 |
| CP-06 | E2 | Comentarios `//` y `///` no cuentan | `// hola`, `/// doc`, `int x;` | 1 |
| CP-07 | E3 | Bloque `/* */` de varias líneas no cuenta | `/* a`, `b`, `c */`, `int x;` | 1 |
| CP-08 | E3 | Bloque en una sola línea no cuenta | `/* a */` | 0 |
| CP-09 | E3 | Código después del cierre del bloque sí cuenta | `/* a */ int x;` | 1 |
| CP-10 | E4 | Código con comentario al final cuenta 1 | `int x; // c` | 1 |
| CP-11 | E5 | Llaves solas cuentan | `class A`, `{`, `}` | 3 |
| CP-12 | E6 | `using`, `namespace` y atributos cuentan | `using System;`, `namespace N;`, `[Obsolete]`, `class A { }` | 4 |
| CP-13 | E7 | Sentencia en varias líneas: cada línea cuenta | `int x =`, `1 +`, `2;` | 3 |
| CP-14 | E8 | `//` dentro de un texto no es comentario | `var u = "http://x";` | 1 |
| CP-15 | E8 | `/*` dentro de un texto no abre un bloque | `var s = "/* no";`, `int y;` | 2 (sin error) |
| CP-16 | E9 | Texto `@"..."` de varias líneas: todas cuentan | 5 líneas con un blanco y un `//` dentro del texto | 5 |
| CP-17 | E10 | Directivas `#region` cuentan | `#region R`, `class A { }`, `#endregion` | 3 |
| CP-18 | RF-04 | Método con cuerpo `=>` | clase A con `int D(int x) => x * 2;` | A.D = 1; clase A = 4 |
| CP-19 | P5 | Propiedades no son métodos | clase con `P { get; set; }` y `Q => 5;` | 0 métodos; clase A = 5 |
| CP-20 | RF-04 | Constructor y operador son métodos | `public A() { }` y `operator +(...) => a;` | A.A = 1; A.operator + = 1 |
| CP-21 | RF-04 | Atributo sobre el método no suma a su LOC | `[Fact]` + `void M()` + `{` + `}` | M = 3; clase = 7 |
| CP-22 | E2 | Comentario sobre el método no suma | `// c` + `void M() { }` | M = 1; clase = 4 |
| CP-23 | RF-03 | Clases anidadas | A que contiene B que contiene M | A = 7; A.B = 4; método de A.B = 1 |
| CP-24 | RF-03 | `where T : class` no crea una clase | método `M<T>() where T : class`; clase `G<T> where T : class` | solo clase A (y M = 3); clase G = 3 |
| CP-25 | RF-04 | Lambda y función local quedan dentro del método | `M` con lambda y función local | 1 método: M = 5 |
| CP-26 | RF-04 | Interfaz sin cuerpo no cuenta como método | `interface I { void F(); }` | I = 4; 0 métodos |
| CP-27 | RF-03 | `struct`, `enum` y `record` son clases | `struct S`, `enum E`, `record R` | 3 clases de 1 LOC |
| CP-28 | RF-02 | Llaves en comentarios y textos no cambian la estructura | `// }` y `"}"` dentro de la clase | clase A = 4; sin error |
| CP-29 | RF-07 | `}` sin abrir | `}` | Error con `línea 1` |
| CP-30 | RF-07 | Llaves sin cerrar | `class A`, `{` | Error `llaves sin cerrar` |
| CP-31 | RF-07 | Comentario de bloque sin cerrar | `/* abc` | Error `comentario de bloque` |
| CP-32 | RF-07 | Texto literal sin cerrar | `var s = @"abc` | Error `texto literal` |
| CP-33 | RF-07 | Extensión distinta de `.cs` | `datos.txt` | Error `.cs` |
| CP-34 | RF-07 | Archivo inexistente | ruta que no existe | Error `no encontrado` |
| CP-35 | RF-07 | Archivo vacío o en blanco | archivo sin líneas; archivo con líneas en blanco | Error `no contiene código` (ambos) |
| CP-36 | P6 | Más de 10 000 líneas | 10 001 líneas | Error `supera` |
| CP-37 | RF-01 | Leer archivo válido | datos/Ejemplo.cs | 41 líneas; la primera es `using System;` |
| CP-38 | RNF-01 | Rendimiento con 10 000 líneas | 2000 clases de 5 líneas | Total 8000, 2000 clases, 2000 métodos, en menos de 1 s |
| CP-39 | RNF-02 | Mismo resultado en cada ejecución | datos/Ejemplo.cs dos veces | Resultados idénticos |
| CP-40 | RF-01 RF-05 | Programa completo, archivo válido | datos/Ejemplo.cs | Código 0; tablas y `Clases = 2`, `Métodos = 5`, `Total LOC = 30` |
| CP-41 | RF-07 | Programa completo, archivo inexistente | ruta que no existe | Código 1; mensaje que empieza con `Error:` |
| CP-42 | RF-07 | Programa completo, archivo vacío | archivo sin líneas | Código 1; mensaje que empieza con `Error:` |
| CP-43 | RNF-04 | La salida no depende de la cultura | datos/Ejemplo.cs con cultura invariante y es-CO | Salidas idénticas |

Cada fila de la prueba `Estandar_TotalLoc` (CP-05 a CP-17) es un caso distinto.

## Registro de ejecuciones
Una fila por cada `dotnet test`.

| # | Hora | Pasaron | Fallaron | Defectos registrados |
|---|---|---|---|---|
| 1 | 19:33 UTC | 0 | 0 (no ejecutadas; error de compilación) | Defecto 1: faltaba importar `Xunit` en los archivos de pruebas |
| 2 | 19:34 UTC | 0 | 0 (no ejecutadas; faltaba el runtime .NET 8) | Ninguno |
| 3 | 19:34 UTC | 43 | 0 | Defecto 1 corregido |

La tercera ejecución usó `DOTNET_ROLL_FORWARD=Major dotnet test tests/ContadorLoc.Tests`, porque el entorno solo tenía instalados los runtimes .NET 9 y 10; el proyecto se mantuvo en `net8.0`.
