# Registro de cambios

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
