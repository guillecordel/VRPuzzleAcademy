# Estado del proyecto

Última revisión: 2026-10-30

## Hito actual: M1 — proyecto Unity y escena XR inicial

| Comprobación | Resultado | Estado |
| --- | --- | --- |
| Sistema operativo | CachyOS Linux (base Arch), kernel 7.3.0-4-cachyos | Verificado |
| Arquitectura | x86_64 | Verificado |
| GPU | Intel UHD Graphics Alder Lake-P (i915) y NVIDIA GeForce RTX 4050 Laptop (módulo `nvidia`) | Verificado con `lspci` |
| Unity Hub / Editor | Hub 3.21.0; Editor 6000.3.27f2 localizado en `~/Unity/Hub/Editor` | Verificado |
| Proyecto | `VRPuzzleAcademy/`, Universal 3D (URP), versión fijada 6000.3.27f2 | Verificado; integrado en repo raíz |
| Android Build Support | Directorio `AndroidPlayer` presente en instalación del Editor | Verificado por archivos; falta verificar el build dentro de Editor |
| Android SDK | Incluye plataformas Android 34, 35, 36 y Build Tools 36.0.0 | Verificado por archivos |
| Android NDK | r27c, revisión 27.2.12479018 | Verificado por `source.properties` |
| OpenJDK | Temurin 17.0.18 incluido con AndroidPlayer | Verificado por `java -version` |
| ADB | `android-tools` 37.0.0.p1 instalado | Verificado; daemon no inicia en el sandbox por restricción de sockets y `/dev/bus/usb` ausente |
| Espacio libre | 46 GiB en el volumen del proyecto | Verificado |
| Unity XR packages | No estaban presentes en `Library/PackageCache` al inspeccionar | Pendiente de resolución UPM |
| Licencia Unity | Batch no pudo conectar con Unity Licensing Client; el proyecto está abierto en otra instancia | Pendiente de comprobación interactiva |
| Quest 2 / modo desarrollador | ADB no pudo enumerar dispositivos desde este entorno | Pendiente de conexión y prueba fuera del sandbox |

### Resultado de los gates

M0 está superado en disponibilidad de editor y toolchain Android: Unity 6000.3.27f2, Android SDK/NDK r27c, OpenJDK 17 y ADB están presentes. La comprobación de dispositivo USB queda pendiente. M1 está en curso: el proyecto URP y sus assets están en el repositorio, se fijaron paquetes XR de Unity en `Packages/manifest.json` y se añadió un generador de escena inicial; el Editor debe resolver UPM y ejecutar el generador. El batch no se pudo completar porque el proyecto ya estaba abierto y la sesión de sandbox no puede conectar a Unity Licensing Client.

### Próximos pasos

1. Dejar que el Editor activo resuelva paquetes XR desde UPM y comprobar ausencia de errores de compilación.
2. En `VR Puzzle Academy > Build first VR scene`, generar `MainScene`; instalar TMP Essentials si se solicita.
3. Completar XR Origin, Input System UI Module, OpenXR Android loader y feature group Meta Quest/hand tracking con los flujos oficiales del Editor/Meta Project Setup Tool.
4. Conectar Quest 2 fuera del sandbox y comprobar `adb devices -l`; si aparece `unauthorized`, aprobar la solicitud en el visor.
5. Configurar Android ARM64/IL2CPP y generar APK; realizar instalación y prueba manual en Quest.

No se afirma compatibilidad funcional con Quest 2 hasta compilar, instalar y probar el APK en el dispositivo real.
