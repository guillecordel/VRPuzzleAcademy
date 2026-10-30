# Incidencias conocidas

## K-001 — Herramientas Unity/Android ausentes

- Fecha: 2026-10-30
- Fase: M0
- Reproducción original: en la inspección inicial `command -v unityhub`, `command -v unity` y `command -v adb` no devolvían ruta. Al 2026-10-30, Unity Hub/Editor y ADB ya están instalados.
- Severidad: Bloqueante para M1.
- Estado: Resuelta en este entorno; Hub, Editor y ADB ya instalados. USB sigue en K-002.
- Resolución: Instalar Unity Hub/Editor con módulos Android y ADB tras autorización y acciones interactivas.

## K-002 — La inspección gráfica/USB está incompleta

- Fecha: 2026-10-30
- Fase: M0
- Reproducción: `nvidia-smi` no logra comunicarse con el driver; `glxinfo -B` no puede abrir `:0`; en la inspección inicial `lsusb` falló con libusb `-99`. En esta sesión `adb devices -l` no pudo iniciar el daemon porque no había `/dev/bus/usb` y el sandbox denegó el socket local.
- Severidad: Media para editor; bloqueante para instalación y prueba en Quest hasta diagnóstico.
- Estado: Abierta.
- Resolución: Repetir con sesión gráfica y Quest conectado; revisar driver, cable, ADB y permisos específicos sin relajar seguridad global.

## K-003 — XR/Meta packages aún no resueltos

- Fecha: 2026-10-30
- Fase: M1/M2
- Reproducción: `Library/PackageCache` no contiene OpenXR, XR Plug-in Management, XR Interaction Toolkit, XR Hands ni Meta XR. El Editor batch no pudo abrir el proyecto porque otra instancia lo mantiene abierto y Licensing Client no está disponible en el contexto sandbox.
- Severidad: Bloqueante para compilar y validar la escena XR.
- Estado: Abierta; versiones de Unity XR fijadas en manifest, falta resolver UPM e importar Meta SDK desde canal autenticado.
- Resolución: Resolver dependencias desde Editor, importar Meta XR 207.0 y configurar con Meta XR Project Setup Tool.

## K-004 — Escena inicial pendiente de generación y validación en Editor

- Fecha: 2026-10-30
- Fase: M1
- Reproducción: ejecutar `VR Puzzle Academy > Build first VR scene` después de que Unity compile los scripts e importar TMP Essentials; aún no se ha ejecutado por el bloqueo de instancia del Editor.
- Severidad: Alta para M1.
- Estado: Abierta.
- Resolución: Ejecutar el generador, añadir componentes XR oficiales de Starter Assets y comprobar la escena y el build Android.
