# Plan de pruebas M4 — Rompecabezas 3D

## M4.5 — SafetyFloor

- Geometría: collider invisible 3,0 × 0,08 × 2,5 m; cara superior a 0,04 m
  sobre el origen XR. Recuperación automática por debajo de `y=-0,60 m`.
- Automatizado: **38/38 EditMode** (`/tmp/vrpa-m45-editmode.xml`) y **6/6
  PlayMode** (`/tmp/vrpa-m45-playmode-final.xml`). Sin fallos ni omisiones.
- En Desktop Simulation, completar el quiz, entrar al montaje y dejar caer una
  pieza fuera de mesa. Debe descansar en el suelo invisible y seguir agarrable.
  Para probar recuperación, bajar la pieza por debajo de −0,60 m: debe volver a
  caer sobre su lugar en la base azul sin ocupar slot ni alterar el contador.
- Repetir en Quest 2 con mano y mando. Confirmar que el suelo no tapa la base,
  tablero o UI y que durante QUIZ ninguna pieza recuperada es agarrable.
- APK: `VRPuzzleAcademy/Builds/Android/VRPuzzleAcademy-Quest2-v0.4.4-m45-safety-floor.apk`.
  Instalar con `adb install -r` tras confirmar `adb devices -l`; el código de
  versión 7 permite actualizar v0.4.3 sin borrar sus APK de referencia.

## Resultado físico de referencia v0.4.3

El usuario confirmó en Meta Quest 2 el funcionamiento del cuestionario,
recompensas, caída de piezas, imágenes Limón/Perro, manipulación y montaje con
`VRPuzzleAcademy-Quest2-v0.4.3-m4-test.apk`. M4 queda validado como referencia.
Los cambios posteriores, empezando por SafetyFloor, requieren su propia prueba
de regresión y no alteran esta aceptación histórica.

## Prueba de escritorio en Unity 6.3 LTS

1. Abrir `MainScene`. Activar `VR Puzzle Academy > Testing > Desktop Simulation`.
   La primera activación importa el sample oficial `XR Interaction Simulator`
   de XRI 3.3.2; esperar a que Unity termine la importación. El mismo menú
   desactiva el modo. No se añaden objetos a MainScene guardada.
2. Pulsar Play. Usar el ratón en Game View para el Canvas XR. El sample ofrece
   dispositivos XR simulados para mover manos/mandos con su panel de controles.
   Si el clic de Game View no llega al botón, usar la ventana
   `M4 Desktop Simulation` abierta por el menú anterior. Sus botones invocan
   el OnClick y la ruta de respuesta reales.
3. En la ventana, elegir asignatura con `Asignatura siguiente`, pulsar
   `Comenzar (OnClick real)` y verificar `Quiz`, pregunta `1/6`, aciertos `0`,
   piezas `0` y slots vacíos. `Simular incorrecta` no debe generar pieza.
4. Pulsar `Simular correcta` una vez. Verificar una pieza nueva que cae a la
   base azul; `Piezas agarrables` debe seguir en cero. Esperar a la siguiente
   pregunta y repetir hasta seis. Imagen seleccionada constante y slots vacíos.
5. Pulsar `Entrar al montaje`: seis piezas agarrables, slots vacíos. Usar el
   sample para coger/girar/soltar o los campos `Pieza`, `Slot`, `Cara`, `Giro`
   y `Colocar pieza (snap real)` para probar el tablero sin hardware. Pulsar
   `Comprobar solución` con tablero incompleto y después correcto/incorrecto.
6. Pulsar `Reiniciar a WELCOME`: cero piezas de la partida y estado inicial.
   Desactivar Desktop Simulation cuando no se use. La herramienta Editor no
   sustituye la prueba física de Quest 2 ni necesita un APK nuevo.

Verificación automatizada en copia aislada Unity 6000.3.27f2:
**38/38 EditMode** (`/tmp/vrpa-desktop-final-editmode.xml`) y **4/4 PlayMode**
(`/tmp/vrpa-desktop-playmode.xml`), sin fallos ni omisiones. La ejecución
gráfica del sample y los controles de ratón siguen pendientes de observación
manual dentro del Editor; la prueba física Quest 2 continúa pendiente.

## Recuperación v0.4.2 tras fallo físico de v0.4.1

El usuario confirmó en Quest 2 que v0.4.1 no iniciaba correctamente el quiz,
mostraba seis objetos magenta al comenzar y no hacía observable una pieza por
acierto. Esta versión no valida M4.

- Automatizado en copia aislada Unity 6000.3.27f2: **37/37 EditMode**
  (`/tmp/vrpa-m4-recovery-final-editmode.xml`) y **3/3 PlayMode**
  (`/tmp/vrpa-m4-recovery-playmode.xml`). La prueba PlayMode pulsa el listener
  persistente de Start, verifica QUIZ y cero objetos PuzzlePiece. Otra deja
  caer una pieza y verifica que sigue sin agarre durante QUIZ.
- Confirmar en Quest 2: WELCOME sin piezas; Comenzar muestra primera pregunta
  de la asignatura elegida; fallo no genera pieza; primer y segundo acierto
  generan una y dos piezas separadas; ambas caen sobre base azul y no pueden
  agarrarse durante el quiz; tras N aciertos, Entrar al puzzle habilita agarre
  individual y presenta slots vacíos.
- Confirmar visualmente el material: base azul, caras con fragmentos reales
  de Limón o Perro, ninguna superficie magenta; cambiar de partida para ver
  ambas imágenes posibles y constatar que cada partida conserva su elección.
- Confirmar snap manual correcto, giro recuperable, solución incompleta o
  incorrecta y resuelta; reinicio vuelve a WELCOME sin cubos anteriores.
- **Resultado físico de v0.4.2: pendiente.** La compilación o PlayMode no
  validan el renderizado real del visor ni el gesto de pinza.
- APK de prueba: `VRPuzzleAcademy/Builds/Android/VRPuzzleAcademy-Quest2-v0.4.2-m4-recovery.apk`.
  Instalar con `adb install -r VRPuzzleAcademy/Builds/Android/VRPuzzleAcademy-Quest2-v0.4.2-m4-recovery.apk`
  después de comprobar `adb devices -l` y autorizar USB en Quest 2.

## Histórico M4.1 — APK v0.4.1 rechazado en Quest 2 (2026-11-26)

La prueba de v0.4 encontró que las seis piezas aparecían agrupadas y el tablero
parecía montado. En la corrección, la mesa y sus slots se crean vacíos al
comenzar el quiz; cada acierto desbloquea y deja caer una sola pieza desde
0,42 m sobre su ubicación separada de almacenamiento azul. `XRGrabInteractable`
se habilita al aterrizar en la plataforma. Los slots finales solo cambian al
colocar manualmente y aceptar la pieza en su slot correcto.

- EditMode Unity 6000.3.27f2: **34 Passed / 0 Failed / 0 Inconclusive / 0
  Skipped**. Informe: `/tmp/vrpa-m4-images-final-editmode.xml`.
- PlayMode: **2 Passed / 0 Failed / 0 Inconclusive / 0 Skipped**. Informe:
  `/tmp/vrpa-m4-images-final-playmode.xml`. Verifica XRDirectInteractor, caída sobre
  plataforma, estabilización y habilitación de agarre tras aterrizar.
- Las pruebas cubren imágenes Limón/Perro, elección uniforme con secuencia
  reproducible, proporciones, layouts y conteo 4/5/6/8, tablero vacío, spawn
  una vez por recompensa, sin auto-snap, slots ocupados y puzzle incompleto.
- Resultado físico de la corrección: **pendiente**. No aceptar M4 todavía.
- APK: `VRPuzzleAcademy/Builds/Android/VRPuzzleAcademy-Quest2-v0.4.1-m4-fix.apk`,
  SHA-256 `571ce76b3580f15e13af4a00da5cc8e862556f753c6cb9012a919822d80984bc`.
  Unity informó `Build Finished, Result: Success`; `aapt` confirma package,
  versionCode 5, versionName 0.4.1, ARM64, min SDK 32, target SDK 34 y permiso
  `com.oculus.permission.HAND_TRACKING`. `apksigner` valida firma v2 y su
  certificado coincide con el de v0.4 para permitir actualización en sitio.

### Pasos actualizados para Quest 2

1. Habilitar Developer Mode, conectar Quest por USB y aceptar el diálogo de
   depuración; comprobar `adb devices -l` hasta que muestre `device`.
2. Desde la raíz del repositorio ejecutar
   `adb install -r VRPuzzleAcademy/Builds/Android/VRPuzzleAcademy-Quest2-v0.4.1-m4-fix.apk`.
3. Iniciar VR Puzzle Academy. Antes de responder, confirmar que hay una mesa,
   plataforma azul y slots vacíos, sin piezas sobre el tablero.
4. Responder incorrectamente: no aparece pieza nueva. Responder correctamente:
   aparece exactamente una pieza sobre la base azul, cae sin solaparse y no
   llena ningún slot. Esperar a que aterrice y agarrarla con pinza; repetir con
   el mando para confirmar el fallback.
5. Completar seis aciertos y entrar al puzzle. Confirmar que siguen siendo las
   mismas seis piezas/imágenes, que el tablero empezó vacío y que cada pieza
   se puede levantar individualmente, mover, girar, soltar en la base y volver
   a agarrar.
6. Probar una pieza en slot equivocado y un slot ya ocupado: la pieza debe
   permanecer recuperable y no desplazar a otra. Colocar piezas correctas y
   confirmar que Puzzle Resuelto solo aparece con todas las piezas en IDs,
   posiciones y orientaciones válidas.
7. Reiniciar una partida; verificar 0/N y que Limón o Perro se conserva durante
   cada partida. Jugar partidas nuevas hasta observar ambos recursos (el sorteo
   tiene probabilidad 1/2, no garantiza alternancia en dos intentos).
8. Capturar los resultados y anotar modelo de interacción (mano/mando),
   legibilidad y estabilidad física. Solo entonces cerrar K-018/K-020.

## M4.1 — Pieza aislada

- La factoría crea un cubo 3D de 16 cm, con MeshFilter/MeshRenderer,
  BoxCollider, Rigidbody y XRGrabInteractable en Interaction Layer 0.
- Unity 6000.3.27f2 ejecutó en una copia aislada 13 pruebas EditMode:
  13 Passed, 0 Failed (`/tmp/vrpa-m4-stage1-tests.xml`). La prueba añadida
  comprueba la estructura física y el agarre. Compilación del nuevo ensamblado
  incluida en esa ejecución.
- Pendiente comprobar físicamente pinza, giro y suelta con Quest 2. La prueba
  automatizada no demuestra que el seguimiento manual seleccione la pieza.

## Historial de etapas previas al correctivo

M4.2: seis piezas e imagen. Unity 6000.3.27f2 compiló y ejecutó 15/15
EditMode en copia aislada (`/tmp/vrpa-m4-stage2-tests.xml`); verificó seis
IDs/caras/fragmentos y el atlas 768×512. La ilustración provisional propia
del león procede de `docs/lion-source.svg`, rasterizada con ImageMagick.
La organización espacial y manipulación de las seis piezas queda para M4.3.

M4.3: tablero y snap; M4.4: solución;
M4.5: transición desde el cuestionario; M4.6: pruebas finales y APK.
Cada etapa requiere compilación y pruebas antes de pasar a la siguiente.

## M4.3 y M4.4 — Verificación automatizada

- M4.3: tablero 3×2 con casillas ocupadas/libres, rechazo de duplicados,
  retirada/recolocación y snap que conserva cara/giro. Unity ejecutó
  18/18 EditMode (`/tmp/vrpa-m4-stage3-tests.xml`).
- M4.4: solución compara seis IDs, cara y cuarto de vuelta discretos;
  prueba puzzle incompleto, posición/cara/giro incorrectos y correcto.
  Unity ejecutó 19/19 EditMode (`/tmp/vrpa-m4-stage4-tests.xml`).
- La estabilidad física del snap y agarre tras recolocar requieren Quest 2.

## M4.5 — Integración con M3

- Registro de la versión inicial v0.4: tras el sexto acierto aparecía Entrar al
  puzzle y la etapa inicial creaba seis cubos. La prueba física detectó que
  aparecían juntos; el flujo quedó sustituido por la integración progresiva
  documentada en M4.1 correctivo, arriba.
- El botón Comprobar emite el resultado sin descontar vidas; Reiniciar vuelve
  a bienvenida, restablece recompensas y elimina la etapa de puzzle.
- EditMode en copia aislada: 21 Passed / 0 Failed
  (`/tmp/vrpa-m4-stage5-tests.xml`). Incluye transición, seis piezas,
  prevención de segunda entrada y eventos Pointer de Comprobar.

## M4.6 — Verificación automatizada y APK base v0.4 (antes del correctivo)

- EditMode final en Unity 6000.3.27f2: **23 Passed, 0 Failed, 0 Inconclusive,
  0 Skipped** (`/tmp/vrpa-m4-final-editmode.xml`). 11 pruebas puzzle, cinco
  XR y siete del cuestionario M3.
- PlayMode final: **1 Passed, 0 Failed, 0 Inconclusive, 0 Skipped**
  (`/tmp/vrpa-m4-final-playmode.xml`). La interacción directa agarra, suelta y
  ajusta la pieza a la casilla; al volver a agarrarla, puede retirarse y
  liberarse fuera del tablero.
- El APK se recompiló después de la regresión de casilla ocupada. El build
  concluyó `Build Finished, Result: Success` en Unity 6000.3.27f2.
- Resultado: `Builds/Android/VRPuzzleAcademy-Quest2-v0.4-m4.apk`, SHA-256
  `979b85ea86726fa54925eb1c57cfe9d6538b27ba6e6a3f6025582be593053e35`.
  `aapt` confirma `com.vrpuzzleacademy.game`, versión 0.4.0/código 4,
  min SDK 32 y target SDK 34; ZIP contiene las bibliotecas ARM64 IL2CPP,
  Unity y OpenXR. El manifest incluye permiso de hand tracking.

## M4.6 — Instrucciones históricas del APK base v0.4

1. En Unity: `Window > General > Test Runner` → EditMode → Run All;
   después PlayMode → Run All. Ejecutar también
   `VR Puzzle Academy > Hands > 3. Validate Quest 2 hand setup`.
2. APK ya generado en `Builds/Android/VRPuzzleAcademy-Quest2-v0.4-m4.apk`.
   Para reproducirlo, usar `VR Puzzle Academy > M4 > Build Quest 2 puzzle APK`.
3. Con Quest 2 autorizado por ADB, desde la raíz del repositorio:
   `adb install -r VRPuzzleAcademy/Builds/Android/VRPuzzleAcademy-Quest2-v0.4-m4.apk`.
   Abrir el juego desde la biblioteca del visor.
4. Completar seis preguntas con índice y acceder a Entrar al puzzle.
   Verificar seis cubos, una mesa 3×2 y 6/6 piezas.
5. Agarrar una pieza con pinza, moverla, girarla y soltarla sobre una casilla.
   Repetir con mandos. Verificar que la casilla se marca ocupada y el cubo
   permanece estable. Retirarlo y colocarlo de nuevo.
6. Colocar una pieza en posición incorrecta y pulsar Comprobar: debe aparecer
   `Puzzle Incorrecto`, sin descontar vidas. Repetir con una cara incorrecta
   y con giro incorrecto. Corregir todo y comprobar `Puzzle Resuelto`.
7. Pulsar Reiniciar desde el puzzle: volver a bienvenida, conservar selector
   de asignatura y comenzar de nuevo con 0/6 recompensas.
8. Revisar logcat con `adb logcat -s Unity` para mensajes `[PUZZLE]` y errores.

Registrar el resultado real de Quest 2 antes de aceptar M4. Las pruebas
automatizadas no confirman ergonomía, pinza física ni legibilidad en visor.
