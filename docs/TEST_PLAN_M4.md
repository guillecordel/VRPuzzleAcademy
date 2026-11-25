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

M4.2: seis piezas e imagen; M4.3: tablero y snap; M4.4: solución;
M4.5: transición desde el cuestionario; M4.6: pruebas finales y APK.
Cada etapa requiere compilación y pruebas antes de pasar a la siguiente.
