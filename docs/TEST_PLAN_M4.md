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
