# Plan de pruebas M4 — Rompecabezas 3D

## M4.1 — Pieza aislada

- La factoría crea un cubo 3D de 16 cm, con MeshFilter/MeshRenderer,
  BoxCollider, Rigidbody y XRGrabInteractable en Interaction Layer 0.
- Unity 6000.3.27f2 ejecutó en una copia aislada 13 pruebas EditMode:
  13 Passed, 0 Failed (`/tmp/vrpa-m4-stage1-tests.xml`). La prueba añadida
  comprueba la estructura física y el agarre. Compilación del nuevo ensamblado
  incluida en esa ejecución.
- Pendiente comprobar físicamente pinza, giro y suelta con Quest 2. La prueba
  automatizada no demuestra que el seguimiento manual seleccione la pieza.

## Etapas pendientes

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

- Tras el sexto acierto aparece Entrar al puzzle. Solo con 6/6 recompensas
  se crea una instancia de Puzzle Stage con seis cubos y una mesa 3×2.
- El botón Comprobar emite el resultado sin descontar vidas; Reiniciar vuelve
  a bienvenida, restablece recompensas y elimina la etapa de puzzle.
- EditMode en copia aislada: 21 Passed / 0 Failed
  (`/tmp/vrpa-m4-stage5-tests.xml`). Incluye transición, seis piezas,
  prevención de segunda entrada y eventos Pointer de Comprobar.

## M4.6 — Verificación automatizada y APK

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

## M4.6 — Instalación y prueba física pendientes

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
