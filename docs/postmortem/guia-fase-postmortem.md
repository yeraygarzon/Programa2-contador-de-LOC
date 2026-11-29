# Cómo hacer la fase 6 (Postmortem) — Programa 2

Aquí los datos que registraste se convierten en aprendizaje. Todo sale de **tus** registros de PSP Tracker, no de memoria y no de los números de ejemplo.

## Pasos
1. Inicia el cronómetro de **Postmortem**.
2. **Tiempos:** copia los totales por fase del Time Log a la columna "Real" de `docs/planeacion/estimacion.md` y a la tabla 1 de `postmortem.md`.
3. **Defectos:** cuenta los del Defect Log y llena las tablas 2 y 3. Revisa que cada defecto tenga fase de inyección, fase de eliminación, tipo y tiempo de corrección.
4. **Tamaño:** compila en Release y corre `bash herramientas/medir-loc.sh` (o `powershell -File herramientas\medir-loc.ps1` en Windows). Mide solo `src/`; el código de pruebas se reporta aparte. Llena la tabla 4.
5. **Cálculos:** completa la tabla 5.
6. **PIP:** escribe la propuesta de mejora (tabla 6). Parte de **un** problema que veas en tus propios datos.
7. Sincroniza con PSP Monitor. El cumplimiento debe ser de al menos 80 %.
8. Revisa la lista de verificación y los errores frecuentes de tu guía antes de entregar.
9. Detén el cronómetro y haz el commit: `postmortem: tiempos, defectos, tamano y PIP`.

## Reglas
- El tiempo del Postmortem también se registra hasta que cierres.
- No cambies el plan para que se parezca al real. La columna "Plan" no se toca.
- Un defecto es cualquier error que hubo que corregir, aunque tarde 1 minuto. Si una corrección arregla varios mensajes, es uno solo.
- Mide el tamaño con **tu** contador y con **tu** estándar de conteo. Si el resultado de un archivo te parece raro, compruébalo a mano con un archivo pequeño antes de reportarlo.
- No hace falta que los números sean buenos. Hace falta que sean reales.

## Qué mirar en tus datos para escribir el PIP
- ¿En qué fase inyectaste más defectos? Normalmente es Código.
- ¿Cuánto cuesta corregir un defecto en cada fase de eliminación? (tabla 3). Si corregir en Pruebas cuesta mucho más que en Compilación, el aprendizaje es detectar antes.
- ¿Qué tipo de defecto se repite?
- ¿Tu estimación de tamaño o de tiempo se desvió mucho? ¿Hacia qué lado?
