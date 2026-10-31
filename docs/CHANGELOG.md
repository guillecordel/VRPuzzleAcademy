# Registro de cambios

## 2026-10-31 — Corrección del conteo de poke interactors

- Inspección del XR Origin Hands de XRI 3.3.2: dos `XRPokeInteractor` pertenecen a las ramas `Left Hand`/`Right Hand`; otros dos provienen de prefabs de interacción anidados bajo `Left Controller`/`Right Controller` del rig base.
- El validador identifica por jerarquía y tipo los interactores de cada mano por separado, sin retirar interactores oficiales de controladores.
- Añadida prueba Edit Mode que construye las cuatro ramas y verifica que el filtrado devuelve uno por mano y excluye ambos controladores.
- Reforzada validación del único XROrigin, cámara activa, único manager y componentes EventSystem/Canvas para UI XR.
- Pendiente ejecutar el Test Runner/menú del Editor y validar interacción física en Quest 2.

## 2026-10-31 — M2: reparación de dependencias de rig de manos

- Confirmado que los cuatro visual prefabs y `.meta` de XRI 3.3.2 importados coinciden byte a byte con los oficiales del PackageCache; GUIDs serializados corresponden a esos `.meta`.
- Identificado que el rig referencia el script `HandVisualizer` del sample independiente XR Hands 1.6.3, que estaba disponible en PackageCache pero no importado en `Assets/Samples`.
- Actualizado el menú de importación para incluir XR Hands `HandVisualizer` y comprobar su GUID antes de cambiar escena/configuración.
- Actualizado el generador para exigir e instanciar el prefab oficial `XR Origin Hands (XR Rig)` en vez de crear un XR Origin/cámara sin seguimiento.
- Unity Editor log confirma errores de importación de los visuales y el script missing previos; hace falta importar/refrescar desde Unity y comprobar Console. No se guardaron ni modificaron prefabs oficiales. Seguimiento físico Quest 2 pendiente.
- Compilado `Assembly-CSharp-Editor` con Roslyn incluido en Unity y response files actuales: exit code 0, sin errores/warnings. Auditoría estática confirmó hashes/metas/GUIDs de los cuatro visuales y referencia HandVisualizer/asmdef. Unity Editor no estaba activo, así que importación en Editor y Console quedan pendientes.

## 2026-10-30 — Corrección de compilación M2

- Añadido el namespace `UnityEngine.XR.OpenXR.Features` que declara `OpenXRFeature`, usado por el helper de configuración.
- Confirmado que OpenXR 1.15.1 está resuelto y que el script pertenece a `Assembly-CSharp-Editor` (no hay asmdef de proyecto que necesite referencias adicionales).
- La compilación con response files del Editor reveló que `Sample.FindByPackage` devuelve `IEnumerable<Sample>` y `Sample` es un struct; corregidos ambos tipos.
- Migradas APIs obsoletas de backend Android a `NamedBuildTarget.Android` y de TMP a `textWrappingMode`.
- Compilación directa con el Roslyn incluido en Unity y response files/referencias del proyecto: exit code 0, sin errores ni warnings. No se abrió Unity ni se observó la Console; esa comprobación sigue pendiente.

## 2026-10-30 — M2: preparación de Quest hand tracking

- Confirmado por inspección que el objeto anterior llamado XR Origin era solo placeholder; cámara sin `TrackedPoseDriver` y sin manos/interactores.
- Confirmados Unity XR Management 4.5.4, OpenXR 1.15.1, XRI 3.3.2 y XR Hands 1.6.3 en `Library/PackageCache`.
- Añadido menú idempotente para importar samples XRI, asignar loader/OpenXR Android, instanciar rig solo si falta, configurar raycaster de UI y validar recuentos/Build Profiles.
- Preparados valores de Player Settings Android ARM64/IL2CPP, API mínima 32, target 34, Vulkan y fallback OpenGLES3.
- Documentada aceptación física pendiente y revisión de artefactos sin alterar el sistema anfitrión.
- Confirmado en código de XR Hands 1.6.3 que, con Meta Quest Support y Hand Tracking habilitados, el build hook incorpora `com.oculus.permission.HAND_TRACKING` y la feature opcional `oculus.software.handtracking`.
- Ejecutado `adb devices -l` fuera del sandbox: no hay dispositivos conectados en este momento.
- No se declara funcional el seguimiento: menú aún no ejecutado, sin APK y sin prueba Quest 2.

## 2026-10-30 — M1: escena base y dependencias

- Localizado proyecto URP Unity `6000.3.27f2` y confirmado toolchain Android presente.
- Unity XR packages resueltos y MainScene generada por el usuario desde el menú de Editor.
- El usuario confirmó Console con cero errores y cero warnings tras generar escena.
- ADB/USB no accesibles desde el sandbox actual.

## 2026-10-30 — M0

- Inspeccionado CachyOS x86_64, almacenamiento, Java, GPUs y herramientas Unity/Android.
- Documentados estado inicial, setup del host, pila técnica e incidencias.
- No se instalaron paquetes ni modificaron controladores/configuración del sistema.
- Compilación estática de `QuestHandsSetup.cs` y `QuestHandsSetupTests.cs` con Roslyn de Unity `6000.3.27f2` y referencias actuales: exit code 0; la ejecución NUnit requiere Test Runner en Unity y no se ha simulado.
