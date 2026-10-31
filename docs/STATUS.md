# Estado del proyecto

Última revisión: 2026-10-31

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
| Setup preparado | Script importa XRI Starter Assets/Hands Interaction Demo y XR Hands 1.6.3 HandVisualizer; rig oficial contiene cámara/head pose, ambas manos, eventos y dos XRPokeInteractor | Código revisado y automatización corregida; falta importar/resolver samples en Editor, compilar allí y ejecutar setup |
| Integridad de samples | Cuatro hand visual prefabs y metas están presentes; hashes idénticos a PackageCache XRI 3.3.2 y GUIDs coinciden | Verificado en archivos; Editor.log conserva errores de una importación previa y necesita reimport/refresh tras importar HandVisualizer |
| Generador de escena | Antes creaba un XR Origin placeholder sin `XROrigin` ni seguimiento de cabeza | Corregido para instanciar prefab oficial de manos y detenerse si falta |
| Validación de poke | El rig posee cuatro `XRPokeInteractor`: uno de mano y uno de control por lado | Validador ahora cuenta solo ramas Left/Right Hand; prueba Edit Mode añadida, falta ejecutarla en Test Runner |
| GPU del Editor | Unity reportó Mesa Intel Graphics (ADL GT2), OpenGL 4.6 y fallback de threading no soportado por OpenGL; sin errores de shader en líneas consultadas | Log local; falta captura/reproducción; causa no determinada |
| ADB / Quest | ADB 37.0.0.p1 está instalado; `adb devices -l` ejecutado fuera del sandbox devuelve lista vacía | No hay Quest conectado/detectado ahora; pendiente |
| Prueba física | No se ha instalado ni ejecutado APK en Quest 2 | Pendiente; no se afirma que manos ni UI funcionen en hardware |

## Gates

- **M0:** Unity y toolchain Android encontrados. ADB/USB físico continúa condicionado por el sandbox.
- **M1:** proyecto URP y escena inicial presentes. El build Android aún no se ha validado.
- **M2:** versiones/package assemblies compatibles inspeccionados; causa del missing script identificada como sample XR Hands no importado. Falta importar/reimportar samples desde Editor, aplicar setup, validar escena en Editor y ejecutar aceptación física manos-only.

## Próximos pasos

1. En Unity, ejecutar `VR Puzzle Academy > Hands > 1. Import official XRI hands samples`; ahora importa Starter Assets y Hands Interaction Demo XRI 3.3.2 y HandVisualizer XR Hands 1.6.3. Esperar la importación/compilación y comprobar que desaparecen los missing assets/scripts del rig (no abrir/guardar el prefab oficial para editarlo).
2. Ejecutar `VR Puzzle Academy > Hands > 2. Configure Quest 2 hand tracking`; resolver cualquier error y guardar los cambios de escena/proyecto.
3. Ejecutar `VR Puzzle Academy > Hands > 3. Validate Quest 2 hand setup`; comprobar resultado sin errores/advertencias en Console.
4. Inspeccionar Build Profiles Android, generar APK ARM64 y revisar manifest/permisos.
5. Con Quest 2 conectado y autorizado, instalar y probar movimiento de cabeza, visuales de ambas manos y toque de Start con índice. ADB no es accesible desde el sandbox actual.
6. Investigar los artefactos con una captura de Scene/Game View y renderer reportado; no cambiar drivers del host.

## Verificación de este avance (2026-10-31)

- Roslyn de Unity `6000.3.27f2` compiló `Assembly-CSharp-Editor` con response files actuales: exit code 0, sin salida de errores/warnings.
- Auditoría estática: cuatro prefabs visuales y `.meta` byte a byte iguales a XRI PackageCache; sus GUIDs están referenciados correctamente. `XR Origin Hands` conserva el GUID oficial de `HandVisualizer`; XRI sample asmdef incluye referencia `Unity.XR.Hands`.
- No se ejecutó Unity Editor ni se modificó MainScene en este avance. La importación/re-resolución y Console quedan pendientes.
- Corregido conteo del validador para distinguir manos de controladores; comprobaciones de cámara, UI XR y manager endurecidas. La prueba Edit Mode requiere ejecutar Unity Test Runner; no hay aceptación física Quest.
- Validación adicional: compilación Roslyn de fuentes editor + prueba Edit Mode pasó con exit code 0 y referencias de Unity Test Runner. La ejecución NUnit dentro del Editor permanece pendiente.
