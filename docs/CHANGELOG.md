# Registro de cambios

## 2026-10-30 — Preparación de M1/M2

- Localizado el proyecto URP en `VRPuzzleAcademy/` y confirmado Unity `6000.3.27f2`.
- Verificados Android SDK platforms 34–36, Build Tools 36.0.0, NDK r27c y OpenJDK 17 embebidos.
- Añadidos al manifiesto XR Plug-in Management 4.5.4, OpenXR 1.15.1, XRI 3.3.2 y XR Hands 1.6.3.
- Añadido generador de escena inicial y respuesta visual a botón World Space; debe ejecutarse desde Editor después de resolver UPM e importar TMP Essentials.
- ADB está instalado, pero el daemon y USB no son accesibles dentro del sandbox; prueba pendiente fuera de este entorno.
- El intento batch quedó bloqueado por una instancia de Editor abierta y Licensing Client no disponible; no se cerró ni alteró la instancia existente.

## 2026-10-30 — M0

- Inspeccionado CachyOS x86_64, almacenamiento, Java, GPUs, paquetes disponibles y herramientas Unity/Android.
- Consultadas fuentes oficiales de Unity y Meta sobre Hub Linux, Unity 6.3 LTS, dependencias Android, OpenXR y hand tracking.
- Añadidos el estado verificado, pila técnica provisional, guía de preparación de CachyOS e incidencias conocidas.
- No se instalaron paquetes, descargaron binarios ni modificaron ajustes del sistema.
