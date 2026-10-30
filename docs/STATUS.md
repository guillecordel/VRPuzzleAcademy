# Estado del proyecto

Última revisión: 2026-10-30

## Hito actual: M2 — configuración de seguimiento de manos

| Comprobación | Resultado | Estado |
| --- | --- | --- |
| Host / Unity | CachyOS x86_64; Unity Editor 6000.3.27f2 | Verificado en el entorno y `ProjectVersion.txt` |
| Módulos Android | AndroidPlayer instalado; SDK platforms 34–36, Build Tools 36.0.0, NDK r27c `27.2.12479018`, OpenJDK 17.0.18 | Verificado por archivos/versiones; falta confirmar compilación APK en Editor |
| Paquetes XR | XR Management 4.5.4, OpenXR 1.15.1, XRI 3.3.2, XR Hands 1.6.3 resueltos en `Library/PackageCache` | Verificado; Meta XR SDK no está instalado |
| MainScene | Existe y está en la lista global de escenas habilitadas; SampleScene aún precede a MainScene | Verificado en YAML; comando de configuración la colocará primera |
| XR Origin real previo | El objeto llamado XR Origin solo tenía Transform | Inspección de serialización de escena |
| Cámara / cabeza previa | Cámara, AudioListener; sin `XROrigin` ni `TrackedPoseDriver` | Inspección de serialización de escena |
| Interactores de manos previos | No había manos, eventos de seguimiento ni interactores | Inspección de serialización de escena |
| UI previa | Un EventSystem con `InputSystemUIInputModule`, un Canvas World Space con `GraphicRaycaster` y un botón Start | Inspección de serialización de escena; el raycaster estándar no recibe poke XRI |
| Configuración OpenXR previa | Existe `OpenXRLoader.asset` y el perfil OpenXR, pero no hay `XRGeneralSettingsPerBuildTarget` Android registrado; Meta Quest y Hand Tracking estaban desactivados | Inspección de assets; no habilitado para APK todavía |
| Setup preparado | Script de Editor idempotente importa samples XRI oficiales, asigna loader/features Android, añade rig, configura raycaster y valida | Código creado; requiere ejecutar menú Unity y compilar allí |
| GPU del Editor | Unity reportó Mesa Intel Graphics (ADL GT2), OpenGL 4.6 y fallback de threading no soportado por OpenGL; sin errores de shader en líneas consultadas | Log local; falta captura/reproducción; causa no determinada |
| ADB / Quest | ADB 37.0.0.p1 está instalado; `adb devices -l` ejecutado fuera del sandbox devuelve lista vacía | No hay Quest conectado/detectado ahora; pendiente |
| Prueba física | No se ha instalado ni ejecutado APK en Quest 2 | Pendiente; no se afirma que manos ni UI funcionen en hardware |

## Gates

- **M0:** Unity y toolchain Android encontrados. ADB/USB físico continúa condicionado por el sandbox.
- **M1:** proyecto URP y escena inicial presentes. El build Android aún no se ha validado.
- **M2:** dependencias Unity compatibles resueltas y automatización preparada. Falta importar samples desde Editor, aplicar setup, revisar warnings y ejecutar aceptación física manos-only.

## Próximos pasos

1. En Unity, ejecutar `VR Puzzle Academy > Hands > 1. Import official XRI hands samples`; esperar a que termine la importación/compilación.
2. Ejecutar `VR Puzzle Academy > Hands > 2. Configure Quest 2 hand tracking`; resolver cualquier error y guardar los cambios de escena/proyecto.
3. Ejecutar `VR Puzzle Academy > Hands > 3. Validate Quest 2 hand setup`; comprobar resultado sin errores/advertencias en Console.
4. Inspeccionar Build Profiles Android, generar APK ARM64 y revisar manifest/permisos.
5. Con Quest 2 conectado y autorizado, instalar y probar movimiento de cabeza, visuales de ambas manos y toque de Start con índice. ADB no es accesible desde el sandbox actual.
6. Investigar los artefactos con una captura de Scene/Game View y renderer reportado; no cambiar drivers del host.
