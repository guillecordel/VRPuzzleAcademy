# Incidencias conocidas

## K-033 — M5.3 requiere aceptación física en Quest 2

- Fecha: 2026-12-05. Fase: M5.3. Severidad: gate físico.
- El código coloca el Quiz a 1,2 m y escala su panel de forma independiente.
  El Editor verifica pose y orientación, pero no la legibilidad binocular,
  distancia percibida ni solapamiento visual con el tablero en el visor.
- La causa del ascenso era el `CharacterController` heredado del rig XRI, con
  `stepOffset=0,5 m`, junto con la máscara de suelo 51 que incluía los colliders
  de la mesa en Default. Durante puzzle se excluyen esos objetos de la máscara
  de gravedad y se limita el escalón a 0,02 m; un aviso visual no físico marca
  la proximidad. La prueba automatizada no reemplaza el room scale real.
- Estado: build v0.5.3 listo; confirmar en Quest 2 que la mesa bloquea sin
  elevación, que la altura de cámara se mantiene y que manos/mandos alcanzan
  piezas y slots. M5.3 permanece sin validar físicamente.

## K-034 — Publicación GitHub detenida por autenticación local

- Fecha: 2026-12-05. Fase: entrega M5.3. Severidad: bloqueo de publicación.
- No hay remoto configurado. `gh auth status` informa que el token activo de
  `guillecordel` es inválido y `gh repo list` no pudo conectar con la API. No se
  ha podido determinar remotamente si ya existe `VRPuzzleAcademy`, ni crear o
  publicar un repositorio.
- Resolución pendiente: reautenticar `gh` como la cuenta del usuario; después
  comprobar el repositorio existente o crear `VRPuzzleAcademy` privado y hacer
  push sin force.

## K-032 — M5.2 pendiente de validación física en Quest 2

- Fecha: 2026-12-04. Fase: M5.2. Severidad: gate físico.
- Automatización y build pasan, pero debe confirmarse que el panel aparece una
  sola vez delante de la dirección real de la cabeza, a distancia cómoda, y
  que se mantiene bien orientado durante Quiz/Puzzle sin moverse con la cabeza.
- También falta validar con manos y mandos las páginas de asignaturas, el
  filtrado de exámenes, Volver y el inicio exacto del examen seleccionado.

## K-031 — Canvas fijo podía quedar detrás del usuario

- Fecha: 2026-12-04. Fase: M5.2. Severidad: alta. Estado: corregida en código.
- MainScene guardaba el Canvas en coordenadas mundiales fijas y no consideraba
  la dirección horizontal inicial elegida por el runtime de Quest.
- Se espera una pose Head válida durante dos frames y se coloca el Canvas una
  vez a 1,7 m. La prueba matemática cubre dirección, distancia, verticalidad y
  cara visible; la corrección física se considera pendiente hasta probar M5.2.

## K-030 — Teclado World Space M5.1 validado para creación de contenido

- Fecha: 2026-12-02; validación física comunicada 2026-12-04. Fase: M5.1.
- El usuario confirma que Profesor permite crear contenido y que asignaturas y
  exámenes se guardan y aparecen en Alumno. Estado: resuelta para el flujo
  principal de creación; la evaluación ergonómica detallada continúa en M5.2.
- La alternativa de overlay del sistema Meta exige Meta XR Core SDK/OVRManager,
  dependencias ausentes en esta arquitectura OpenXR y cuya incorporación
  contradiría la restricción de no cambiar paquetes XR. Se mantiene XRI 3.3.2.

## K-029 — Importaciones rechazadas se marcaban como procesadas

- Fecha: 2026-12-02. Fase: M5. Severidad: alta. Estado: corregida.
- Un JSON de examen individual se deserializaba como catálogo vacío; la fusión
  añadía cero exámenes y aun así el archivo recibía sufijo `.imported-*`.
- `TryMerge` exige ahora al menos un ID de examen nuevo. Ante rechazo conserva
  `catalog-import.json` y escribe `.error.txt`; el renombrado se reserva al
  éxito. Una prueba usa el archivo de transferencia final y confirma 3
  asignaturas/3 exámenes al combinarlo con los dos iniciales.

## K-026 — Selección local de Profesor no autentica identidad

- Fecha: 2026-11-30. Fase: M5. Severidad: alta para despliegue no supervisado.
- El prototipo separa navegación y permisos mediante `IRoleAuthorization`, pero
  la selección local no demuestra quién es profesor. No debe presentarse como
  una medida real de seguridad.
- Estado: arquitectura extensible preparada; proveedor de identidad pendiente.

## K-028 — M5 y SafetyFloor pendientes de aceptación física

- Fecha: 2026-12-01. Fase: M4.5/M5. Severidad: gate físico.
- Automatización y build pasan, pero falta comprobar en Quest 2 la legibilidad
  y pulsación del editor, la persistencia tras reiniciar, un examen transferido
  y la recuperación de piezas mediante SafetyFloor. M5 no se declara aceptado.

## K-027 — Importación documental M5 implementada en escritorio

- Fecha: 2026-11-30; resuelta 2026-12-01. Fase: M5.
- JSON, DOCX y PDF textual disponen de vista previa y validación. La prueba real
  usa `pdftotext`; un PDF sin texto produce aviso de OCR. DOC antiguo se rechaza
  con instrucción de convertirlo a DOCX. Resultado: 52/52 EditMode.
- Límite: el ordenador de autoría necesita Poppler/`pdftotext`; no se incluye
  OCR ni conversor DOC dentro del APK.

## K-025 — SafetyFloor pendiente de prueba física en Quest 2

- Fecha: 2026-11-30. Fase: M4.5. Severidad: gate físico.
- Automatización: 38/38 EditMode y 6/6 PlayMode. El collider invisible detiene
  una pieza y la recuperación respeta QUIZ/PUZZLE_ASSEMBLY en física del Editor.
- Pendiente: dejar caer una pieza fuera de la mesa con manos y mando, recogerla
  desde el suelo, y forzar la recuperación bajo el límite en Quest 2 sin
  afectar la base azul ni el tablero.

## K-024 — El APK denominado v0.4.3 conserva metadatos Android 0.4.2

- Fecha: 2026-11-30. Fase: checkpoint M4. Severidad: baja.
- El archivo validado físicamente se llama `VRPuzzleAcademy-Quest2-v0.4.3-m4-test.apk`,
  pero `aapt` informa `versionName 0.4.2` y `versionCode 6`.
- No afecta al comportamiento confirmado en Quest 2. El próximo APK debe usar
  un `versionCode` superior y un nombre/versionName coherentes, sin sobrescribir
  este archivo de referencia.
- Estado: resuelto para builds nuevos. M5 declara 0.5.0/código 8; el APK v0.4.3
  se conserva intacto como referencia histórica.

## K-023 — La simulación de escritorio no valida la interacción física Quest 2

- Fecha: 2026-11-26. Fase: M4. Severidad: límite de verificación.
- El menú Desktop Simulation usa dispositivos simulados XRI y el ratón del
  XRUIInputModule existente. La ventana Editor permite comprobar flujo,
  recompensas, caída, slots y validación con los métodos reales del juego.
- Pendiente confirmar en el Editor gráfico que el sample importado toma el
  control del rig y que el ratón o los dispositivos simulados pulsan los
  botones. La pinza, el render y la estabilidad en Quest 2 siguen requiriendo
  prueba física. El flujo M4 sí fue aceptado posteriormente con el APK v0.4.3;
  este límite continúa aplicando a cambios nuevos como SafetyFloor y M5.

## K-022 — Regresión física del APK v0.4.1: quiz y materiales M4

- Fecha: 2026-11-26. Fase: M4. Severidad: crítica para la experiencia.
- Reproducción: instalar v0.4.1 en Quest 2 y pulsar Comenzar; la primera
  pregunta no aparece correctamente y se ven seis objetos magenta como un
  rompecabezas premontado. Las piezas no siguen el desbloqueo esperado.
- Diagnóstico comprobado en código: `PuzzleBoard.Initialize` dibujaba seis
  marcadores cúbicos al pulsar Comenzar, antes de aciertos. Los materiales M4
  dependían solo de `Shader.Find` de URP Unlit, sin referencia serializada al
  shader en los assets del puzzle; la caché del build v0.4.1 incluía ambas
  texturas, pero no `Unlit.shader` como dependencia. La ausencia del shader
  en Android es la explicación más probable del magenta y del fallo de inicio;
  falta logcat del dispositivo para confirmarla de forma directa.
- Otro defecto confirmado: `PuzzlePiece.OnCollisionEnter` activaba agarre al
  aterrizar durante QUIZ. Ahora se habilita únicamente al entrar en montaje.
- Estado: corrección automatizada 37/37 EditMode y 3/3 PlayMode. APK v0.4.2
  compilado correctamente; aceptación
  pendiente de prueba física de imagen, flujo y pinza en Quest 2.

## K-018 — M4 pendiente de prueba física en Quest 2

- Fecha: 2026-11-25. Fase: M4. Severidad: gate de aceptación.
- Reproducción: completar 6/6 preguntas y manipular los seis cubos con pinza
  y mandos en Quest 2; comprobar snap, orientaciones y UI.
- Estado: el usuario probó v0.4 y confirmó que las piezas aparecían juntas,
  parecían montadas y no se podían manipular adecuadamente. Causa: el juego
  creaba todas las piezas al entrar al puzzle y las agrupaba junto al tablero;
  los aciertos no controlaban la aparición individual. Se corrigió ese flujo.
  La respuesta física del correctivo, la pinza, legibilidad y estabilidad del
  snap siguen pendientes de Quest 2. Ver M4.1 correctivo en STATUS y plan M4.
- Resolución requerida: ejecutar `docs/TEST_PLAN_M4.md` en el visor y registrar
  defectos concretos. M4 no está aceptado hasta ese resultado.

## K-020 — Histórico de hipótesis para v0.4.1, rechazada físicamente

- Fecha: 2026-11-26. Fase: M4.1 correctivo. Severidad: gate físico.
- Reproducción: con el nuevo APK, responder correctamente y observar que cada
  pieza cae individualmente en la plataforma azul, queda agarrable tras
  aterrizar y no ocupa un slot hasta que el usuario la coloque.
- Estado histórico: lógica y física simulada verificadas por 34 EditMode y 2 PlayMode,
  pero la prueba física posterior del usuario rechazó v0.4.1; ver K-022.
  APK v0.4.1 generado y verificado, SHA-256
  `571ce76b3580f15e13af4a00da5cc8e862556f753c6cb9012a919822d80984bc`.
  ADB detecta una Quest 2 autorizada; no se instaló ni se abrió el APK. La
  prueba física posterior encontró la regresión K-022. No usar este APK para
  validar M4.

## K-021 — Licencia de imágenes aportadas

- Fecha: 2026-11-26. Fase: M4.1 correctivo. Severidad: distribución externa.
- Procedencia: archivos `puzzle_limon.jpg` y `puzzle_perro.jpg` facilitados por
  el usuario. Los originales siguen en `VRPuzzleAcademy_PuzzleImages/` sin
  modificación; las copias Unity se importaron en PNG.
- Estado: los derechos de redistribución no están verificados. Uso de pruebas
  internas preparado; confirmar licencia antes de publicar el APK externamente.

## K-019 — La primera compilación M4 agotó `/tmp`

- Fecha: 2026-11-25. Fase: build M4. Severidad: bloqueó ese intento.
- Reproducción: compilar Android IL2CPP desde una copia de 7,6 GB sobre el
  tmpfs de `/tmp`; Gradle no pudo copiar `libunity.so` y `libil2cpp.so`.
- Estado: resuelto. La compilación posterior desde la copia ignorada
  `Builds/M4VerificationProject` terminó correctamente; APK verificado para
  ARM64/IL2CPP, package name y versión 0.4.0. No se sobrescribieron APKs
  anteriores.

## K-015 — M3 aceptado en Quest 2

- Fecha: 2026-11-25. Fase: M3. Severidad: gate de aceptación.
- Reproducción: generar un APK con M3 y completar las seis preguntas por toque
  de índice y por mando en Meta Quest 2.
- Estado: resuelto. El usuario confirmó 10/10 criterios físicos con el APK
  v0.3; 12/12 pruebas EditMode habían pasado. No se observaron fallos M3.

## K-017 — Quest 2 requiere autorización de depuración USB

- Fecha: 2026-11-25. Fase: instalación del APK M3. Severidad: bloquea la
  instalación por ADB, no la compilación.
- Reproducción: `adb devices -l` detecta el visor con estado `unauthorized`.
- Estado: APK v0.3 generado y verificado; pendiente de que el usuario acepte
  la solicitud de depuración USB dentro de Quest 2.
- Resolución: aceptar la solicitud en el visor y repetir `adb devices -l`
  hasta ver `device`; entonces instalar el APK M3.

## K-016 — El proyecto original está bloqueado por Unity durante la verificación M3

- Fecha: 2026-11-25. Fase: verificación EditMode. Severidad: no bloquea el
  desarrollo, pero impide ejecutar batch sobre la ruta original.
- Reproducción: `Unity -batchmode -runTests` sobre `VRPuzzleAcademy` informa
  que otra instancia tiene el proyecto abierto. `Temp/UnityLockfile` existe.
- Estado: no se alteró el lock. Una copia temporal independiente compiló y
  ejecutó 12/12 pruebas EditMode; la comprobación final en el Editor original
  sigue pendiente.

## Actualización de aceptación M2 (2026-11-25)

El usuario probó el APK v0.2 en Quest 2: MainScene, ambas manos y el botón
Comenzar por mando y toque de índice funcionan. K-008 y el gate físico M2 se
consideran resueltos. Los apartados históricos siguientes conservan sus pasos
de diagnóstico y resultados anteriores.

## K-014 — Prueba de fuente de NearFarInteractor resolvía el prefab exterior

- Fecha: 2026-11-01
- Fase: M2, regresión EditMode del prefab anidado.
- Reproducción: `MainScene_HasXRUIInputAndStartButtonCallback` fallaba al esperar que `PrefabUtility.GetCorrespondingObjectFromSource(interactor)` apuntase a `Left_NearFarInteractor.prefab`; Unity devolvía `Hands Interaction Demo/Prefabs/XR Origin Hands (XR Rig).prefab`.
- Causa: `GetCorrespondingObjectFromSource` devuelve la fuente correspondiente en la instancia/prefab exterior de la jerarquía anidada. El rig oficial `XR Origin Hands` contiene instancias anidadas de `Right_NearFarInteractor.prefab` (GUID `b200f6587d118224eba8467281481800`) y `Left_NearFarInteractor.prefab` (GUID `3df3e1220f2164f448701a6de8084f92`).
- Corrección: la prueba usa `PrefabUtility.GetCorrespondingObjectFromSourceAtPath(interactor, expectedPrefabPath)` y exige que devuelva un objeto no nulo cuya ruta sea exactamente el prefab oficial esperado. Se verifica cada lado por separado; permanecen las aserciones del tipo NearFarInteractor, UI Interaction y acciones UI Press/UI Press Value.
- No se modificó MainScene ni ningún prefab. `Assembly-CSharp-Editor` y `VRPuzzleAcademy.EditorTests` compilaron con Roslyn y response files del proyecto (exit code 0). La ejecución de EditMode sigue pendiente dentro de la instancia abierta; no se abrió otra instancia ni se generó APK.

## K-013 — Validador busca XRRayInteractor cuando el rig oficial usa NearFarInteractor

- Fecha: 2026-11-01
- Fase: M2, diagnóstico solicitado del error recurrente.
- Hallazgo en código instalado de XRI 3.3.2: `NearFarInteractor` (`Runtime/Interaction/Interactors/NearFarInteractor.cs`) es una clase distinta que hereda `XRBaseInputInteractor` e implementa `IXRRayProvider`/`IUIHoverInteractor`; no deriva de `XRRayInteractor`. Tiene sus propias propiedades `enableUIInteraction`, `uiPressInput` (`XRInputButtonReader`) y `uiScrollInput` (`XRInputValueReader<Vector2>`).
- Los objetos de controlador `Left Controller/Near-Far Interactor` y `Right Controller/Near-Far Interactor` usan este componente `NearFarInteractor` (script GUID `25a07ef133a37d140a87cdf1f1c75fdf`). `XRRayInteractor` usa otro script GUID (`6803edce0201f574f923fd9d10e5b30a`) y no es el tipo instalado en esos GameObjects.
- `XR Origin Hands (XR Rig)` modifica los lectores UI Press de NearFar a `ObjectReference`, enlazándolos a `ReleaseThresholdButtonReader` lateral. El `valueInput` de esos lectores conserva referencias persistentes `UI Press` y `UI Press Value` del mismo asset XRI y sus mapas izquierda/derecha. UI Scroll usa `XRInputValueReader<Vector2>` y referencias del asset XRI.
- La condición que fallaba era `FindControllerRayInteractors(...).Any(!HasConfiguredRayUiPressInput(...))`: filtra por `XRRayInteractor` y lee `XRRayInteractor.uiPressInput`, en vez de buscar el `NearFarInteractor` real. Se añade diagnóstico temporal `[QuestHandsSetup][UI-DIAG]` por ruta que imprime tipo, modo y referencias de Press/Scroll, estado UI, validación de mapa y Manager.
- XRI 3.3.2 documenta `XRBaseInteractor.interactionManager` como “will find one if null”; `Awake`/`OnEnable` llaman `FindOrCreateInteractionManager`, que busca un manager existente antes de crear uno. Con exactamente uno en MainScene, dejar el campo serializado en `None` es válido; el validador ya no exige asignación explícita y sí detecta referencias no nulas a un manager distinto.
- No se cambió MainScene, los prefabs ni los valores de entrada. Corrección limitada al validador y prueba EditMode sobre la instancia de MainScene que utiliza los prefabs oficiales reales. Assembly-CSharp-Editor y EditorTests compilan con Roslyn y response files de Unity (exit code 0); el log, Validate y Test Runner en el Editor abierto siguen pendientes. No se genera APK ni se declara validación completada.

## K-012 — Diagnóstico anterior de XR UI (causas corregidas y precisadas en K-013)

- Fecha: 2026-11-01
- Fase: M2, inspección previa a la corrección.
- Diagnóstico serializado (antes de modificar archivos): MainScene instancia `XR Origin Hands (XR Rig)` (`XR Origin Hands (XR Rig)/XR Origin (XR Rig)`). Las ramas relevantes son `Left Controller/Near-Far Interactor` (prefab oficial `Left_NearFarInteractor.prefab`, GUID `3df3e1220f2164f448701a6de8084f92`) y `Right Controller/Near-Far Interactor` (prefab oficial `Right_NearFarInteractor.prefab`, GUID `b200f6587d118224eba8467281481800`).
- En ambos rays, el prefab XRI serializa `m_EnableUIInteraction: 1` y `m_UIPressInput.m_InputSourceMode: 2` (InputActionReference), con acciones `UI Press` / `UI Press Value` de `XRI Left Interaction` (fileIDs `-6395602842196007441` / `71106601250685021`) y `XRI Right Interaction` (`3279264004350380116` / `-5908353012961274365`), todas del asset `XRI Default Input Actions` GUID `c348712bda248c246b8c49b3db54643f`.
- El prefab de manos instala `ReleaseThresholdButtonReader` en objetos `UI Press Input` (componentes `488363206831216342` izquierdo y `781544023858974861` derecho). Sus referencias apuntan a las acciones correctas. En las instancias anidadas de controller rays, `XR Origin Hands` sobrescribe deliberadamente `m_UIPressInput.m_InputSourceMode` a `3` (ObjectReference) y `m_ObjectReferenceObject` al lector lateral correspondiente: lado izquierdo a `488363206831216342`, derecho a `781544023858974861`. Por tanto, el valor efectivo no es el modo 2 del prefab base; el validador debe seguir y validar el lector referenciado, no exigir una InputActionReference directamente en el reader del ray.
- `XRUIInputModule` en el único `EventSystem` y los dos `UI Press` de controladores comparten el mismo asset de acciones (GUID anterior). El módulo referencia `XRI UI/Point`, `Click`, `Submit`, `Cancel`. `Welcome Panel` es World Space, referencia la cámara XR y lleva `TrackedDeviceGraphicRaycaster`; no tiene el `GraphicRaycaster` estándar. `Start Button` tiene exactamente el callback persistente `WelcomeButton.Activate()` (`RuntimeOnly`, un listener).
- Diferencia real restante: no hay componente `XRInteractionManager` en la escena serializada ni en el rig/prefab oficial; los interactors dejan `m_InteractionManager: {fileID: 0}` para que la escena aporte uno. El error de conteo 0 es correcto, no un falso negativo.
- Causa del error de UI: `HasConfiguredRayUiPressInput` solo acepta `InputActionReference` en `XRRayInteractor.uiPressInput`, aunque el prefab oficial Hands Demo aplica a las instancias de controller ray un reader ObjectReference enlazado a `ReleaseThresholdButtonReader`. Es un falso negativo del validador, no una referencia ausente. No hay motivo para alterar las acciones persistentes oficiales.
- Estado: corrección aplicada estáticamente en código y MainScene. Assembly-CSharp-Editor y EditorTests compilan mediante Roslyn con response files de Unity (exit code 0); Test Runner y menú Validate en el Editor abierto pendientes. La prueba física Quest 2 sigue pendiente y no se declara validada/resuelta la interacción.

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

## K-005 — `OpenXRFeature` no se resolvía en el script de configuración

- Fecha: 2026-10-30
- Fase: M2
- Reproducción: Unity reportó `QuestHandsSetup.cs(144,40): error CS0246: The type or namespace name 'OpenXRFeature' could not be found` en la firma de `SetEnabled`.
- Severidad: Bloqueante para compilar los comandos de configuración XR.
- Causa: el script usaba `OpenXRFeature` desde `UnityEngine.XR.OpenXR.Features`, pero faltaba el `using` de ese namespace. `com.unity.xr.openxr` 1.15.1 sí estaba fijado en `Packages/manifest.json`, resuelto en `packages-lock.json` y presente en `Library/PackageCache`; no había `.asmdef` del proyecto que requiriera referencia manual.
- Estado: Corregida en código; falta confirmar la recarga/Console del Editor activo.
- Resolución: añadido `using UnityEngine.XR.OpenXR.Features;`. La compilación con Roslyn y response files de Unity detectó además que `Sample.FindByPackage` devuelve `IEnumerable<Sample>` y que `Sample` es un struct; se corrigieron la firma del helper y la comprobación de ausencia. Se migraron también APIs obsoletas a `NamedBuildTarget.Android` y `TMP_Text.textWrappingMode`. La compilación local directa con referencias/responses de Unity terminó con código 0 y sin salida de errores/warnings; esto no equivale a observar la Console del Editor.


## K-006 — Samples de manos incompletos y rig XRI con dependencias no importadas

- Fecha: 2026-10-31
- Fase: M2
- Reproducción: al importar `XR Origin Hands (XR Rig)` aparecen cuatro `Missing Nested Prefab Asset` para los visuales Quest/Android XR; al abrirlo, `Hand Visualizer` se muestra como missing script y Unity impide guardar el prefab.
- Severidad: Bloqueante para instanciar y configurar el rig de manos.
- Causa: no se encontró XR Hands `HandVisualizer` en `Assets/Samples`. El prefab oficial XRI referencia el componente por GUID `2e9813c68d7d6f44282ace8bd2d1fd46`, cuyo script y `.meta` existen en XR Hands 1.6.3 `Samples~/HandVisualizer`. Los cuatro prefabs visuales XRI sí están importados y sus bytes/metas son idénticos al PackageCache; los GUIDs del rig coinciden exactamente con sus `.meta`. El Editor registró la resolución fallida durante la importación, aunque los archivos estén presentes ahora, lo que apunta a una importación/refresh incompleta o anterior al estado actual; no hay evidencia de GUIDs incorrectos ni incompatibilidad. El asmdef de XRI ya referencia `Unity.XR.Hands`; el asmdef del visualizer sample usa referencias GUID a assemblies de paquete.
- Estado: automatización corregida para importar ambos samples y prevenir la generación de un rig placeholder. Reimportación/resolución final pendiente del Editor.
- Resolución/preparación: `Import official XRI hands samples` importa también XR Hands 1.6.3 `HandVisualizer`; configuración comprueba el GUID del script antes de mutar escena/settings. `Build first VR scene` exige e instancia el prefab XR Origin Hands para incluir tracking de cabeza/manos y poke, en vez de crear una cámara sin tracking. No se editaron prefabs oficiales ni se cambiaron GUIDs.
- Intervención: ejecutar el menú de importación actualizado, esperar recompilación y confirmar cero errores; después configurar y validar el rig. Pasos en `docs/TEST_PLAN_M1_M2.md`.

## K-007 — Validador contaba interactores poke de controladores junto con manos

- Fecha: 2026-10-31
- Fase: M2
- Reproducción: ejecutar `VR Puzzle Academy > Hands > 3. Validate Quest 2 hand setup` tras configurar el prefab oficial da `Expected two hand XRPokeInteractors, found 4`.
- Severidad: Bloquea la validación del setup aunque el rig preserve sus interactores.
- Causa: el rig base de XRI contiene poke interactors de fallback bajo `Left Controller` y `Right Controller`; el prefab Hands Demo añade un poke bajo cada rama `Left Hand` y `Right Hand`. El validador contaba todos los `XRPokeInteractor` del XR Origin.
- Estado: corregido en código y con prueba Edit Mode añadida; ejecución del Test Runner y validador del Editor pendientes.
- Resolución: conteo por tipo y rama de jerarquía exacta de cada mano. Se reforzó la validación de cámara activa dentro del único XR Origin, EventSystem/input module activos, canvas World Space y `TrackedDeviceGraphicRaycaster`; el manager debe ser único. No se eliminaron interactores ni se alteraron prefab/escena.
- Aceptación en hardware: sigue pendiente prueba de seguimiento y poke en Quest 2 real.

## K-008 — Start no recibe interacción UI en el primer APK Quest 2

- Fecha: 2026-11-01
- Fase: M2
- Reproducción: instalar el primer APK en Quest 2; MainScene y manos/controladores se muestran; apuntar y tocar `Comenzar` con índice o rayo de controlador no produce respuesta.
- Severidad: Bloqueante para la interacción inicial y el gate M2.
- Evidencia inicial: resultado físico confirmado por el usuario. La inspección actual posterior del YAML encuentra Canvas World Space y cámara XR, pero el componente serializado es `GraphicRaycaster`, no `TrackedDeviceGraphicRaycaster`; el EventSystem actual usa `XRUIInputModule`, aunque sus referencias de acciones estaban vacías. El botón está activo/interactable y su OnClick ya está conectado en Runtime Only según el estado confirmado por el usuario.
- Estado: Corrección parcial persistida por Unity batch y código; aún no resuelto. El gate requiere APK nuevo y confirmación de poke y click en Quest 2.
- Acción correctiva: UI module con referencias persistentes del preset XRI; Canvas cambiado a `TrackedDeviceGraphicRaycaster`. Los rays de mando conservan sus InputActionReferences de XRI 3.3.2. Validación del Editor y aceptación física Quest 2 pendientes.

## K-009 — Safe Mode: enum de OnClick y plugin Version Control desconocido

- Fecha: 2026-11-01
- Fase: M2 / recuperación de compilación
- Reproducción: abrir `VRPuzzleAcademy` en Unity 6.3 LTS; `QuestHandsSetup.cs` no compila por `UnityEventCallState.Void`, y Version Control avisa `Unknown version control plugin: Unity Version Control`.
- Severidad: Bloqueante para salir de Safe Mode.
- Causa: `m_Mode` del persistent UnityEvent representa `PersistentListenerMode` (tipo de argumento), no `UnityEventCallState`; `PersistentListenerMode.Void` es el modo de listener sin parámetros. `m_CallState` representa cuándo invocar, donde corresponde `UnityEventCallState.RuntimeOnly`. El asset del proyecto forzaba `m_Mode: Unity Version Control` sin plugin disponible.
- Estado: Corregido en fuente/configuración; compilación dentro del Editor pendiente de confirmación humana.
- Resolución: se usa `PersistentListenerMode.Void` para `m_Mode` y `UnityEventCallState.RuntimeOnly` para `m_CallState`; `VersionControlSettings.asset` usa `Visible Meta Files`, compatible con Git y con `.meta`. No se cambiaron paquetes ni escena/prefabs.
- Verificación pendiente: Unity debe salir de Safe Mode sin errores. Git sigue siendo el control de versiones externo; Unity Version Control no es necesario para operar el repositorio Git.

## K-010 — Falso negativo del validador de UI Press en controladores (diagnóstico anterior, sustituido por K-012)

- Fecha: 2026-11-01
- Fase: M2
- Reproducción: abrir MainScene y ejecutar `VR Puzzle Academy > Hands > 3. Validate Quest 2 hand setup`; la validación reporta que los XRRayInteractor no tienen UI interaction/UI Press configurados.
- Severidad: Bloquea validación y preparación reproducible del APK v0.2; los rayos de mando sí se muestran en Quest 2.
- Causa: los rayos de los controladores usan `InputSourceMode.InputActionReference`, no `ObjectReference`. El validador buscaba un `ReleaseThresholdButtonReader` bajo las ramas de controlador y rechazaba la configuración oficial. Los `ReleaseThresholdButtonReader` pertenecen a los interactors adicionales bajo las ramas de manos. El asset usa `UI Press` / `UI Press Value` en los mapas izquierdo y derecho. Además, MainScene tenía las cuatro referencias del `XRUIInputModule` vacías y el Canvas conservaba un `GraphicRaycaster` estándar sin `TrackedDeviceGraphicRaycaster`, lo que sí impedía entrada XR aunque el rayo llegase al plano.
- Estado: corrección aplicada en código, MainScene y prueba Edit Mode. Ambos ensamblados compilan con Roslyn externo; Unity Test Runner y validación en la instancia abierta pendientes. La aceptación física sigue pendiente.
- Resolución: el validador acepta el modo `InputActionReference` y comprueba `UI Press` / `UI Press Value` y el mapa lateral correspondiente. El setup repara los rayos con esos mismos subassets persistentes si hiciera falta. MainScene asigna `Point`, `Click`, `Submit` y `Cancel` del mapa `XRI UI` al módulo y sustituye el `GraphicRaycaster` por `TrackedDeviceGraphicRaycaster`. No se exige binding XR en `XRUIInputModule.Click`: las pulsaciones XR llegan mediante `XRRayInteractor.uiPressInput`. Se conservan los `ReleaseThresholdButtonReader`, las manos y los prefabs oficiales.
- Aceptación: no marcar UI de controlador como funcional hasta que el click complete PointerClick/OnClick físicamente en Quest 2; conservar comprobación hands-only.

## K-011 — Safe Mode por variable `rays` fuera de alcance y aviso de Version Control

- Fecha: 2026-11-02
- Fase: M2 / recuperación de compilación del Editor
- Reproducción: abrir Unity 6.3 LTS; `QuestHandsSetup.cs(383,21)` informa `CS0103: The name 'rays' does not exist in the current context`. También puede aparecer `Unknown version control plugin: Unity Version Control`.
- Severidad: Bloqueante para salir de Safe Mode.
- Causa C#: al separar los rays en colecciones por rama (`leftControllerRays` y `rightControllerRays`), quedó una comprobación del manager referida al nombre local anterior `rays`, ya fuera de alcance.
- Causa Version Control: `ProjectSettings/VersionControlSettings.asset` volvió a tener `m_Mode: Unity Version Control`, aunque el modo esperado del proyecto Git es `Visible Meta Files`. `com.unity.collab-proxy` continúa instalado/resuelto; no se eliminó ni cambió.
- Estado: corregido en fuente/configuración y compilado con Roslyn de Unity fuera del Editor; salida de Safe Mode en la instancia abierta pendiente de confirmar.
- Resolución: la comprobación de manager usa `leftControllerRays.Concat(rightControllerRays)`. El ensamblado `Assembly-CSharp-Editor` y `VRPuzzleAcademy.EditorTests` compilaron desde sus response files de Unity a salidas temporales con exit code 0 y sin warnings. VersionControlSettings usa `Visible Meta Files`; no se modificó Git ni archivos `.meta`.
- Pendiente: comprobar Console en el Editor abierto y que Unity salga de Safe Mode. No se abrió otra instancia ni se tocaron locks.
# Diagnóstico previo: validador XR UI (2026-11-01; contraste actualizado en K-012)

La validación `VR Puzzle Academy > Hands > 3. Validate Quest 2 hand setup` daba un falso negativo en los rays de controlador. `MainScene.unity` instancia `Assets/Samples/XR Interaction Toolkit/3.3.2/Hands Interaction Demo/Prefabs/XR Origin Hands (XR Rig).prefab` (GUID `d6878e1999eb4b44a9f5a263af86c185`), que anida `Starter Assets/Prefabs/XR Origin (XR Rig).prefab` (GUID `f6336ac4ac8b4d34bc5072418cdc62a0`). Las rutas de controlador son `XR Origin Hands (XR Rig)/Camera Offset/Left Controller/Near-Far Interactor` y `XR Origin Hands (XR Rig)/Camera Offset/Right Controller/Near-Far Interactor`; ambos tienen `XRRayInteractor` con `m_EnableUIInteraction: 1`. El izquierdo usa `InputSourceMode.InputActionReference` (serializado como `2`) y subassets de `XRI Default Input Actions.inputactions` (GUID `c348712bda248c246b8c49b3db54643f`): performed fileID `-6395602842196007441`, value `71106601250685021`, mapa `XRI Left Interaction`. El derecho usa performed fileID `3279264004350380116`, value `-5908353012961274365`, mapa `XRI Right Interaction`. Las acciones de ambos son `UI Press` y `UI Press Value`.

Los `ReleaseThresholdButtonReader` adicionales de `Left Hand` y `Right Hand` son otra ruta de interacción del rig, con `ObjectReference`; no son los UI Press readers de los rays de controlador. El falso negativo provenía de exigir ese wrapper en los rayos de mando. Sus referencias directas serializadas sí existen en los prefabs XRI que instancian ambas ramas.

Hallazgos adicionales: el `XRUIInputModule` de `MainScene.unity`, componente fileID `590752966`, tenía las cuatro referencias Point/Click/Submit/Cancel a `fileID: 0`. La configuración previa usaba `InputActionReference.Create`, pero esas referencias temporales no quedaron serializadas. El preset oficial XRI 3.3.2 asigna subassets persistentes del asset XRI (GUID `c348712bda248c246b8c49b3db54643f`) para las acciones Point, Click, Submit y Cancel del mapa `XRI UI`; la pulsación de controladores llega por `XRRayInteractor.uiPressInput`. El Canvas `Welcome Panel` (fileID `364352920`) sí está en World Space y usa la cámara XR (fileID `875547359`), pero el componente fileID `364352923` era `UnityEngine.UI.GraphicRaycaster`, no el `TrackedDeviceGraphicRaycaster` de XRI. Esto bloquea raycasts XR y toque poke en ese Canvas. El diagnóstico serializado queda registrado antes de corregir el raycaster.
