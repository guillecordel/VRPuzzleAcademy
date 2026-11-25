# Pila técnica — VR Puzzle Academy

## M4 (2026-11-25)

- Puzzle: cubos con XRGrabInteractable de XRI 3.3.2, Rigidbody y seis caras
  de malla; tablero 3×2 y orientación discreta de 24 posturas.
- Arte inicial: SVG original provisional `docs/lion-source.svg`, rasterizado
  a PNG de 768×512. La definición `Resources/Puzzles/lion.json` asigna
  fragmentos y caras; otro animal requiere otro JSON y atlas con el mismo
  esquema, seleccionable mediante `puzzleResourcePath` del QuizGameController.
- Android M4: versión 0.4.0 (código 4), ARM64/IL2CPP y el paquete existente
  `com.vrpuzzleacademy.game`. Sin cambios de paquetes XR ni OpenXR.
- El APK M4 se compiló con Unity 6000.3.27f2 y se verificó con `aapt` y el
  contenido ZIP. El APK lleva `lib/arm64-v8a` de IL2CPP/Unity/OpenXR y declara
  Hand Tracking; la ejecución en hardware sigue pendiente.

Revisión de compatibilidad: 2026-10-30. Las versiones de Unity, Meta XR y Unity XR cambian con frecuencia; comprobar de nuevo en el momento de instalarlas.

| Componente | Selección prevista | Evidencia / condición |
| --- | --- | --- |
| Host | CachyOS Linux x86_64 | Detectado en el host |
| Unity Editor | Unity 6.3 LTS `6000.3.27f2` | Detectado en `~/Unity/Hub/Editor/6000.3.27f2`; `Unity -version` confirma 6000.3.27f2. Meta XR All-in-One 207.0 declara mínimo 6000.0.66f2. |
| Unity Hub | AppImage oficial para Linux, sujeto a validación en CachyOS | Unity distribuye AppImage portable para cualquier distribución, aunque Linux oficialmente listado se limita a Ubuntu/RHEL/CentOS/Fedora; CachyOS no tiene garantía oficial. Requiere FUSE 3 o extracción de AppImage. |
| Soporte Android Unity | Android Build Support + Android SDK/NDK + OpenJDK embebidos | Directorio `AndroidPlayer` presente en el editor instalado. |
| JDK | OpenJDK Temurin 17.0.18 embebido | `java -version` en la ruta Unity confirma 17.0.18. |
| NDK | r27c, `27.2.12479018` | Confirmado en `NDK/source.properties`. |
| Android SDK | Android platforms 34–36, Build Tools 36.0.0, platform-tools | Directorios presentes en AndroidPlayer/SDK; build y licencias aún no probados. |
| XR Plugin Management | `com.unity.xr.management` 4.5.4 | Resuelto en `Library/PackageCache`; requiere persistir la configuración Android desde Editor. |
| Unity OpenXR | `com.unity.xr.openxr` 1.15.1 | Resuelto; Meta lo recomienda con Unity 6. Loader Android y Meta Quest feature aún deben activarse. |
| XR Interaction Toolkit | `com.unity.xr.interaction.toolkit` 3.3.2 | Resuelto; contiene muestras oficiales Starter Assets y Hands Interaction Demo. |
| XR Hands | `com.unity.xr.hands` 1.6.3 | Resuelto; feature OpenXR del subsistema de manos estaba desactivada. |
| Meta XR | Meta XR All-in-One / Interaction SDK | No instalado. La configuración inicial utiliza el rig XRI Hands Demo mediante OpenXR y no equivale a importar Meta Interaction SDK. Revaluar al implementar agarre del puzzle/Building Blocks. |
| Interacción de manos | Prefab `XR Origin Hands (XR Rig)` de XRI Hands Interaction Demo; dos `XRPokeInteractor` y `TrackedDeviceGraphicRaycaster` en UI World Space | La escena y prueba Editor confirman los interactores de pinza/capa. Manipulación real de cubos en Quest pendiente. |
| Android Quest | ARM64, IL2CPP, min API 32, target API 34; Vulkan primario, OpenGLES3 fallback | APK M4 compilado y verificado; paquete `com.vrpuzzleacademy.game`, versión 0.4.0/código 4. |
| Dispositivo | Meta Quest 2, Android ARM64 | `adb devices -l` no detecta ningún dispositivo ahora; la instalación y prueba M4 siguen pendientes. |
| Lenguaje/pruebas | C# y Unity Test Framework (EditMode y PlayMode) | Proyecto verificado con 23 EditMode y una prueba PlayMode para agarre/snap; prueba física pendiente. |

## Fuentes oficiales consultadas

- [Instalar Unity Hub en Linux](https://docs.unity.com/en-us/hub/install-hub-linux): AppImage y limitaciones de soporte de distribuciones.
- [Manual Unity 6.3](https://docs.unity.com/en-us/engine/6000.3/manual): Unity 6.3 es la LTS actual en la revisión.
- [Entorno Android de Unity](https://docs.unity3d.com/6000.1/Documentation/Manual/android-sdksetup.html): módulos necesarios para compilar Android.
- [Versiones compatibles de SDK/NDK/JDK](https://docs.unity3d.com/jp/current/Manual/android-supported-dependency-versions.html): tabla vigente consultada para Unity 6.
- [Meta XR All-in-One SDK 207.0](https://developers.meta.com/vr/downloads/package/meta-xr-sdk-all-in-one-upm/): mínimo Unity 6000.0.66f2.
- [Compatibilidad de Unity y OpenXR](https://developers.meta.com/vr/documentation/unity/unity-and-openxr-compatibility/): Horizon OS/OpenXR y requisitos generales.
- [XR Plugin Management para Meta VR](https://developers.meta.com/vr/documentation/unity/unity-xr-plugin/): recomienda Unity OpenXR Plugin 1.15.1 con Unity 6.
- [Configuración de hand tracking](https://developers.meta.com/vr/documentation/unity/unity-handtracking-hands-setup/): flujo de manos y permisos.
- [Manifiesto de release Meta Horizon OS](https://developers.meta.com/vr/resources/publish-mobile-manifest/): APIs recomendadas para Quest 2.

## Decisiones pendientes de gate

- Ejecutar el menú de Editor que importa los samples XRI y configura el loader/features Android; verificarlo en Project Settings y Console.
- Decidir si el flujo futuro de agarre del puzzle requiere Meta XR SDK/Interaction SDK; no está instalado en esta etapa.
- Resolver detección USB/libusb y validar ADB con Quest conectado fuera del sandbox.
- Confirmar driver gráfico/hardware para desarrollo; el Editor ya existe, pero `nvidia-smi` no se comunica con el driver y glxinfo no abrió `:0` desde el contexto de automatización.
