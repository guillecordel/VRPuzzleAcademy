# Registro de cambios

## 2026-12-05 — M5.3 confort visual y proximidad de mesa

- El panel Quiz tiene pose independiente a 1,2 m, escala y tipografía mayores,
  respuestas más grandes y espaciadas. El Canvas de navegación M5.2 conserva
  su colocación.
- La mesa y sus partes se excluyen del sondeo de suelo del proveedor de
  gravedad XRI; `stepOffset` se reduce de 0,5 m a 0,02 m durante el puzzle y
  se restaura al salir. El borde de aviso de proximidad es visual, sin collider;
  no mueve la pose room scale. El collider de la mesa continúa para cubos.
- Unity 6000.3.27f2: 61/61 EditMode y 8/8 PlayMode. `aapt` verificó package,
  versión 0.5.3/código 11, SDK 32/34 y ARM64; `apksigner` verificó la firma v2.
  La prueba física Quest 2 sigue pendiente.

## 2026-12-04 — M5.2 asignaturas jerárquicas y menú frente al usuario

- Registrada la prueba física positiva de v0.5.1 para legibilidad, creación y
  persistencia, junto con los defectos de navegación y orientación observados.
- Añadido navegador de catálogo de solo lectura: asignaturas con publicados,
  selección explícita, exámenes filtrados por asignatura, borradores ocultos,
  vuelta a asignaturas y páginas de cuatro elementos.
- Añadida colocación única del Canvas tras confirmar tracking Head válido en
  dos frames, a 1,7 m en la dirección horizontal real y sin mover XR Origin.
- Añadidas regresiones de filtrado, selección exacta, catálogo inmutable,
  flujo Profesor/Alumno y cálculo geométrico del panel.
- Verificación final: 56/56 EditMode y 7/7 PlayMode. APK ARM64/IL2CPP
  `VRPuzzleAcademy-Quest2-v0.5.2-m5-navigation.apk`, versión 0.5.2/código 10,
  SHA-256 `42b77e47bc1438200fd3660ab7db2b24ea732d9e08a1838b551645da3d6f653f`.

## 2026-12-02 — M5.1 interfaz XR e importación explícita

- Separadas las pantallas de rol, paneles, selección, editor y Quiz; los paneles
  ocultos desactivan interacción y raycasts antes de destruirse.
- Añadido teclado World Space para editar todos los campos del profesor con el
  sistema XR UI existente, sin paquetes nuevos ni cambios en MainScene/rig.
- Ampliados tamaños, separación, contraste, estados de botón y navegación Volver.
- El botón de inicio conserva feedback y log, pero ya no escribe el mensaje
  `¡Interacción detectada!` en la experiencia normal.
- Corregida la falsa importación de catálogos sin exámenes nuevos y añadido
  `catalog-import.json` compatible con un examen publicado de accesibilidad.
- Verificación: 54/54 EditMode y 7/7 PlayMode. Build Android ARM64/IL2CPP
  `VRPuzzleAcademy-Quest2-v0.5.1-m5-ui-fix.apk`, versión 0.5.1/código 9,
  SHA-256 `4e3e5def71e34d768132f6af6b0a4174b600280d72496fbdbb4c01f8e7505c33`.

## 2026-12-01 — M5 editor, importadores y APK 0.5.0

- Añadido editor VR de preguntas para Profesor con cuatro opciones, respuesta
  correcta, explicación, reordenación, borrado confirmado y borradores.
- Separada la validación estructural de borrador de la validación estricta de
  publicación; solo se publican exámenes completos de 6 a 12 preguntas.
- Añadida autoría Editor-only para JSON, DOCX y PDF textual, vista previa
  editable, errores claros, detección de PDF sin texto y rechazo de DOC antiguo.
- Añadida transferencia offline mediante catálogo exportado y bandeja de
  importación en `persistentDataPath`, sin reemplazar IDs existentes.
- Verificación final: 52/52 EditMode y 7/7 PlayMode. Build Android ARM64/IL2CPP
  terminado con `Result: Success`: `VRPuzzleAcademy-Quest2-v0.5.0-m5.apk`,
  SHA-256 `543594afaee7fb01ddc7052dbb953511de8405c4fe701c35896d566c1be2c45f`.

## 2026-11-30 — M5 catálogo persistente y portal de roles

- Añadido catálogo schema v1, autorización extensible, CRUD básico de profesor,
  filtrado de publicados para alumno, backup/exportación y semillas M3.
- Añadido portal VR Profesor/Alumno sin duplicar Canvas, EventSystem o rig XR.
- La integración selecciona un examen del catálogo y lo entrega al motor M3/M4
  existente. Importadores y edición detallada permanecen pendientes.
- Unity ejecutó 44/44 EditMode y 7/7 PlayMode; la navegación por roles y las
  regresiones M3/M4 pasaron sin fallos ni omisiones.

## 2026-11-30 — M4.5 SafetyFloor

- Añadido suelo invisible con collider continuo bajo la zona de juego y
  recuperación configurable de piezas perdidas a la base azul.
- La recuperación elimina ocupaciones de slot, conserva el bloqueo de agarre
  durante QUIZ y no crea piezas ni recompensas.
- Verificación Unity: 38/38 EditMode y 6/6 PlayMode, sin fallos ni omisiones.
- APK independiente v0.4.4/código 7 generado y firmado correctamente, sin
  sobrescribir v0.4.3. SHA-256:
  `0f43102063c43d172514e3b1412d742225200e7fa060eec769c75e24a8ddb65e`.

## 2026-11-30 — Checkpoint físico M4 v0.4.3

- Registrada la aceptación física del cuestionario y puzzle M4 en Meta Quest 2:
  recompensas progresivas, Limón/Perro, agarre y montaje funcionan según la
  prueba del usuario.
- Conservado el APK v0.4.3 como referencia, con SHA-256 documentado. Su
  manifiesto aún declara 0.4.2/código 6; el siguiente build usará un código
  superior sin reemplazarlo.

## 2026-11-26 — Simulación de escritorio M4

- Menú Editor para importar y ejecutar temporalmente el sample oficial XR
  Interaction Simulator de XRI 3.3.2, sin alterar MainScene ni XR Origin.
- Panel de diagnóstico de fase, pregunta, recompensas, piezas, imagen y slots;
  controles de respuestas y snap conectados a la lógica pública real.
- Nueva prueba PlayMode del flujo Comenzar, respuesta errónea, seis aciertos
  progresivos, bloqueo del agarre en QUIZ, montaje y reinicio.
- Unity 6000.3.27f2 compiló y ejecutó 38/38 EditMode y 4/4 PlayMode en una
  copia aislada; la observación gráfica del simulador queda para el Editor.

## 2026-11-26 — M4.2: recuperación de flujo y material tras prueba física

- Registrada regresión observada por el usuario en Quest 2 con v0.4.1; M4
  continúa sin aceptación física. El APK M3 v0.3 permanece como referencia.
- Los seis marcadores cúbicos del tablero permanecen ocultos hasta montaje;
  Comenzar abre QUIZ con cero piezas. Cada acierto único mantiene un único
  spawn; una respuesta incorrecta no emite recompensa.
- `XRGrabInteractable` sigue deshabilitado al aterrizar en la base azul y se
  habilita para las N piezas al entrar en PUZZLE_ASSEMBLY.
- Material URP Unlit referenciado como recurso persistente para evitar la
  búsqueda dinámica de un shader eliminado del build. Limón y Perro siguen
  siendo las únicas fuentes de imagen.
- En copia aislada, Unity compiló y ejecutó la pasada final **37/37 EditMode**
  y **3/3 PlayMode**. PlayMode cubre el clic persistente Runtime Only de Start.
- Build Android v0.4.2: `Build Finished, Result: Success`;
  `Builds/Android/VRPuzzleAcademy-Quest2-v0.4.2-m4-recovery.apk`.
  Package `com.vrpuzzleacademy.game`, versión 0.4.2/código 6, ARM64/IL2CPP,
  OpenXR/Hand Tracking. SHA-256:
  `5507a7791fa54478995eee5ddfd2a3cdf48b5d389b1471c1f46fb6784cca3574`.
  La firma coincide con v0.4.1; aceptación Quest 2 pendiente.

## 2026-11-26 — M4.1: aparición progresiva, almacén e imágenes de usuario

- La causa del fallo físico del APK v0.4 era la creación de las seis piezas al
  entrar a la fase de puzzle. Ahora el tablero y los slots nacen vacíos; cada
  recompensa crea solo una pieza sobre la base azul y esta queda agarrable
  cuando aterriza.
- Se incorporó la catalogación aleatoria uniforme por partida de Limón y Perro.
  Las imágenes originales del usuario se conservan sin modificar; en Unity se
  importaron texturas legibles en PNG para mantener el formato de imagen real.
  La división en N celdas conserva la proporción, y N=6 genera 3×2.
- Se corrigió el soporte dinámico de layouts y estado para 4, 5, 6 u 8 piezas,
  y el acceso repetido a montaje no vuelve a abrirlo ni duplica recompensas.
- Unity 6000.3.27f2: EditMode **34/34** y PlayMode **2/2** en copia aislada.
- Build Android final: `Builds/Android/VRPuzzleAcademy-Quest2-v0.4.1-m4-fix.apk`,
  package `com.vrpuzzleacademy.game`, versionName 0.4.1/code 5, Android
  ARM64/IL2CPP, min SDK 32/target 34, permiso de hand tracking/OpenXR.
  `aapt` inspeccionó el manifiesto y bibliotecas; `apksigner` verificó v2 y
  confirmó la misma clave de firma que el APK v0.4. SHA-256:
  `571ce76b3580f15e13af4a00da5cc8e862556f753c6cb9012a919822d80984bc`.
- La Quest 2 está autorizada en ADB, pero el APK no se instaló ni se inició.
  La prueba física y la aceptación de M4 siguen pendientes.

## 2026-11-25 — M4.6: verificación final y APK de prueba

- Unity 6000.3.27f2 ejecutó la suite EditMode final: 23 Passed, 0 Failed,
  0 Inconclusive y 0 Skipped. Incluye 11 pruebas Puzzle M4, cinco XR y siete
  pruebas M3. La regresión comprueba que soltar sobre una casilla ocupada no
  redirige la pieza a una vecina.
- PlayMode: 1 Passed, 0 Failed, 0 Inconclusive, 0 Skipped. Un
  `XRDirectInteractor` agarra la pieza, la suelta para hacer snap, la vuelve a
  agarrar y la libera lejos del tablero.
- Build Android IL2CPP completado desde `Builds/M4VerificationProject` para
  evitar agotar el tmpfs de `/tmp`. APK en
  `Builds/Android/VRPuzzleAcademy-Quest2-v0.4-m4.apk`; `aapt` confirma paquete
  `com.vrpuzzleacademy.game`, versión 0.4.0/código 4 y target 34. Contiene
  `lib/arm64-v8a/libil2cpp.so`, `libunity.so`, `libopenxr_loader.so` y el
  permiso `com.oculus.permission.HAND_TRACKING`.
- SHA-256 del APK: `979b85ea86726fa54925eb1c57cfe9d6538b27ba6e6a3f6025582be593053e35`.
- El APK aún requiere prueba física en Quest 2; M4 no se declara aceptado.

## 2026-11-25 — M4.5: transición del cuestionario al puzzle

- El estado 6/6 ofrece Entrar al puzzle; el acceso exige seis recompensas y
  crea una sola etapa con mesa, seis cubos y panel de Comprobar/Reiniciar.
- La UI usa el Canvas XR existente y conserva la cámara, EventSystem y rig.
  Comprobar no consume vidas; una solución correcta marca Victory provisional.
- Añadida prueba de integración M3→M4 y de eventos UI. Unity 6.3 compiló y
  ejecutó 21/21 pruebas EditMode en copia aislada.

## 2026-11-25 — M4.3/M4.4: tablero y validación

- Añadido tablero horizontal 3×2 con mesa, seis casillas, colores de estado,
  rechazo de ocupación doble, retirada y snap tras soltar.
- Cuantización de 24 orientaciones de cubo; el snap conserva la cara elegida.
  El validador distingue puzzle incompleto, posición, cara, giro y solución.
- Unity 6000.3.27f2 ejecutó 18/18 y 19/19 pruebas EditMode por etapa.

## 2026-11-25 — M4.2: seis caras y arte provisional

- Añadida definición JSON del león con seis IDs, posiciones y caras únicas;
  cada cubo tiene malla 3D de seis caras y fragmento UV reproducible.
- Ilustración original provisional del león en SVG, rasterizada a PNG para
  Unity; el importador conserva 768×512 sin escalado NPOT.
- Unity 6000.3.27f2 compiló y ejecutó 15/15 EditMode en copia aislada.

## 2026-11-25 — M4.1: pieza 3D agarrable

- Añadida pieza física con identificador, collider, Rigidbody y
  XRGrabInteractable compatible con la capa 0 del rig XRI existente.
- Añadida prueba EditMode; Unity 6000.3.27f2 compiló el código y ejecutó
  13/13 pruebas en una copia aislada. El agarre con manos requiere Quest 2.

## 2026-11-25 — Aceptación física de M3

- El usuario confirmó 10/10 criterios en Quest 2 con el APK v0.3: ambas manos,
  selector de asignatura, seis preguntas, reintentos, 6/6 recompensas,
  finalización, reinicio y mandos. M3 queda aceptado.
- La batería EditMode M3 terminó con 12 Passed / 0 Failed.

## 2026-11-25 — M3: cuestionario JSON y UI XR

- Añadido banco local de Interfaces de Usuario con seis preguntas y validación
  de asignatura, IDs, enunciados, cuatro respuestas e índice correcto.
- Añadidas sesión de seis preguntas y recompensas por ID, con reintentos sin
  penalización, avance solo tras acierto, prevención de duplicados y reinicio.
- El botón Comenzar abre un panel de cuestionario dentro del Canvas XR actual;
  se conservan EventSystem, XROrigin y raycaster. Los botones muestran hover,
  pulsación y feedback de acierto/error.
- La pantalla de bienvenida permite elegir entre bancos JSON válidos mediante
  botones de asignatura; la ruta serializada define la selección inicial.
- El sexto acierto muestra `¡Has conseguido todas las piezas!` y prepara el
  estado Puzzle. La interacción física de cubos queda para M4.
- Añadidas pruebas EditMode de JSON, flujo, recompensas, reinicio, eventos UI,
  selector de asignatura y estructura XR. Roslyn compiló los cuatro ensamblados
  afectados (exit code 0). Unity 6000.3.27f2 ejecutó 12/12 pruebas con éxito
  en una copia aislada; una primera ejecución detectó y permitió corregir la
  condición de finalización tras el sexto acierto.
- Añadido comando de build Android ARM64/IL2CPP para el APK de prueba M3.
- Versión Android M3 fijada en `0.3.0` (código 3), conservando el package name
  `com.vrpuzzleacademy.game`.
- Build Android ejecutado con éxito en copia aislada. APK M3 de 46 MB copiado
  a `Builds/Android/VRPuzzleAcademy-Quest2-v0.3-m3.apk`; `aapt` confirma
  paquete/versión y el archivo contiene bibliotecas ARM64 de IL2CPP, OpenXR y
  OpenXR Hands. SHA-256: `5da05324b8a170b6a0457e9c61aa417f6c666f6f67bfad331b884f926c24b9a6`.
- ADB detecta Quest 2 como `unauthorized`; instalación y prueba física pendientes.
- Repetidas las 12 pruebas EditMode sobre la copia de build final: 12 Passed,
  0 Failed (`/tmp/vrpa-m3-final-apk-tests.xml`).
- La prueba física en Quest 2 sigue pendiente; M3 no se considera completado.

## 2026-11-25 — Aceptación física de M2

- APK v0.2 probado por el usuario en Meta Quest 2: arranque, MainScene,
  seguimiento de ambas manos y pulsación de Comenzar con mandos e índice.
- Validación XR y pruebas EditMode previas superadas según el resultado comunicado.
- M2 queda aceptado; APK v0.2 se conserva como referencia funcional.

## 2026-11-01 — Corrección de la aserción de prefab anidado en EditMode

- La prueba fallida comprobó que `GetCorrespondingObjectFromSource` devolvía el prefab exterior `XR Origin Hands (XR Rig)` en lugar de los prefabs anidados de cada NearFarInteractor.
- Sustituida la consulta por `PrefabUtility.GetCorrespondingObjectFromSourceAtPath` indicando el path esperado de `Left_NearFarInteractor.prefab` o `Right_NearFarInteractor.prefab`; la aserción continúa exigiendo coincidencia estricta del asset para ambos lados.
- Se mantienen las comprobaciones reales de tipo, UI Interaction, UI Press/UI Press Value, manager, Canvas y callback Start. Sin cambios en escena ni prefabs oficiales.
- `Assembly-CSharp-Editor` y `VRPuzzleAcademy.EditorTests` compilaron con Roslyn/response files Unity (exit code 0). Repetir EditMode en Unity sigue pendiente; APK v0.2 no generado.

## 2026-11-01 — Diagnóstico del componente real de UI en controladores

- Comparación con el código del paquete instalado XRI 3.3.2: `NearFarInteractor` es un tipo independiente de `XRRayInteractor`, con `enableUIInteraction`, `uiPressInput` y `uiScrollInput` propios. Los Near-Far Interactors de ambas ramas usan ese tipo.
- La selección de controlador del validador buscaba `XRRayInteractor`, por eso evaluaba el tipo equivocado. Se cambió únicamente la validación para buscar `NearFarInteractor`, seguir su UI Press ObjectReference hasta `ReleaseThresholdButtonReader.valueInput`, y validar las acciones laterales persistentes.
- Añadido log temporal `[QuestHandsSetup][UI-DIAG]` con ruta completa, tipo, estado UI, lectores Press/Scroll, mapas/asset, resultado de cada condición y estado de Interaction Manager.
- Interaction Manager en `None` se acepta si hay exactamente uno en la escena: `XRBaseInteractor` de XRI descubre uno existente durante Awake/OnEnable. Una referencia explícita a un manager distinto sigue reportándose.
- Prueba de regresión fortalecida para exigir que MainScene contenga un NearFarInteractor de cada prefab oficial Left/Right y que sus lectores UI resuelvan las referencias esperadas. Sin cambios a MainScene, prefabs, Input Actions ni versiones.
- Roslyn compiló `Assembly-CSharp-Editor` y `VRPuzzleAcademy.EditorTests` con response files del proyecto (exit code 0). Test Runner y Validate en el Editor siguen pendientes; no se generó APK v0.2.

## 2026-11-01 — MainScene XR UI: diagnóstico previo, superado por el tipo NearFarInteractor

- Diagnóstico serializado previo: se había identificado correctamente el `ObjectReference` de `ReleaseThresholdButtonReader`, pero se llamó erróneamente XRRayInteractor al componente de los controladores. La inspección posterior del código y prefab confirma que el tipo real es NearFarInteractor.
- MainScene no contenía manager (los prefabs oficiales dejan `m_InteractionManager` nulo y esperan un manager de escena). En la iteración anterior se añadió exactamente un manager; el cambio actual acepta el autodescubrimiento que XRI documenta cuando el campo está None.
- No se modificaron prefabs oficiales, Input Actions, versiones XR, manos, Canvas, EventSystem ni callback persistente de Start.
- Sin cambios a MainScene ni prefabs en la iteración actual. Roslyn compila los ensamblados; Test Runner/Validate en la instancia Unity abierta y la prueba física Quest 2 siguen pendientes. No se generó APK.

## 2026-11-02 — Corrección de CS0103 en validador XR

- Sustituida la referencia fuera de alcance `rays` por la colección de controladores formada por `leftControllerRays.Concat(rightControllerRays)` para validar el `XRInteractionManager`.
- Compilados `Assembly-CSharp-Editor` y `VRPuzzleAcademy.EditorTests` con Roslyn de Unity 6000.3.27f2 y sus response files; ambos terminaron con exit code 0, sin errores ni warnings. La ejecución de NUnit/Editor y salida de Safe Mode no se simularon.
- Confirmado que el aviso de plugin desconocido reaparecía porque `VersionControlSettings.asset` se había vuelto a serializar con `m_Mode: Unity Version Control`; se restableció `Visible Meta Files`. Git, `.meta` y el paquete `com.unity.collab-proxy` permanecen intactos.
- No se abrió otra instancia, no se borraron locks y no se generó APK. El Editor abierto debe confirmar compilación y salida de Safe Mode.

## 2026-11-01 — Diagnóstico XR UI previo (superado por el hallazgo en prefab Hands Demo)

- Diagnóstico de los rays reales bajo `Camera Offset/Left Controller/Near-Far Interactor` y `Right Controller/Near-Far Interactor`: ambos usan `InputActionReference` con `UI Press` y `UI Press Value` en el mapa lateral correcto. El validador exigía `ObjectReference` y confundía dichos rays con los `ReleaseThresholdButtonReader` de ramas de manos.
- El Canvas de MainScene era World Space y tenía cámara XR, pero usaba el `GraphicRaycaster` estándar; se sustituyó por `TrackedDeviceGraphicRaycaster`.
- Las acciones Point/Click/Submit/Cancel de XRUIInputModule estaban nulas; MainScene ahora referencia subassets persistentes iguales al preset XRI 3.3.2.
- Validador y setup ahora preservan/configuran las InputActionReferences correctas y comprueban modo, lado y acción. Tests Edit Mode ampliados para Canvas, módulo, rays y callback Start.
- Compilación Roslyn de Assembly-CSharp-Editor y VRPuzzleAcademy.EditorTests: exit code 0. Unity Test Runner batch bloqueado porque ya existe otra instancia con el proyecto; no se tocaron locks. Validación Editor y prueba física Quest 2 pendientes. No se declara resuelto ni se genera APK.

## 2026-11-01 — Recuperación de compilación Safe Mode

- Corregido el modo del persistent `Button.onClick`: `m_Mode` usa `PersistentListenerMode.Void` (listener sin parámetros), y `m_CallState` mantiene `UnityEventCallState.RuntimeOnly` (se invoca en ejecución).
- Cambiado `ProjectSettings/VersionControlSettings.asset` de `Unity Version Control` a `Visible Meta Files`. Conserva los `.meta` y no altera Git ni la configuración XR.
- No se abrió otra instancia Unity ni se generó APK. La compilación dentro del Editor queda pendiente de que el usuario confirme que Unity sale de Safe Mode.

## 2026-11-01 — Diagnóstico y corrección de Start UI XR

- Registrado resultado del primer APK en Meta Quest 2: arranque, MainScene, seguimiento de ambas manos y rayos de mando confirmados; Start no responde ni por poke ni por rayo.
- Primera inspección de MainScene de aquella iteración: Canvas World Space, EventSystem UI incompatible y OnClick todavía sin persistir. La inspección posterior identificó además que el raycaster serializado aún era el estándar y que las referencias del XRUIInputModule seguían vacías.
- Preparada migración automatizada del único EventSystem a XRUIInputModule con acciones Input System; configuración de UI Press en XRRayInteractor y UI interaction en ray/poke sin cambiar el prefab oficial de manos.
- WelcomeButton añade logs `[UI-DIAG]` de hover, down, up, click y callback, color de hover/pressed/success y texto `¡Interacción detectada!`.
- Añadidas pruebas Edit Mode para callback/feedback y estructura XR de MainScene. Validación, compilación y aceptación física pendientes; no se declara resuelto.
- Ejecutado `QuestHandsSetup.Configure` en Unity 6000.3.27f2 batch; el log confirma validación de Editor pasada y el módulo XR UI quedó serializado.
- No se completó la última persistencia del OnClick/estado: batch detectó un error de compilación de namespace, ya corregido en fuente, pero no se volvió a abrir Unity por locks residuales. Test Runner abortado por el mismo lock; no se borraron locks/cachés. APK nuevo no generado y aceptación física pendiente.

## 2026-10-31 — Corrección del conteo de poke interactors

- Inspección del XR Origin Hands de XRI 3.3.2: dos `XRPokeInteractor` pertenecen a las ramas `Left Hand`/`Right Hand`; otros dos provienen de prefabs de interacción anidados bajo `Left Controller`/`Right Controller` del rig base.
- El validador identifica por jerarquía y tipo los interactores de cada mano por separado, sin retirar interactores oficiales de controladores.
- Añadida prueba Edit Mode que construye las cuatro ramas y verifica que el filtrado devuelve uno por mano y excluye ambos controladores.
- Reforzada validación del único XROrigin, cámara activa, único manager y componentes EventSystem/Canvas para UI XR.
- Pendiente ejecutar el Test Runner/menú del Editor y validar interacción física en Quest 2.

## 2026-10-31 — M2: reparación de dependencias de rig de manos

- Confirmado que los cuatro visual prefabs y `.meta` de XRI 3.3.2 importados coinciden byte a byte con los oficiales del PackageCache; GUIDs serializados corresponden a esos `.meta`.
- Identificado que el rig referencia el script `HandVisualizer` del sample independiente XR Hands 1.6.3, que estaba disponible en PackageCache pero no importado en `Assets/Samples`.
- Actualizado el menú de importación para incluir XR Hands `HandVisualizer` y comprobar su GUID antes de cambiar escena/configuración.
- Actualizado el generador para exigir e instanciar el prefab oficial `XR Origin Hands (XR Rig)` en vez de crear un XR Origin/cámara sin seguimiento.
- Unity Editor log confirma errores de importación de los visuales y el script missing previos; hace falta importar/refrescar desde Unity y comprobar Console. No se guardaron ni modificaron prefabs oficiales. Seguimiento físico Quest 2 pendiente.
- Compilado `Assembly-CSharp-Editor` con Roslyn incluido en Unity y response files actuales: exit code 0, sin errores/warnings. Auditoría estática confirmó hashes/metas/GUIDs de los cuatro visuales y referencia HandVisualizer/asmdef. Unity Editor no estaba activo, así que importación en Editor y Console quedan pendientes.

## 2026-10-30 — Corrección de compilación M2

- Añadido el namespace `UnityEngine.XR.OpenXR.Features` que declara `OpenXRFeature`, usado por el helper de configuración.
- Confirmado que OpenXR 1.15.1 está resuelto y que el script pertenece a `Assembly-CSharp-Editor` (no hay asmdef de proyecto que necesite referencias adicionales).
- La compilación con response files del Editor reveló que `Sample.FindByPackage` devuelve `IEnumerable<Sample>` y `Sample` es un struct; corregidos ambos tipos.
- Migradas APIs obsoletas de backend Android a `NamedBuildTarget.Android` y de TMP a `textWrappingMode`.
- Compilación directa con el Roslyn incluido en Unity y response files/referencias del proyecto: exit code 0, sin errores ni warnings. No se abrió Unity ni se observó la Console; esa comprobación sigue pendiente.

## 2026-10-30 — M2: preparación de Quest hand tracking

- Confirmado por inspección que el objeto anterior llamado XR Origin era solo placeholder; cámara sin `TrackedPoseDriver` y sin manos/interactores.
- Confirmados Unity XR Management 4.5.4, OpenXR 1.15.1, XRI 3.3.2 y XR Hands 1.6.3 en `Library/PackageCache`.
- Añadido menú idempotente para importar samples XRI, asignar loader/OpenXR Android, instanciar rig solo si falta, configurar raycaster de UI y validar recuentos/Build Profiles.
- Preparados valores de Player Settings Android ARM64/IL2CPP, API mínima 32, target 34, Vulkan y fallback OpenGLES3.
- Documentada aceptación física pendiente y revisión de artefactos sin alterar el sistema anfitrión.
- Confirmado en código de XR Hands 1.6.3 que, con Meta Quest Support y Hand Tracking habilitados, el build hook incorpora `com.oculus.permission.HAND_TRACKING` y la feature opcional `oculus.software.handtracking`.
- Ejecutado `adb devices -l` fuera del sandbox: no hay dispositivos conectados en este momento.
- No se declara funcional el seguimiento: menú aún no ejecutado, sin APK y sin prueba Quest 2.

## 2026-10-30 — M1: escena base y dependencias

- Localizado proyecto URP Unity `6000.3.27f2` y confirmado toolchain Android presente.
- Unity XR packages resueltos y MainScene generada por el usuario desde el menú de Editor.
- El usuario confirmó Console con cero errores y cero warnings tras generar escena.
- ADB/USB no accesibles desde el sandbox actual.

## 2026-10-30 — M0

- Inspeccionado CachyOS x86_64, almacenamiento, Java, GPUs y herramientas Unity/Android.
- Documentados estado inicial, setup del host, pila técnica e incidencias.
- No se instalaron paquetes ni modificaron controladores/configuración del sistema.
- Compilación estática de `QuestHandsSetup.cs` y `QuestHandsSetupTests.cs` con Roslyn de Unity `6000.3.27f2` y referencias actuales: exit code 0; la ejecución NUnit requiere Test Runner en Unity y no se ha simulado.

## 2026-11-01 — Corrección del setup y validador XR UI

- Diagnóstico serializado registrado antes de cambiar el código: los rays de mando usan referencias directas `InputActionReference` con acciones del mapa izquierdo/derecho. El validador los rechazaba al exigir el wrapper `ReleaseThresholdButtonReader`, que solo pertenece a rays de interacción bajo las manos.
- El setup y el validador ahora conservan/exigen `InputActionReference` y verifican `UI Press` / `UI Press Value` desde el mapa lateral correcto de XRI 3.3.2.
- MainScene asigna los subassets persistentes `Point`, `Click`, `Submit` y `Cancel` del mapa `XRI UI` de `XRI Default Input Actions`, siguiendo el preset oficial XRI. El método Configure vuelve a enlazar esos mismos subassets. La pulsación XR permanece en `XRRayInteractor.uiPressInput`; no se fuerza un binding de trigger sobre el Click del módulo.
- El `Welcome Panel` tenía un `GraphicRaycaster` estándar que no procesa rayos/poke XR; se sustituyó por `TrackedDeviceGraphicRaycaster` en MainScene y se añadió la comprobación correspondiente al validador.
- Se amplió el test Edit Mode para comprobar referencias de XRUIInputModule, raycaster y cámara del Canvas, referencias y enable UI de los dos controller rays, y el callback único `WelcomeButton.Activate()` en Runtime Only.
- Sin cambios de paquetes, prefabs oficiales, jerarquía del rig ni seguimiento de manos. Assembly-CSharp-Editor y VRPuzzleAcademy.EditorTests compilaron con Roslyn y response files del proyecto (exit code 0, salidas en `/tmp`; se omitieron los analyzer/source generator flags por incompatibilidad del launcher local). El Test Runner batch fue bloqueado por el guard de una instancia Unity ya abierta; validación en Editor y aceptación física Quest 2 siguen pendientes.
