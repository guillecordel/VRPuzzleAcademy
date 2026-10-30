# Pila técnica — VR Puzzle Academy

Revisión de compatibilidad: 2026-10-30. Las versiones de Unity, Meta XR y Unity XR cambian con frecuencia; comprobar de nuevo en el momento de instalarlas.

| Componente | Selección prevista | Evidencia / condición |
| --- | --- | --- |
| Host | CachyOS Linux x86_64 | Detectado en el host |
| Unity Editor | Unity 6.3 LTS `6000.3.27f2` | Detectado en `~/Unity/Hub/Editor/6000.3.27f2`; `Unity -version` confirma 6000.3.27f2. Meta XR All-in-One 207.0 declara mínimo 6000.0.66f2. |
| Unity Hub | AppImage oficial para Linux, sujeto a validación en CachyOS | Unity distribuye AppImage portable para cualquier distribución, aunque Linux oficialmente listado se limita a Ubuntu/RHEL/CentOS/Fedora; CachyOS no tiene garantía oficial. Requiere FUSE 3 o extracción de AppImage. |
| Soporte Android Unity | Android Build Support + Android SDK/NDK + OpenJDK embebidos | Directorio `AndroidPlayer` presente en el editor instalado. |
| JDK | OpenJDK Temurin 17.0.18 embebido | `java -version` en la ruta Unity confirma 17.0.18. |
| NDK | r27c, `27.2.12479018` | Confirmado en `NDK/source.properties`. |
| Android SDK | Android 34/35/36, Build Tools 36.0.0, platform-tools | Directorios y artefactos presentes en AndroidPlayer/SDK. Falta validar aceptación de licencias/build. |
| XR Plugin Management | `com.unity.xr.management` 4.5.4 | Versión confirmada en manual oficial Unity 4.5.4; añadido al manifiesto, pendiente de resolución UPM. |
| Unity OpenXR | `com.unity.xr.openxr` 1.15.1 | Recomendada por Meta para Unity 6; añadido al manifiesto, pendiente de resolución UPM. |
| XR Interaction Toolkit | `com.unity.xr.interaction.toolkit` 3.3.2 | Versión de documentación Unity 3.3; añadido al manifiesto, pendiente de resolución UPM. |
| XR Hands | `com.unity.xr.hands` 1.6.3 | Documentación Unity 1.6.3; añadido al manifiesto, pendiente de resolución UPM. |
| Meta XR | Meta XR All-in-One 207.0 / Interaction SDK | Unity mínimo compatible verificado. Importación requiere Asset Store/UPM con autenticación interactiva; no se añadieron endpoints o dependencias no verificadas. |
| Interacción de manos | Meta XR Interaction SDK, con UI poke/pinch y agarre manual según Building Blocks/API documentada | Meta recomienda Interaction SDK; aún no se ha importado ni probado. SDK All-in-One 207.0 incluye Core e Interaction Essentials/SDK y requiere mínimo Unity 6000.0.66f2. |
| Dispositivo | Meta Quest 2, Android ARM64 | Objetivo solicitado; ningún dispositivo detectado ni probado todavía. |
| Lenguaje/pruebas | C# y Unity Test Framework (Edit Mode para lógica pura) | Decisión de arquitectura del proyecto; aún no existe proyecto Unity. |

## Fuentes oficiales consultadas

- [Instalar Unity Hub en Linux](https://docs.unity.com/en-us/hub/install-hub-linux): AppImage y limitaciones de soporte de distribuciones.
- [Manual Unity 6.3](https://docs.unity.com/en-us/engine/6000.3/manual): Unity 6.3 es la LTS actual en la revisión.
- [Entorno Android de Unity](https://docs.unity3d.com/6000.1/Documentation/Manual/android-sdksetup.html): módulos necesarios para compilar Android.
- [Versiones compatibles de SDK/NDK/JDK](https://docs.unity3d.com/jp/current/Manual/android-supported-dependency-versions.html): tabla vigente consultada para Unity 6.
- [Meta XR All-in-One SDK 207.0](https://developers.meta.com/vr/downloads/package/meta-xr-sdk-all-in-one-upm/): mínimo Unity 6000.0.66f2.
- [Compatibilidad de Unity y OpenXR](https://developers.meta.com/vr/documentation/unity/unity-and-openxr-compatibility/): Horizon OS/OpenXR y requisitos generales.
- [XR Plugin Management para Meta VR](https://developers.meta.com/vr/documentation/unity/unity-xr-plugin/): recomienda Unity OpenXR Plugin 1.15.1 con Unity 6.
- [Configuración de hand tracking](https://developers.meta.com/vr/documentation/unity/unity-handtracking-hands-setup/): flujo de manos y permisos.

## Decisiones pendientes de gate

- Confirmar resolución y compatibilidad de paquetes XR con Unity 6000.3.27f2 desde el Editor.
- Añadir OpenXR Android loader y Meta Quest feature group a Project Settings mediante interfaz/Project Setup Tool; no se serializan a mano.
- Importar Meta XR SDK 207.0 e Interaction SDK desde el canal oficial autorizado y completar hand tracking building blocks.
- Resolver detección USB/libusb y validar ADB con Quest conectado fuera del sandbox.
- Confirmar driver gráfico/hardware para desarrollo; el Editor ya existe, pero `nvidia-smi` no se comunica con el driver y glxinfo no abrió `:0` desde el contexto de automatización.
