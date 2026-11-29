# Cómo hacer la fase 5 (Pruebas) — Programa 2

1. Inicia el cronómetro de **Pruebas**.
2. Revisa `casos-de-prueba.md` contra tus requisitos y tu estándar de conteo. Diseñar los casos es parte de esta fase.
3. Escribe el proyecto de pruebas en `tests/ContadorLoc.Tests/`. Necesita que exista `datos/Ejemplo.cs` en la raíz del proyecto.
4. Ejecuta: `dotnet test tests/ContadorLoc.Tests`
5. Anota en la tabla de ejecuciones cuántas pasaron y cuántas fallaron.
6. Por cada **causa** de falla, registra un defecto en PSP Tracker (inyección: la fase donde lo cometiste, normalmente Código; eliminación: Pruebas; tipo por causa; tiempo de corrección).
7. Corrige un defecto a la vez y vuelve a ejecutar, hasta que todo pase.
8. Detén el cronómetro y haz el commit: `pruebas: casos CP-01 a CP-43 pasando`.

## Reglas
- Varias pruebas que fallan por la misma causa son **un** defecto.
- Si la corrección de un defecto crea otro, es un defecto nuevo, con **Fix Ref** al anterior.
- **No cambies el resultado esperado** para que una prueba pase. Primero decide quién está mal: el código, la prueba o el estándar. Un error en el código de prueba también es un defecto.
- Si descubres un error de diseño, sigues en Pruebas: defecto inyectado en Diseño y eliminado en Pruebas.
- No mezcles fases: no reinicies los cronómetros de Código ni de Diseño.
- Si todo pasa a la primera, registras 0 defectos de esta fase.
- Si cambias una regla del estándar de conteo, es un cambio de requisitos: se anota, y se ajustan los casos afectados.

## Dónde esperar fallas
Los casos que más pueden fallar son los de estructura (CP-18 a CP-28), porque ahí está la lógica más delicada: la pila de bloques, la detección de métodos y los atributos y comentarios sobre la firma.
