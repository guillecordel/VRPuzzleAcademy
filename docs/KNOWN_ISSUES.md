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
