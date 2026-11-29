# Postmortem — Programa 2 (Contador de LOC)

Estudiante: ______________  Fecha: ______________

## 1. Tiempos por fase (minutos)

| Fase | Plan | Real | Diferencia | % de diferencia |
|---|---|---|---|---|
| Planeación | 30 | | | |
| Diseño | 60 | | | |
| Código | 80 | | | |
| Compilación | 15 | | | |
| Pruebas | 70 | | | |
| Postmortem | 30 | | | |
| Subtotal | 285 | | | |
| Contingencia 10 % | 29 | — | — | — |
| **Total** | **314** | | | |

Si cambiaste los minutos del plan, usa los que escribiste en PSP Tracker antes de empezar el Diseño.

**Error de estimación de tiempo** = (Real total − Plan total) / Plan total = ______ %

## 2. Defectos (Defect Log)

| # | Fase de inyección | Fase de eliminación | Tipo | Tiempo de corrección (min) | Fix Ref | Descripción corta |
|---|---|---|---|---|---|---|
| D1 | | | | | | |
| D2 | | | | | | |

Total de defectos: ____

| Fase | Inyectados | % | Eliminados | % |
|---|---|---|---|---|
| Planeación | | | | |
| Diseño | | | | |
| Código | | | | |
| Compilación | | | | |
| Pruebas | | | | |

## 3. Costo de corregir según la fase donde se eliminan

| Fase de eliminación | Defectos | Tiempo total (min) | Minutos por defecto |
|---|---|---|---|
| Diseño | | | |
| Código | | | |
| Compilación | | | |
| Pruebas | | | |

## 4. Tamaño del programa (LOC de `src/`, medidas con tu contador)

| Archivo | LOC |
|---|---|
| src/Aplicacion/Programa.cs | 23 |
| src/Dominio/ClasificadorDeEncabezados.cs | 78 |
| src/Dominio/ClasificadorDeLineas.cs | 138 |
| src/Dominio/ContadorDeLoc.cs | 46 |
| src/Dominio/DetectorDeEstructura.cs | 155 |
| src/Dominio/ErrorDeConteoException.cs | 7 |
| src/Dominio/Modelos.cs | 17 |
| src/Infraestructura/LectorArchivoFuente.cs | 27 |
| src/Presentacion/ConsolaUI.cs | 38 |
| **Total** | **529** |

LOC del código de pruebas (aparte): **331**

La medición se ejecutó en Release con el contador del proyecto. Como el entorno no tiene instalado el runtime .NET 8, se usó `DOTNET_ROLL_FORWARD=Major` para ejecutar la aplicación `net8.0` con el runtime disponible.

Ajusta la lista si tus archivos son otros.

## 5. Cálculos

| Medida | Fórmula | Resultado |
|---|---|---|
| Error de estimación de tamaño | (LOC real − LOC estimadas) / LOC estimadas | |
| Productividad | LOC reales / (minutos reales totales / 60) | LOC/h |
| Densidad de defectos | defectos totales / (LOC reales / 1000) | defectos/KLOC |
| Defectos por hora | defectos totales / (minutos reales totales / 60) | |
| % de tiempo en Pruebas | minutos de Pruebas / minutos reales totales | |

LOC estimadas en la Planeación: ______

## 6. Propuesta de mejora del proceso (PIP)

| Campo | Contenido |
|---|---|
| **Problema** (con un dato medido) | |
| **Causa que identificas** | |
| **Acción concreta** (qué vas a hacer distinto, en qué fase) | |
| **Meta numérica** | |
| **Cómo la vas a verificar** (qué registro la mostrará) | |
| **Se aplica desde** | |

Una buena PIP tiene un problema medido, una acción concreta y una meta con número. "Ser más cuidadoso" no es una PIP.

## 7. Lecciones

- Lo que salió bien:
- Lo que salió mal:
- Lo que haría distinto en el próximo programa:

## 8. Lista de salida

- [ ] "Real" llena en `estimacion.md` con el Time Log
- [ ] Tablas 1 a 5 completas
- [ ] PIP con problema medido, acción concreta y meta numérica
- [ ] Sincronizado con PSP Monitor, cumplimiento de al menos 80 %
- [ ] Lista de verificación y errores frecuentes de la guía revisados
- [ ] Cronómetro de Postmortem detenido
- [ ] Commit: `postmortem: tiempos, defectos, tamano y PIP`
