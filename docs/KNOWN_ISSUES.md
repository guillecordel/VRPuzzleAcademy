# Incidencias conocidas

## K-001 — USB y Quest no accesibles desde este sandbox

- Fecha: 2026-10-30
- Fase: M0/M2
- Reproducción: dentro del sandbox `adb devices -l` no iniciaba el daemon por acceso al socket/USB. Repetido fuera del sandbox el 2026-10-30, ADB muestra `List of devices attached` sin entradas.
- Severidad: Bloqueante para instalar el APK y verificar Quest.
- Estado: Abierta.
- Resolución: Conectar Quest 2 con cable de datos, habilitar Developer Mode y aceptar el diálogo de depuración USB; repetir `adb devices -l`. No modificar reglas/permisos del sistema sin diagnóstico y autorización.

## K-002 — Artefactos gráficos de Scene View sin captura reproducible

- Fecha: 2026-10-30
- Fase: M1/M2
- Reproducción: el usuario observa artefactos en Scene View; no se recibió captura ni secuencia exacta. El log del Editor identifica renderer Mesa Intel ADL GT2 / OpenGL 4.6 y un fallback de threading no soportado por OpenGL. No aparecen errores de shader en las líneas consultadas; no hay evidencia suficiente para atribuirlo a URP, shader, GPU o driver.
- Severidad: Media; afecta a la edición/inspección visual, no está confirmado en el build.
- Estado: Abierta, diagnóstico no concluyente.
- Resolución: Capturar Scene View y Game View, indicar si el artefacto persiste tras recompilar shader/abrir escena y revisar Editor.log. No se modificaron drivers ni configuración del sistema.

## K-003 — Escena no configurada para XR Android hasta ejecutar menú

- Fecha: 2026-10-30
- Fase: M2
- Reproducción: `MainScene` tenía solo un GameObject placeholder, cámara sin `TrackedPoseDriver`, ningún XROrigin/interactor de manos, y un `GraphicRaycaster` estándar. Existía `OpenXRLoader.asset`, pero no configuración XR Management Android; features Meta Quest y Hand Tracking apagadas.
- Severidad: Bloqueante para build VR.
- Estado: Automatización añadida; la configuración persistida está pendiente de ejecutar en Unity.
- Resolución: Importar samples oficiales XRI 3.3.2 y ejecutar los menús descritos en `docs/TEST_PLAN_M1_M2.md`.

## K-004 — No hay aceptación física de manos

- Fecha: 2026-10-30
- Fase: M2
- Reproducción: no se dispone de resultado de APK instalado/ejecutado en Quest 2.
- Severidad: Gate de aceptación M2 abierto.
- Estado: Pendiente.
- Resolución: Seguir la prueba manual de cabeza, ambas manos y botón con índice descrita en el plan de pruebas. No inferir resultado desde Editor o compilación.

## K-005 — `OpenXRFeature` no se resolvía en el script de configuración

- Fecha: 2026-10-30
- Fase: M2
- Reproducción: Unity reportó `QuestHandsSetup.cs(144,40): error CS0246: The type or namespace name 'OpenXRFeature' could not be found` en la firma de `SetEnabled`.
- Severidad: Bloqueante para compilar los comandos de configuración XR.
- Causa: el script usaba `OpenXRFeature` desde `UnityEngine.XR.OpenXR.Features`, pero faltaba el `using` de ese namespace. `com.unity.xr.openxr` 1.15.1 sí estaba fijado en `Packages/manifest.json`, resuelto en `packages-lock.json` y presente en `Library/PackageCache`; no había `.asmdef` del proyecto que requiriera referencia manual.
- Estado: Corregida en código; falta confirmar la recarga/Console del Editor activo.
- Resolución: añadido `using UnityEngine.XR.OpenXR.Features;`. La compilación con Roslyn y response files de Unity detectó además que `Sample.FindByPackage` devuelve `IEnumerable<Sample>` y que `Sample` es un struct; se corrigieron la firma del helper y la comprobación de ausencia. Se migraron también APIs obsoletas a `NamedBuildTarget.Android` y `TMP_Text.textWrappingMode`. La compilación local directa con referencias/responses de Unity terminó con código 0 y sin salida de errores/warnings; esto no equivale a observar la Console del Editor.


## K-006 — Samples de manos incompletos y rig XRI con dependencias no importadas

- Fecha: 2026-10-31
- Fase: M2
- Reproducción: al importar `XR Origin Hands (XR Rig)` aparecen cuatro `Missing Nested Prefab Asset` para los visuales Quest/Android XR; al abrirlo, `Hand Visualizer` se muestra como missing script y Unity impide guardar el prefab.
- Severidad: Bloqueante para instanciar y configurar el rig de manos.
- Causa: no se encontró XR Hands `HandVisualizer` en `Assets/Samples`. El prefab oficial XRI referencia el componente por GUID `2e9813c68d7d6f44282ace8bd2d1fd46`, cuyo script y `.meta` existen en XR Hands 1.6.3 `Samples~/HandVisualizer`. Los cuatro prefabs visuales XRI sí están importados y sus bytes/metas son idénticos al PackageCache; los GUIDs del rig coinciden exactamente con sus `.meta`. El Editor registró la resolución fallida durante la importación, aunque los archivos estén presentes ahora, lo que apunta a una importación/refresh incompleta o anterior al estado actual; no hay evidencia de GUIDs incorrectos ni incompatibilidad. El asmdef de XRI ya referencia `Unity.XR.Hands`; el asmdef del visualizer sample usa referencias GUID a assemblies de paquete.
- Estado: automatización corregida para importar ambos samples y prevenir la generación de un rig placeholder. Reimportación/resolución final pendiente del Editor.
- Resolución/preparación: `Import official XRI hands samples` importa también XR Hands 1.6.3 `HandVisualizer`; configuración comprueba el GUID del script antes de mutar escena/settings. `Build first VR scene` exige e instancia el prefab XR Origin Hands para incluir tracking de cabeza/manos y poke, en vez de crear una cámara sin tracking. No se editaron prefabs oficiales ni se cambiaron GUIDs.
- Intervención: ejecutar el menú de importación actualizado, esperar recompilación y confirmar cero errores; después configurar y validar el rig. Pasos en `docs/TEST_PLAN_M1_M2.md`.

## K-007 — Validador contaba interactores poke de controladores junto con manos

- Fecha: 2026-10-31
- Fase: M2
- Reproducción: ejecutar `VR Puzzle Academy > Hands > 3. Validate Quest 2 hand setup` tras configurar el prefab oficial da `Expected two hand XRPokeInteractors, found 4`.
- Severidad: Bloquea la validación del setup aunque el rig preserve sus interactores.
- Causa: el rig base de XRI contiene poke interactors de fallback bajo `Left Controller` y `Right Controller`; el prefab Hands Demo añade un poke bajo cada rama `Left Hand` y `Right Hand`. El validador contaba todos los `XRPokeInteractor` del XR Origin.
- Estado: corregido en código y con prueba Edit Mode añadida; ejecución del Test Runner y validador del Editor pendientes.
- Resolución: conteo por tipo y rama de jerarquía exacta de cada mano. Se reforzó la validación de cámara activa dentro del único XR Origin, EventSystem/input module activos, canvas World Space y `TrackedDeviceGraphicRaycaster`; el manager debe ser único. No se eliminaron interactores ni se alteraron prefab/escena.
- Aceptación en hardware: sigue pendiente prueba de seguimiento y poke en Quest 2 real.
