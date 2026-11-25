# Plan de pruebas M1/M2 — primera escena Quest

Actualizado: 2026-11-01. Primer APK probado en Quest 2: arranca y muestra MainScene, ambas manos siguen y los rayos de los mandos aparecen; `Comenzar` no responde. Se investiga/corrige UI XR; la aceptación de interacción queda pendiente.

## Preparación y verificación automatizada en Unity Editor

1. Abrir `VRPuzzleAcademy/` en Unity `6000.3.27f2` y esperar a que compile.
2. Ejecutar `VR Puzzle Academy > Hands > 1. Import official XRI hands samples`. Importa desde Package Manager UI Starter Assets y Hands Interaction Demo de XRI `3.3.2`, sin forzar sobrescrituras.
3. Esperar importación/recompilación y confirmar que no hay errores.
4. Ejecutar `VR Puzzle Academy > Hands > 2. Configure Quest 2 hand tracking`.
5. Ejecutar `VR Puzzle Academy > Hands > 3. Validate Quest 2 hand setup`. Valida una escena activa MainScene, un `XROrigin`, cámara con `TrackedPoseDriver`, dos `XRPokeInteractor`, al menos dos `XRHandTrackingEvents`, un `EventSystem` con `XRUIInputModule` y sin módulo UI duplicado, acciones UI enlazadas, raycaster rastreado en cada Canvas World Space, botón Start, escena enabled y OpenXR/Android.
6. En Project Settings / XR Plug-in Management / Android confirmar OpenXR loader. En OpenXR, Meta Quest Support, XR Hand Tracking Subsystem y Meta Hand Tracking Aim deben estar habilitados.
7. Confirmar Android ARM64/IL2CPP, min API 32, target API 34, Vulkan con OpenGLES3 de fallback. MainScene debe ser primera y enabled en la lista global usada por Build Profiles.
8. Comprobar Console sin errores/warnings y guardar. En File > Build Profiles seleccionar Android/Meta Quest, confirmar MainScene en Scenes In Build y generar APK con ARM64/IL2CPP. Package name: `com.vrpuzzleacademy.game`. Guardar como `Builds/Android/VRPuzzleAcademy-Quest2-v0.2-ui-diagnostic.apk`. Compilar no valida interacción física.
9. Revisar el manifest generado: categoría VR, target Quest, `com.oculus.permission.HAND_TRACKING` y feature opcional `oculus.software.handtracking` deben ser coherentes con los features activos. XR Hands 1.6.3 añade estos elementos cuando OpenXR Meta Quest Support y Hand Tracking están habilitados.

## Revisión manual de escena

- Debe haber un solo `XROrigin` y un solo `EventSystem`; el menú aborta ante duplicados en vez de elegir/eliminar uno.
- XR Origin Hands prefab de XRI incluye cámara/pose de cabeza y manos izquierda/derecha con eventos, pose del índice y poke interactor.
- Canvas Welcome Panel usa `TrackedDeviceGraphicRaycaster`; Start Button conserva Unity UI `Button` y el callback `WelcomeButton`.
- El gesto inicial esperado es acercar el índice (poke). El validador del Editor no genera datos de tracking.
- `WelcomeButton` registra `[UI-DIAG] READY`, `POINTER_ENTER`, `POINTER_DOWN`, `POINTER_UP`, `POINTER_CLICK` y `ONCLICK_EXECUTED`; filtrar con `adb logcat | grep '\[UI-DIAG\]'`.
- Clasificación: eventos pointer ausentes indican que el interactor no alcanza el Canvas; eventos pointer en otro objeto indican bloqueo por raycast; `POINTER_CLICK` sin `ONCLICK_EXECUTED` indica fallo de callback; `ONCLICK_EXECUTED` sin estado/color esperado indica referencia visual rota.
- Estado esperado: `Botón pulsado…` durante down y `¡Interacción detectada!` tras OnClick; hover azul claro, pulsación azul oscuro y éxito verde.

## Prueba física Quest 2 requerida (no ejecutada)

Precondiciones: Quest 2 en Developer Mode, seguimiento de manos habilitado en el sistema, cable USB de datos, autorización de depuración aceptada en el visor y ADB mostrando `device`. El último `adb devices -l` fuera del sandbox devolvió lista vacía; no había visor conectado/detectado.

1. Ejecutar `adb devices -l`; estado esperado `device`.
2. Instalar `adb install -r <ruta-apk>` y abrir app. Confirmar entrada VR inmersiva y que la vista sigue movimiento suave de cabeza.
3. Sin mandos activos, mostrar ambas manos y verificar tracking/visual izquierdo y derecho.
4. Acercar índice al botón Start; verificar hover/feedback, pulsación por poke y cambio de estado. Repetir con ambas manos.
5. Ocultar una mano brevemente y recuperarla; verificar recuperación y ausencia de entradas repetidas.
6. Repetir con iluminación habitual y postura cómoda. Registrar versión Horizon OS y resultados.

M2 no se cierra hasta que se confirme selección hands-only de Start en Quest 2 real.

## Instalación y aceptación del APK UI (pendiente de generar)

1. En Build Profiles selecciona Android, ARM64, IL2CPP, OpenXR/Meta Quest y MainScene habilitada.
2. Genera `Builds/Android/VRPuzzleAcademy-Quest2-v0.2-ui-diagnostic.apk`; confirma `com.vrpuzzleacademy.game` en Player Settings.
3. Con Quest 2 en modo desarrollador y depuración USB autorizada, `adb devices -l` debe mostrar `device`.
4. Ejecuta `adb install -r Builds/Android/VRPuzzleAcademy-Quest2-v0.2-ui-diagnostic.apk` y abre la app.
5. Confirma que aparecen manos y rayos. Apuntar con índice debe aclarar el botón; tocar debe oscurecerlo brevemente, dejarlo verde y mostrar `¡Interacción detectada!`.
6. Repite con el rayo del mando; el click debe dar el mismo estado/color.
7. Revisa `adb logcat | grep '\[UI-DIAG\]'`; debe aparecer `POINTER_ENTER`, `POINTER_DOWN`, `POINTER_UP`, `POINTER_CLICK` y `ONCLICK_EXECUTED` para cada método.
8. No marcar K-008 resuelta hasta confirmar los dos métodos físicamente.

## Diagnóstico de artefactos Scene View

- Reporte del usuario: artefactos visuales en Scene View; no se recibió captura ni pasos reproducibles. El Editor.log identifica Mesa Intel Graphics (ADL GT2), OpenGL 4.6.
- Comparar Scene View y Game View, inspeccionar Console/Editor.log por errores de shader/importación y revisar si persiste al abrir otra escena.
- No se han cambiado controladores, variables de sesión gráfica ni ajustes del host. No atribuir la causa sin captura y reproducción.

## Reimportar dependencias del rig tras K-006 (intervención requerida en Unity)

1. Asegúrate de que Unity está abierto en `VRPuzzleAcademy/` y espera a que termine cualquier importación activa.
2. Ejecuta `VR Puzzle Academy > Hands > 1. Import official XRI hands samples`. El comando importa los samples oficiales `Starter Assets` y `Hands Interaction Demo` de XRI 3.3.2 y el sample `HandVisualizer` de XR Hands 1.6.3 mediante Package Manager.
3. Espera a que Console termine la compilación. En Project confirma la ruta `Assets/Samples/XR Hands/1.6.3/HandVisualizer/Scripts/HandVisualizer.cs`; selecciona el script y comprueba que su GUID es `2e9813c68d7d6f44282ace8bd2d1fd46` en `.meta` (no lo edites).
4. En el prefab `XR Origin Hands (XR Rig)` comprueba que desaparecieron los avisos Missing Nested Prefab y que `Hand Visualizer` muestra el componente asignado. No guardes cambios sobre el prefab oficial.
5. Si Unity aún conserva errores de referencias aunque los assets estén visibles, selecciona `Assets/Samples/XR Interaction Toolkit/3.3.2/Hands Interaction Demo` y `Assets/Samples/XR Hands/1.6.3/HandVisualizer` y usa `Assets > Reimport` para esas carpetas, una por una; espera a que finalice cada importación.
6. Comprueba Console: cero errores de Missing Script/Nested Prefab y cero errores de compilación. Guarda el resultado con captura o copia del Editor.log. Después ejecuta `Hands > 2. Configure Quest 2 hand tracking`, seguido de `Hands > 3. Validate Quest 2 hand setup`.
7. La validación del Editor no cierra la aceptación M2: el APK debe probarse en Quest 2 real para movimiento de cabeza, visuales de ambas manos y poke de Start con índice.

## K-007 — Diferenciar poke de manos y de controladores

1. En Unity abre `Window > General > Test Runner`, selecciona `EditMode` y ejecuta `VRPuzzleAcademy.Tests.QuestHandsSetupTests.HandPokeSelection_ExcludesControllerPokeInteractors`.
2. Resultado esperado: un test pasado. El test dispone cuatro `XRPokeInteractor` (dos bajo las manos y dos bajo las ramas de controladores), confirma un único resultado por mano y que los cuatro componentes siguen existiendo.
3. Abre `MainScene` y ejecuta `VR Puzzle Academy > Hands > 3. Validate Quest 2 hand setup`. Espera un mensaje de validación del setup del Editor sin excepción; debe informar que eso no valida tracking ni poke en hardware.
4. No vuelvas a ejecutar el generador ni el menú `Configure`; este test/validador no requiere regenerar MainScene ni duplicar el XR Origin.
