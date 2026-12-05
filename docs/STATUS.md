# Estado del proyecto

## M5.3: confort del cuestionario y seguridad junto a la mesa (2026-12-05)

- Partiendo de M5.2, `QuizView` coloca una sola vez el panel propio del
  cuestionario a 1,2 m de la pose de cabeza, mantiene su altura y lo orienta
  hacia el usuario. Amplía la superficie a 1000×660, aumenta la escala efectiva
  del panel, los textos (30–38 pt) y las respuestas (450×116), sin mover el
  Canvas compartido de navegación ni las coordenadas del puzzle.
- Diagnóstico físico de la instancia oficial de XR Origin Hands: hereda un
  `CharacterController` con altura 1,361 m, centro Y 0,761 m, `stepOffset` 0,5 m,
  pendiente 45° y `skinWidth` 0,08 m. El proveedor de gravedad XRI usa el
  controlador y actualiza su centro; su máscara de suelo (51) incluye Default.
  La mesa, base azul y marcadores se generaban en Default. La combinación podía
  tratar la mesa como suelo y permitir subir hasta medio metro.
- La instancia del puzzle coloca mesa/base/marcadores en `Ignore Raycast`, que
  la máscara de gravedad 51 excluye, pero que conserva colisión física con las
  piezas. El `stepOffset` se reduce a 0,02 m mientras existe el puzzle y se
  restaura al destruirlo/reiniciar. Un perímetro visual sin collider avisa al
  acercarse; nunca mueve cámara, cabeza ni XR Origin. SafetyFloor permanece
  separado y no cambia.
- Unity 6000.3.27f2 compiló el proyecto y ejecutó **61/61 EditMode** y
  **8/8 PlayMode**, sin fallos, inconclusas ni omitidas. XML:
  `/tmp/vrpa-m53-editmode.xml` y `/tmp/vrpa-m53-playmode.xml`.
- Build Android terminó con `Build Finished, Result: Success`. `aapt` confirma
  `com.vrpuzzleacademy.game`, versión 0.5.3/código 11, SDK 32/34 y ARM64;
  `apksigner` verifica APK Signature Scheme v2. APK:
  `VRPuzzleAcademy/Builds/Android/VRPuzzleAcademy-Quest2-v0.5.3-m53-comfort-fix.apk`,
  SHA-256 `8d73320e01cece6cf4a642f4c62ab98e4e12df14a3fcfac3350ca4e25367c303`.
  El archivo contiene IL2CPP ARM64, Unity OpenXR y OpenXR Hands. SHA-256:
  `8d73320e01cece6cf4a642f4c62ab98e4e12df14a3fcfac3350ca4e25367c303`.
  Quest 2 debe confirmar visualmente el panel y el comportamiento al acercarse
  a la mesa. M5.3 queda pendiente de aceptación física.
- Dos commits M5.3 están creados con la identidad Git configurada del usuario;
  la documentación final se añadirá en otro commit. No existe remoto Git
  configurado. `gh` está instalado, pero la sesión `guillecordel` informa que
  su token es inválido y la API no conecta; no se ha creado ni publicado ningún
  repositorio remoto.

## M5.2: navegación jerárquica y orientación inicial XR (2026-12-04)

- La prueba física de v0.5.1 confirmó buena legibilidad, creación de contenido
  en Profesor y persistencia visible desde Alumno. También confirmó dos
  defectos: los exámenes se recorrían sin elegir antes una asignatura y el
  panel inicial podía quedar a espaldas del usuario.
- Alumno navega ahora `RoleSelection → StudentSubjectSelection →
  StudentExamSelection → Quiz`. La primera pantalla consulta el catálogo
  persistente y muestra únicamente asignaturas con publicados y su cantidad;
  la segunda muestra exclusivamente publicados del `subjectId` elegido, con
  título, preguntas, selección explícita, retorno y paginación de cuatro
  elementos. Los borradores permanecen ocultos.
- Diagnóstico XR: MainScene fijaba el Canvas World Space en `(0, 1.48, 1.15)`
  con rotación identidad, aunque la dirección inicial real depende del runtime
  del visor. `InitialMenuPlacement` espera dos frames consecutivos con
  dispositivo Head válido, `isTracked`, posición y rotación disponibles; luego
  coloca una sola vez el Canvas a 1,7 m sobre la dirección horizontal de la
  cabeza y a su altura. No mueve XR Origin, cámara, tablero ni física.
- Unity 6000.3.27f2 ejecutó **56/56 EditMode** y **7/7 PlayMode**, sin fallos,
  omisiones ni inconclusas. Resultados finales:
  `/tmp/vrpa-m52-final-editmode.xml` y `/tmp/vrpa-m52-final-playmode.xml`.
- Build Android `Success`: `Builds/Android/VRPuzzleAcademy-Quest2-v0.5.2-m5-navigation.apk`,
  SHA-256 `42b77e47bc1438200fd3660ab7db2b24ea732d9e08a1838b551645da3d6f653f`.
  `aapt` confirma package original, 0.5.2/código 10, SDK 32/34; el APK contiene
  IL2CPP/OpenXR ARM64 y `apksigner` verifica firma v2. M5.2 requiere prueba física.

## M5.1: recuperación de interfaz e importación de catálogo (2026-12-02)

- La prueba física de v0.5.0 confirmó superposición entre el portal y Welcome,
  ausencia de entrada de texto utilizable en Quest 2, controles apretados y el
  mensaje histórico `¡Interacción detectada!`. M3/M4 permanecen sin cambios.
- El portal usa ahora pantallas excluyentes: selección de rol, panel de rol,
  selección/editor y Quiz. Antes de cambiar, el panel anterior se desactiva y
  deja de bloquear raycasts. Alumno inicia directamente el examen seleccionado.
- El editor incorpora un teclado World Space reutilizable, accionable por el
  XRUIInputModule existente con manos o mandos. Cubre nombres, títulos,
  enunciados, opciones y explicaciones. La prueba física v0.5.1 confirmó que
  Profesor puede crear y persistir contenido.
- Corregida la bandeja de importación: un catálogo vacío o un examen individual
  ya no se marca como importado. El original se conserva y se genera
  `catalog-import.json.error.txt`. Solo una fusión con exámenes nuevos recibe
  sufijo `.imported-*`.
- Preparado `catalog-import.json` en la raíz: añade la asignatura **Prueba de
  importación M5**, el examen publicado **Examen de prueba JSON** y seis
  preguntas, sin incluir ni reemplazar los dos contenidos iniciales.
- Unity 6000.3.27f2 ejecutó **54/54 EditMode** y **7/7 PlayMode**, sin fallos,
  omitidas ni inconclusas. APK generado con resultado `Success`:
  `Builds/Android/VRPuzzleAcademy-Quest2-v0.5.1-m5-ui-fix.apk`, SHA-256
  `4e3e5def71e34d768132f6af6b0a4174b600280d72496fbdbb4c01f8e7505c33`.
  `aapt` confirma 0.5.1/código 9, package original, SDK 32/34 y ARM64;
  `apksigner` verifica firma v2. Falta la aceptación física de interfaz y teclado.

## M5: editor e importación offline preparados para Quest 2 (2026-12-01)

- El portal Profesor incorpora edición de preguntas: alta, enunciado, cuatro
  opciones, respuesta correcta, explicación, orden, borrado con doble
  confirmación y guardado como borrador. Cualquier modificación despublica el
  examen; publicar exige entre 6 y 12 preguntas completas y compatibles con el
  puzzle. El juego sigue usando `QuizGameController` y `PuzzleManager`.
- Herramienta de escritorio `VR Puzzle Academy > M5 > Import Exam Documents`
  para JSON, DOCX y PDF con texto. Presenta incidencias y permite corregir la
  vista previa antes de confirmar. Los PDF sin texto se rechazan indicando OCR;
  DOC antiguo debe convertirse a DOCX. No se usan servicios web ni de pago.
- Los IDs existentes nunca se sobrescriben sin la opción explícita Guardar como
  copia. El catálogo conserva schema v1, backup, persistencia y filtrado de
  publicados para Alumno. Una bandeja `Import/catalog-import.json` permite
  transferir catálogos del ordenador a Quest 2 y fusiona únicamente IDs nuevos.
- Unity 6000.3.27f2 ejecutó **52/52 EditMode** y **7/7 PlayMode**, sin fallos,
  omitidas ni inconclusas. XML: `/tmp/vrpa-m5-editmode-final.xml` y
  `/tmp/vrpa-m5-playmode.xml`.
- APK M5 generado: `Builds/Android/VRPuzzleAcademy-Quest2-v0.5.0-m5.apk`,
  SHA-256 `543594afaee7fb01ddc7052dbb953511de8405c4fe701c35896d566c1be2c45f`.
  `aapt` confirma `com.vrpuzzleacademy.game`, 0.5.0/código 8, ARM64, SDK
  32/34 y permiso de manos; `apksigner` confirma firma v2. La aceptación física
  del portal, SafetyFloor y persistencia M5 en Quest 2 continúa pendiente.

## M5 incremental: catálogo y roles (2026-11-30)

- Modelo versionado de asignaturas, exámenes y preguntas, con estados borrador
  y publicado. Los puzzles dinámicos se aceptan entre 6 y 12 preguntas; seis
  sigue siendo totalmente compatible.
- Persistencia en `Application.persistentDataPath/education-catalog-v1.json`,
  backup al guardar y exportación. Los dos bancos incluidos solo se usan para
  inicializar un catálogo inexistente; nunca reemplazan datos del profesor.
- Portal inicial Profesor/Alumno sobre el Canvas XR existente. Profesor puede
  crear asignaturas/borradores, publicar/despublicar y probar exámenes completos;
  Alumno solo ve publicados. Ambos usan el mismo QuizGameController/PuzzleManager.
- La selección de rol local es navegación, no seguridad. `IRoleAuthorization`
  deja preparada una futura autenticación real.
- Verificación: 44/44 EditMode y 7/7 PlayMode. La prueba específica confirma
  que Profesor ve administración y Alumno no. Importadores y editor detallado
  de preguntas continúan pendientes; no se ha generado APK M5.

## M4.5 SafetyFloor (2026-11-30)

- La etapa del puzzle crea un `SafetyFloor invisible` dinámico, sin cambiar
  MainScene: `BoxCollider` de 3,0 × 0,08 × 2,5 m, con superficie superior a
  `y=0,04 m` y sin `MeshRenderer`.
- Cada pieza se registra al concederse. Si baja de `y=-0,60 m`, vuelve a caer
  sobre su posición de almacenamiento azul; se anula cualquier ocupación de
  slot y no se emite premio. En QUIZ conserva el agarre deshabilitado y en
  PUZZLE_ASSEMBLY vuelve a quedar agarrable.
- Unity 6000.3.27f2: **38/38 EditMode** y **6/6 PlayMode** en copia aislada.
  PlayMode cubre collider, caída normal, recuperación, base azul, bloqueo por
  estado y todas las regresiones anteriores. La primera pasada PlayMode aisló
  un fixture histórico que compartía el origen; tras moverlo a su propia zona,
  la batería completa pasó.
- La prueba física específica de caída fuera de la mesa y recuperación en
  Quest 2 continúa pendiente; la aceptación de v0.4.3 permanece intacta.
- Build Android terminado con resultado `Success`:
  `Builds/Android/VRPuzzleAcademy-Quest2-v0.4.4-m45-safety-floor.apk`, SHA-256
  `0f43102063c43d172514e3b1412d742225200e7fa060eec769c75e24a8ddb65e`.
  `aapt` confirma package `com.vrpuzzleacademy.game`, versión 0.4.4/código 7,
  min SDK 32, target 34 y OpenXR/Hand Tracking; `apksigner` verifica firma v2.

## Checkpoint físico M4 v0.4.3 (2026-11-30)

- El usuario confirma en Meta Quest 2 que `VRPuzzleAcademy-Quest2-v0.4.3-m4-test.apk`
  inicia correctamente y mantiene el cuestionario, las recompensas, la caída
  progresiva, las imágenes Limón/Perro, la manipulación y el montaje del puzzle.
  Esta versión pasa a ser la referencia funcional para M4.
- SHA-256 del APK conservado: `84073bcfdd052898d7d9cf8eedbad43c94b9fb232530c9210a76cdc7d55d4365`.
  `aapt` confirma `com.vrpuzzleacademy.game`, ARM64/OpenXR, min SDK 32 y target
  34. El nombre externo es v0.4.3, aunque el manifiesto conserva todavía
  `versionName 0.4.2` y `versionCode 6`; se registra para no confundir futuras
  actualizaciones y se corregirá únicamente en el siguiente build nuevo.
- El modo Desktop Simulation permanece disponible. M4.5 añade a partir de este
  checkpoint un suelo de seguridad sin modificar MainScene ni el rig XR.

## Simulación de escritorio M4 (2026-11-26)

- Añadido el menú `VR Puzzle Academy > Testing > Desktop Simulation`. Al
  activarlo importa, si hace falta, el sample oficial XR Interaction Simulator
  de XRI 3.3.2 y lo instancia solo durante Play en MainScene. No cambia la
  escena serializada, el rig, el EventSystem ni las preferencias OpenXR.
- El `XRUIInputModule` existente ya tenía habilitado el ratón y referencias
  Point/Left Click del Starter Assets. La ventana Editor ofrece botones de
  respaldo que invocan el OnClick de Comenzar y los métodos públicos reales
  de respuesta, acceso a montaje y reinicio. Muestra pregunta, fase, aciertos,
  piezas generadas, aterrizadas/agarrables, imagen y slots. El snap de
  depuración usa `PuzzleBoard.TrySnap` y conserva la validación normal.
- La herramienta vive en `Assets/_VRPuzzleAcademy/Editor`, por lo que su código
  no entra en Android. **No se generó un APK para esta herramienta.**
- En copia aislada Unity 6000.3.27f2 compiló los ensamblados y ejecutó
  **38/38 EditMode** (`/tmp/vrpa-desktop-final-editmode.xml`) y **4/4 PlayMode**
  (`/tmp/vrpa-desktop-playmode.xml`), sin fallos ni omisiones. La prueba nueva
  recorre seis respuestas correctas, errores, duplicados, bloqueo de agarre,
  entrada al montaje y reinicio. EditMode también confirma la disponibilidad
  del sample y el ratón del módulo XR UI.
- La aceptación física de v0.4.2 y del flujo M4 en Quest 2 sigue pendiente.

## M4 recuperación tras prueba física fallida de v0.4.1 (2026-11-26)

- El usuario probó v0.4.1 en Quest 2: Comenzar no mostraba correctamente el
  cuestionario, se veían seis objetos de golpe y en magenta, y no había
  desbloqueo observable por acierto. **M4 no está aceptado**. M3/v0.3 conserva
  su validación física como referencia.
- Diagnóstico del código: `StartQuiz` inicializaba `PuzzleBoard`, cuyos seis
  marcadores eran cubos visibles antes de cualquier acierto. El material se
  creaba con `Shader.Find` en tiempo de ejecución; el shader URP Unlit no
  figuraba como dependencia en la caché del build v0.4.1, aunque Limón y Perro
  sí figuraban. El agarre se habilitaba al tocar la base, incluso en QUIZ.
- Corrección: marcadores ocultos hasta PUZZLE_ASSEMBLY, material URP Unlit
  persistente en `Resources/PuzzleImages/PuzzleSurface`, agarre deshabilitado
  durante QUIZ y habilitado al entrar al montaje. El estado permanece QUIZ
  hasta pulsar Entrar al puzzle; las piezas solo nacen del evento de premio.
- Verificación en copia aislada Unity 6000.3.27f2: **37/37 EditMode**
  (`/tmp/vrpa-m4-recovery-final-editmode.xml`) y **3/3 PlayMode**
  (`/tmp/vrpa-m4-recovery-playmode.xml`), sin fallos ni omisiones. PlayMode invocó el OnClick real
  de Comenzar y comprobó que no aparecen piezas antes del primer acierto.
- Build v0.4.2 terminado (`Build Finished, Result: Success`). APK:
  `VRPuzzleAcademy/Builds/Android/VRPuzzleAcademy-Quest2-v0.4.2-m4-recovery.apk`
  (49 MB), SHA-256 `5507a7791fa54478995eee5ddfd2a3cdf48b5d389b1471c1f46fb6784cca3574`.
  `aapt` confirma package `com.vrpuzzleacademy.game`, versión 0.4.2/código 6,
  ARM64, min SDK 32/target 34, permisos OpenXR y manos; `apksigner` confirma
  firma válida y el mismo certificado que v0.4.1. El build incluye las dos
  texturas, el material persistente y variantes URP Unlit para GLES3/Vulkan.
  El render real, pinza y snap en Quest 2 siguen pendientes de prueba física.

## Histórico M4.1 — v0.4.1 rechazado en prueba física (2026-11-26)

- Diagnóstico del v0.4 físico: `PuzzleManager.Initialize` creaba los seis cubos
  al entrar al puzzle y los situaba junto al tablero; por eso aparecían juntos
  y parecían premontados. El flujo de quiz solo contaba las recompensas.
- Ahora el quiz crea al empezar una mesa con slots vacíos y una plataforma azul.
  Cada acierto materializa una sola pieza en una posición distinta, 42 cm sobre
  la zona de almacenamiento. La pieza usa Rigidbody/collider/XRGrabInteractable;
  su interactor se habilita al colisionar con la plataforma azul. El tablero
  rechaza el snap de una pieza en cualquier slot que no sea el suyo.
- Integradas las imágenes de usuario Limón y Perro; se elige una uniformemente
  una vez por partida y se conserva. Sus originales fuera de Assets permanecen
  intactos. Las texturas importadas cubren toda la ilustración manteniendo
  proporción; la cuadrícula produce exactamente N fragmentos por cuestionario.
- EditMode Unity 6000.3.27f2: **34 Passed, 0 Failed, 0 Inconclusive, 0 Skipped**
  (`/tmp/vrpa-m4-images-final-editmode.xml`). PlayMode: **2 Passed, 0 Failed,
  0 Inconclusive, 0 Skipped** (`/tmp/vrpa-m4-images-final-playmode.xml`). Incluyen
  ambas imágenes, layouts para 4/5/6/8 piezas, almacenamiento, slots vacíos,
  aparición una vez por acierto y prueba de caída a la plataforma azul.
- La primera pasada reveló dos errores de compilación y dos fallos de prueba;
  se corrigieron antes de alcanzar los resultados aprobados arriba.
- Build de APK 0.4.1 terminado correctamente con Unity 6000.3.27f2; configuración de Android
  conserva package `com.vrpuzzleacademy.game`, ARM64, IL2CPP, min SDK 32, target
  SDK 34 y OpenXR/Hand Tracking existentes. M4 no se considera completado hasta
  volver a probar pinza, mandos, caída, agarre, snap y solución en Quest 2.
- APK listo: `VRPuzzleAcademy/Builds/Android/VRPuzzleAcademy-Quest2-v0.4.1-m4-fix.apk`
  (49 MB), SHA-256 `571ce76b3580f15e13af4a00da5cc8e862556f753c6cb9012a919822d80984bc`.
  `aapt` verificó versión 0.4.1/código 5, package, ARM64 y permisos OpenXR/
  hand tracking; `apksigner` verificó firma v2, igual a la del APK v0.4.
  ADB ve una Quest 2 autorizada, pero el APK no se instaló ni se lanzó.

## M3 aceptado físicamente; M4 listo para prueba física (2026-11-25)

- El usuario probó el APK v0.3 en Quest 2: 10/10 criterios físicos superados.
  Funcionan ambas manos, Comenzar con índice, selección de dos asignaturas,
  seis preguntas con reintentos, una pieza por acierto, contador 6/6,
  mensaje final, reinicio y respuestas mediante mandos.
- La batería EditMode de M3 terminó con 12 Passed / 0 Failed.
- M3 queda aceptado. El APK v0.3 se conserva como referencia; M4 requiere
  compilación, pruebas y validación física independientes.
- M4.1: factoría de una pieza cúbica agarrable con XRI 3.3.2, collider y
  Rigidbody. La etapa pasó 13/13 EditMode; la prueba física de mano sigue
  pendiente en Quest 2.
- M4.2: definición JSON de seis piezas y león provisional propio, con un
  fragmento de atlas asignado a una cara de cada cubo. La etapa pasó 15/15
  EditMode en la copia aislada.
- M4.3/M4.4: tablero 3×2 con snap discreto y validador por ID, cara y giro;
  las etapas pasaron 18/18 y 19/19 EditMode respectivamente. Se añadió una
  regresión para evitar que una pieza rechazada en una casilla ocupada se
  redirija automáticamente a otra.
- M4.5: la pantalla 6/6 ofrece Entrar al puzzle y crea una única mesa con
  seis cubos. Comprobar muestra Puzzle Resuelto/Incorrecto; Reiniciar vuelve a
  bienvenida. Unity compiló y ejecutó 23/23 EditMode (incluidos M3, XR y una
  regresión de snap) y 1/1 PlayMode en la copia aislada.
- M4.6: build Android final terminado con Unity 6000.3.27f2. APK ARM64/IL2CPP
  en `VRPuzzleAcademy/Builds/Android/VRPuzzleAcademy-Quest2-v0.4-m4.apk`;
  paquete `com.vrpuzzleacademy.game`, versión 0.4.0 (código 4), target 34,
  permiso OpenXR Hand Tracking. SHA-256:
  `979b85ea86726fa54925eb1c57cfe9d6538b27ba6e6a3f6025582be593053e35`.
- El APK no se ha instalado ni probado físicamente en esta ejecución. M4 sigue
  pendiente de validar pinza, giros, snap, posiciones/orientaciones y lectura
  de la interfaz en Quest 2; no se acepta el hito todavía.

## Registro de M3 (2026-11-25)

- M2 quedó validado físicamente en Quest 2 con el APK v0.2: arranque,
  MainScene, ambas manos y Comenzar por mando o toque de índice.
- M3 añade dos bancos JSON locales (Interfaces de Usuario y Accesibilidad de
  Interfaces), selección en bienvenida, seis preguntas por partida, cuatro
  respuestas, reintentos y una pieza por acierto.
- La fase Puzzle muestra el acceso preparado tras 6/6; el rompecabezas físico
  se implementará en M4. M3 aún requiere prueba física en Quest 2.
- Roslyn compiló `VRPuzzleAcademy.Quiz`, `Assembly-CSharp`,
  `Assembly-CSharp-Editor` y `VRPuzzleAcademy.EditorTests` (exit code 0).
- Unity 6000.3.27f2 ejecutó la batería EditMode en una copia temporal aislada:
  **12 passed, 0 failed**, incluido el test de selector, Start, botones y XR.
  La batería se repitió después del build Android con el mismo resultado.
- El proyecto original conserva un `UnityLockfile`; la ejecución EditMode se
  realizó sobre una copia temporal aislada para respetar el Editor.
- APK M3 Android ARM64/IL2CPP generado en copia aislada y copiado a
  `VRPuzzleAcademy/Builds/Android/VRPuzzleAcademy-Quest2-v0.3-m3.apk`.
  El manifiesto declara `com.vrpuzzleacademy.game`, versión 0.3.0 (código 3),
  y el APK contiene `lib/arm64-v8a/libil2cpp.so` y OpenXR Hands.
- SHA-256 del APK M3: `5da05324b8a170b6a0457e9c61aa417f6c666f6f67bfad331b884f926c24b9a6`.
  El APK v0.2 permanece intacto como referencia.
- ADB detecta Quest 2 como `unauthorized`; la instalación y aceptación física
  requieren aprobar la depuración USB dentro del visor.

## Hito M2 validado físicamente (2026-11-25)

El usuario confirma que el APK v0.2 arranca en Meta Quest 2, muestra MainScene,
sigue ambas manos y permite pulsar Comenzar tanto con mandos como con el dedo
índice. La validación XR y las pruebas EditMode previas se superaron. M2 queda
aceptado físicamente; el trabajo actual pasa a M3. Los diagnósticos históricos
de M2 que aparecen más abajo describen el estado anterior a esta aceptación.

## Histórico de M2 (revisión anterior: 2026-11-01)

## Diagnóstico vigente del validador (2026-11-01)

Los controladores del prefab oficial usan `NearFarInteractor`, no `XRRayInteractor`; son tipos distintos en XRI 3.3.2. El validador inspecciona ahora el tipo real y sus `XRInputButtonReader`/`XRInputValueReader`, sigue el lector ObjectReference de UI Press y emite `[QuestHandsSetup][UI-DIAG]` con ruta y condiciones. `Interaction Manager: None` es válido si hay un único manager en escena: XRI lo descubre en Awake/OnEnable. No se modificaron escena ni prefabs en esta revisión. Roslyn compiló ambos ensamblados con exit code 0; Validate y Test Runner del Editor siguen pendientes. No se generó APK.

## Estado actual tras la inspección XR UI

MainScene serializa un solo `XRInteractionManager`. El validador inspecciona `NearFarInteractor`; el prefab oficial Hands Demo aplica a su UI Press reader el modo `ObjectReference` hacia `ReleaseThresholdButtonReader`, que referencia las acciones correctas. El Canvas, módulo UI y callback se conservaron. Roslyn compiló los ensamblados; no se ejecutó Unity en segundo proceso ni el Test Runner. Validación desde menú y prueba física Quest 2 pendientes; APK v0.2 no generado.

## Hito actual: M2 — corregir UI XR y validar interacción en Quest 2

| Comprobación | Resultado | Estado |
| --- | --- | --- |
| Host / Unity | CachyOS x86_64; Unity Editor 6000.3.27f2 | Verificado en el entorno y `ProjectVersion.txt` |
| Módulos Android | AndroidPlayer instalado; SDK platforms 34–36, Build Tools 36.0.0, NDK r27c `27.2.12479018`, OpenJDK 17.0.18 | Verificado por archivos/versiones; falta confirmar compilación APK en Editor |
| Paquetes XR | XR Management 4.5.4, OpenXR 1.15.1, XRI 3.3.2, XR Hands 1.6.3 resueltos en `Library/PackageCache` | Verificado; Meta XR SDK no está instalado |
| MainScene | Contiene XR Origin Hands, panel UI, EventSystem y exactamente un XRInteractionManager; está habilitada | Inspección del YAML actual; falta validar dentro del Editor abierto |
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
| Prueba física | El usuario probó v0.1 en Quest 2: arranque, MainScene, tracking de ambas manos y rays confirmados; Start no responde | Resultado v0.1 confirmado; validar nuevo setup y volver a probar antes de cerrar K-008 |
| Primer APK en Quest 2 | El usuario confirma que arranca, muestra MainScene, ambas manos siguen y los rayos de mandos aparecen; Start no responde al toque ni al rayo | Observación física reportada el 2026-11-01; interacción fallida |
| Diagnóstico UI serializado actual | Canvas World Space y cámara XR; el raycaster era el estándar. EventSystem con XRUIInputModule pero referencias de acción nulas. Controller rays usan InputActionReference de XRI. Start tiene un callback Activate Runtime Only | Inspección YAML y prefabs oficiales XRI 3.3.2 |
| Corrección UI preparada | TrackedDeviceGraphicRaycaster, acciones persistentes del módulo, validador de rays por mapa lateral y pruebas de configuración/OnClick | Cambios serializados y compilados externamente; falta validar y correr Edit Mode en Unity |
| Nuevo APK | No generado | Pendiente; conservar ARM64/IL2CPP y package name com.vrpuzzleacademy.game |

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

## Resultado de primer APK y avance UI (2026-11-01)

- El usuario confirmó físicamente en Quest 2: app arranca, MainScene se muestra, ambas manos siguen y rayos de mandos aparecen; `Comenzar` no responde por poke ni rayo.
- La revisión de MainScene encontró un `GraphicRaycaster` normal, campos Point/Click/Submit/Cancel vacíos en XRUIInputModule y OnClick conectado una vez a `WelcomeButton.Activate()` Runtime Only según la escena/confirmación vigente.
- Los dos controller XRRayInteractor de los prefabs oficiales ya usaban `InputActionReference` UI Press/UI Press Value desde su mapa izquierdo/derecho; el validador confundía esto con los `ReleaseThresholdButtonReader` de las manos.
- Se corrigió el raycaster del Canvas, se asignaron referencias persistentes del preset XRI al XRUIInputModule y se actualizó setup/validador y pruebas. No se tocaron prefabs oficiales ni versiones de paquetes.
- Roslyn compiló los assemblies Editor y EditorTests en `/tmp`. Test Runner Unity bloqueado por guard que detecta otra instancia abierta; no se tocaron locks. APK v0.2 no generado y aceptación física pendiente.
- Próximo paso en la instancia Unity abierta: dejar terminar compilación, ejecutar `Hands > 2. Configure Quest 2 hand tracking`, luego `Hands > 3. Validate Quest 2 hand setup` y tests Edit Mode. No se declara resuelto antes de validación y prueba física Quest 2.

## Validación UI de controladores (2026-11-01)

- El usuario confirma que Unity 6.3 sale de Safe Mode y compila, que `WelcomeButton.Activate()` está conectado como Runtime Only y que las manos/rayos se ven en Quest 2.
- La validación anterior daba un falso negativo: los rays de mando usan `InputSourceMode.InputActionReference` con las acciones del mapa lateral; los `ReleaseThresholdButtonReader` `ObjectReference` son interactors adicionales de las manos.
- MainScene ahora serializa las referencias oficiales `XRI UI/Point`, `Click`, `Submit` y `Cancel`. El setup conserva/configura las referencias directas de mando y el validador comprueba las acciones del mapa izquierdo/derecho.
- Compilación externa de ambos ensamblados: exit code 0. Test Runner y validación de Unity pendientes: el comando batch fue bloqueado al detectar otra instancia abierta con el proyecto; no se tocaron locks.
- La aceptación de poke y rayo sigue pendiente en Quest 2. No generar APK v0.2 ni marcar resuelto antes de que pase Validate en Unity y se observe la interacción física.

## Diagnóstico XR UI actualizado (2026-11-01)

> Histórico: esta inspección anterior identificó el wrapper de UI Press, pero asumió que el componente controlador era `XRRayInteractor`. El contraste con el script/API del paquete 3.3.2 documentado arriba corrige esa suposición: el rig usa `NearFarInteractor`.

- MainScene instancia los prefabs oficiales en `XR Origin Hands (XR Rig)/Camera Offset/Left Controller/Near-Far Interactor` y `.../Right Controller/Near-Far Interactor`. El Hands Demo sobrescribe en ambos el reader a `ObjectReference`, con componente lateral `ReleaseThresholdButtonReader`; sus valueInput references son las acciones UI Press/Value correctas del mismo asset y mapas izquierdo/derecho. El validador anterior solo aceptaba `InputActionReference` directa y daba un falso negativo.
- MainScene no tenía ningún XRInteractionManager; los prefabs dejan la referencia vacía para que la escena proporcione el manager. El conteo 0 era real. Se añadió uno a la raíz serializada de MainScene usando el script GUID oficial de XRI 3.3.2 y una prueba EditMode que exige exactamente uno.
- Corrección actual: el validador sigue el reader ObjectReference oficial, comprueba el tipo, los nombres y mapas de acciones y que las referencias sean subassets del asset XRI Starter Assets. No se reescribieron referencias de prefabs ni se tocó el seguimiento de manos.
- Se conservan el Canvas World Space, cámara XR, TrackedDeviceGraphicRaycaster, XRUIInputModule con acciones XRI UI persistentes y único listener `WelcomeButton.Activate()` Runtime Only.
- Pendiente ejecutar la compilación/importación en el Editor abierto, el menú Validate y las pruebas EditMode. No se abrió una segunda instancia, no se generó APK ni se declara resuelta la interacción física.

## Verificación de este avance (2026-10-31)

- Roslyn de Unity `6000.3.27f2` compiló `Assembly-CSharp-Editor` con response files actuales: exit code 0, sin salida de errores/warnings.
- Auditoría estática: cuatro prefabs visuales y `.meta` byte a byte iguales a XRI PackageCache; sus GUIDs están referenciados correctamente. `XR Origin Hands` conserva el GUID oficial de `HandVisualizer`; XRI sample asmdef incluye referencia `Unity.XR.Hands`.
- No se ejecutó Unity Editor ni se modificó MainScene en este avance. La importación/re-resolución y Console quedan pendientes.
- Corregido conteo del validador para distinguir manos de controladores; comprobaciones de cámara, UI XR y manager endurecidas. La prueba Edit Mode requiere ejecutar Unity Test Runner; no hay aceptación física Quest.
- Validación adicional: compilación Roslyn de fuentes editor + prueba Edit Mode pasó con exit code 0 y referencias de Unity Test Runner. La ejecución NUnit dentro del Editor permanece pendiente.
