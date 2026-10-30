# Preparación de CachyOS para VR Puzzle Academy

Esta guía registra el estado real observado el 2026-10-30 y el procedimiento previsto. No ejecutar instrucciones con privilegios sin revisar los paquetes y efectos locales.

## Estado observado (actualización 2026-10-30)

- CachyOS basado en Arch Linux, x86_64, kernel `7.3.0-4-cachyos`.
- GPU híbrida: Intel UHD Alder Lake-P (`i915`) y NVIDIA GeForce RTX 4050 Laptop (`nvidia`). `nvidia-smi` no pudo comunicarse con el driver; `glxinfo` no pudo abrir `:0`. Repetir con una sesión gráfica activa y resolver el driver antes de valorar rendimiento/editor.
- Unity Hub `3.21.0` y Unity Editor `6000.3.27f2` están instalados en `~/Unity/Hub/Editor/6000.3.27f2`.
- El módulo `AndroidPlayer` incluye Android SDK (platforms 34–36, Build Tools 36.0.0), NDK r27c `27.2.12479018` y Temurin OpenJDK 17.0.18.
- `android-tools 37.0.0.p1` y `/usr/bin/adb` están instalados. El daemon no pudo abrir el listener local ni `/dev/bus/usb` dentro del sandbox; el dispositivo no pudo comprobarse desde esta sesión.
- Hay 46 GiB libres en el volumen del repositorio.
- La plantilla URP está en `VRPuzzleAcademy/`; `ProjectVersion.txt` y `Unity -version` confirman `6000.3.27f2`.
- El Editor batch indicó que el proyecto ya estaba abierto en otra instancia y no pudo conectar al canal de licencias. No se cerró la instancia gráfica.

## Instalar Unity

Unity documenta un AppImage portable de Unity Hub para distribuciones Linux. CachyOS no está en su lista de distribuciones con soporte garantizado. Descargar solamente desde el botón oficial de AppImage de [Unity Hub para Linux](https://docs.unity.com/en-us/hub/install-hub-linux), verificar que FUSE 3 esté disponible y ejecutar el Hub como usuario normal. No añadir repositorios apt ni ejecutar apt/dnf en Arch.

En Hub, revisar que estos módulos aparezcan instalados:

- Android Build Support
- Android SDK & NDK Tools
- OpenJDK

El Editor batch no pudo conectar con Unity Licensing Client en el sandbox. Confirmar el estado de licencia desde la interfaz de Editor/Hub. No compartir credenciales.

## Proyecto y paquetes XR

El manifiesto fija XR Plug-in Management 4.5.4, OpenXR 1.15.1, XR Interaction Toolkit 3.3.2 y XR Hands 1.6.3, versiones verificadas en documentación oficial de Unity y Meta. Dejar que Unity Package Manager resuelva esos paquetes. Importar Meta XR All-in-One 207.0 desde Unity Asset Store/Package Manager y completar la configuración con Meta XR Project Setup Tool; no instalar el plugin Oculus XR antiguo junto a OpenXR.

Cuando el Editor esté activo y los paquetes hayan resuelto:

1. Importar TMP Essential Resources desde `Window > TextMeshPro > Import TMP Essential Resources`.
2. Ejecutar `VR Puzzle Academy > Build first VR scene` para generar `Assets/_VRPuzzleAcademy/Scenes/MainScene.unity`.
3. Importar XR Interaction Toolkit Starter Assets. Añadir XR Origin (Action-based), XR Interaction Manager, Input System UI Input Module y los interactors de ray/poke siguiendo los samples oficiales de esa versión.
4. En Project Settings > XR Plug-in Management, activar OpenXR para Android y seleccionar OpenXR en la pestaña Meta Quest. Completar los feature groups sugeridos por Meta Project Setup Tool y activar Hand Tracking.
5. Revisar y probar `MainScene` antes de seleccionarla como escena inicial del build.

El generador crea un escenario estático y botón World Space. No sustituye la configuración de XR Origin ni los interactors de Starter Assets; el poke/pinch solo se considera implementado cuando esos componentes oficiales estén en escena y se validen.

## ADB y Quest

`adb` está instalado con `android-tools`. Ejecutar desde una terminal de usuario fuera del sandbox cuando se conecte el visor:

1. Activar el modo desarrollador para Quest 2 desde la aplicación Meta correspondiente y reiniciar el visor si se solicita.
2. Conectar un cable USB de datos, no solo de carga.
3. Ejecutar `adb devices -l`.
4. Si aparece `unauthorized`, ponerse el visor y aprobar el diálogo RSA de depuración USB.
5. Si no aparece ningún dispositivo, revisar puerto/cable y reglas udev del paquete instalado. Solo proponer una regla específica para el identificador USB observado; no cambiar permisos del nodo a `777` ni desactivar controles de seguridad.

No se ha creado regla udev ni se han cambiado grupos/permisos.

## Verificación posterior

Ejecutar desde una terminal de usuario:

```sh
uname -a
command -v adb
adb version
adb devices -l
df -h .
```

En Unity Hub, comprobar que el editor informa Unity 6.3 LTS exacto y que Android Build Support, SDK, NDK y OpenJDK aparecen instalados. En Unity, confirmar Android como plataforma y generar un build ARM64 antes de intentar instalarlo. El funcionamiento de XR/seguimiento de manos requiere prueba en el Quest 2 real y no se infiere de una compilación satisfactoria.
