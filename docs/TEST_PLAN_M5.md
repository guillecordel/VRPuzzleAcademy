# Plan de pruebas M5 — autoría, roles y persistencia

## M5.3 — confort del cuestionario y seguridad de la mesa

### Automatización ejecutada

- Unity `6000.3.27f2`, copia aislada de verificación:
  - EditMode: **61 passed, 0 failed, 0 inconclusive, 0 skipped**.
  - PlayMode: **8 passed, 0 failed, 0 inconclusive, 0 skipped**.
- XML: `/tmp/vrpa-m53-editmode.xml` y `/tmp/vrpa-m53-playmode.xml`.
- Se prueban distancia/orientación horizontal del Quiz a 1,2 m, tipografía y
  botones aumentados, Canvas compartido inmóvil, parámetros reales del
  `CharacterController` del rig oficial, limitación del escalón, alerta sin
  collider ni movimiento de cabeza, restauración al reiniciar, collider de
  mesa para física, piezas y SafetyFloor.
- Build Android ARM64/IL2CPP terminado. APK:
  `Builds/Android/VRPuzzleAcademy-Quest2-v0.5.3-m53-comfort-fix.apk`.

### Prueba manual pendiente en Meta Quest 2

1. Instalar el APK v0.5.3 sin borrar datos de la aplicación.
2. Entrar como Alumno, seleccionar asignatura/examen y comenzar.
3. Confirmar que el enunciado y las cuatro respuestas están cómodos y legibles,
   aproximadamente a 1,2 m, sin que el panel siga continuamente la cabeza.
4. Completar preguntas y comprobar piezas, manipulación, tablero y SafetyFloor
   como en M5.2.
5. Durante montaje, acercarse lentamente a la mesa en room scale. Confirmar que
   la posición vertical del usuario/cámara no se eleva ni acumula cambios, que
   aparece el borde naranja al acercarse y que la mesa conserva su colisión con
   las piezas. No avanzar el cuerpo atravesando mobiliario real.
6. Confirmar agarre, movimiento y colocación de cubos con manos y mandos.

M5.3 no está aceptado hasta que el usuario complete estos pasos en Quest 2.

## M5.2 — verificación ejecutada

- Unity 6000.3.27f2, copia aislada: **56/56 EditMode** y **7/7 PlayMode**;
  cero fallos, omisiones o inconclusas. XML finales:
  `/tmp/vrpa-m52-final-editmode.xml` y `/tmp/vrpa-m52-final-playmode.xml`.
- EditMode comprueba asignaturas con publicados, exclusión de las que solo
  tienen borradores, selección de asignatura, filtrado por `subjectId`,
  elección de uno entre varios exámenes, retorno sin mutación y la geometría
  horizontal del menú a 1,7 m mirando al usuario.
- PlayMode recorre Profesor, roles, asignatura, examen exacto, retorno y Quiz;
  además conserva las siete regresiones de M3/M4/M4.5 sobre UI, recompensas,
  caída progresiva, SafetyFloor, agarre y puzzle.

## Prueba física M5.2

1. Instalar conservando el catálogo: `adb install -r
   VRPuzzleAcademy/Builds/Android/VRPuzzleAcademy-Quest2-v0.5.2-m5-navigation.apk`.
2. Antes de abrir, mirar deliberadamente en una dirección distinta a `+Z` del
   guardián. El panel debe aparecer delante, vertical, aproximadamente a 1,7 m.
3. Mover la cabeza: el panel no debe seguirla ni reposicionarse continuamente.
4. Alumno debe mostrar primero asignaturas con el número de publicados. Una
   asignatura que solo tenga borradores no debe aparecer.
5. Elegir una asignatura: deben verse exclusivamente sus exámenes publicados.
   Elegir uno concreto, volver a asignaturas, regresar y comenzar ese examen.
6. Comprobar páginas anterior/siguiente si existen más de cuatro asignaturas o
   exámenes, usando dedo índice y ambos mandos.
7. Completar Quiz y Puzzle para confirmar que mesa, piezas, agarre, tablero y
   SafetyFloor conservan su posición y comportamiento de v0.5.1/M4.

La geometría automatizada no sustituye esta comprobación física.

## Verificación M5.1 ejecutada

- Unity 6000.3.27f2, copia aislada: **54/54 EditMode** y **7/7 PlayMode**;
  cero fallos, omisiones o inconclusas. Resultados:
  `/tmp/vrpa-m5-ui-editmode.xml` y `/tmp/vrpa-m5-ui-playmode.xml`.
- Se verificó el `catalog-import.json` entregado contra el schema real, la
  fusión aditiva hasta 3 asignaturas/3 exámenes, el rechazo preservando el
  archivo original, pantallas excluyentes, raycasts bloqueados, edición con
  teclado, guardado de asignatura e inicio funcional del Quiz.
- El teclado mediante manos/mandos y su ergonomía requieren prueba física.

## Importar el catálogo de prueba en Quest 2

1. Instalar M5.1 con `adb install -r`; `-r` conserva
   `education-catalog-v1.json`.
2. Detener la aplicación, crear la bandeja y copiar el archivo de la raíz.
3. Iniciar una vez, esperar a que procese y extraer el catálogo persistente.
4. El `jq` final debe informar `subjects: 3`, `exams: 3`, y mostrar el nuevo
   título. El archivo de bandeja solo se renombra `.imported-*` si tuvo éxito;
   ante rechazo permanece y aparece `.error.txt`.

```bash
adb install -r VRPuzzleAcademy/Builds/Android/VRPuzzleAcademy-Quest2-v0.5.1-m5-ui-fix.apk
adb shell am force-stop com.vrpuzzleacademy.game
adb shell mkdir -p /sdcard/Android/data/com.vrpuzzleacademy.game/files/Import
adb push catalog-import.json /sdcard/Android/data/com.vrpuzzleacademy.game/files/Import/catalog-import.json
adb shell monkey -p com.vrpuzzleacademy.game -c android.intent.category.LAUNCHER 1
sleep 5
adb shell am force-stop com.vrpuzzleacademy.game
adb pull /sdcard/Android/data/com.vrpuzzleacademy.game/files/education-catalog-v1.json ./education-catalog-v1-after-import.json
jq '{subjects:(.subjects|length),exams:([.subjects[].exams[]]|length),imported:[.subjects[]|select(.id=="m5-import-subject-accessibility")|{name,exams:[.exams[]|{title,status,questions:(.questions|length)}]}]}' education-catalog-v1-after-import.json
```

## Automatización ejecutada

- Unity 6000.3.27f2, copia aislada: **52/52 EditMode**, 0 fallos, 0 omitidas,
  0 inconclusas (`/tmp/vrpa-m5-editmode-final.xml`).
- Unity 6000.3.27f2, copia aislada: **7/7 PlayMode**, 0 fallos, 0 omitidas,
  0 inconclusas (`/tmp/vrpa-m5-playmode.xml`).
- EditMode cubre edición, borrado confirmado, orden, publicación, JSON válido e
  inválido, DOCX válido y ambiguo, PDF textual, PDF sin texto/OCR, conflictos,
  transferencia, persistencia, roles, compatibilidad del puzzle y regresiones.
- PlayMode cubre separación Profesor/Alumno y presencia del editor, además de
  las regresiones de UI, recompensas, piezas, SafetyFloor, agarre y puzzle.

## Desktop Simulation

1. Abrir MainScene y activar `VR Puzzle Academy > Testing > Desktop Simulation`.
2. Play → Profesor → seleccionar o crear asignatura y examen → Editar preguntas.
3. Crear seis preguntas, rellenar cuatro opciones, marcar Correcta y guardar.
4. Probar reordenación y borrar; Eliminar debe requerir una segunda pulsación.
5. Publicar: un borrador incompleto debe mostrar un error; uno completo se
   publica y puede probarse con el motor M3/M4.
6. Cambiar a Alumno y confirmar que solo aparecen exámenes publicados y que no
   existen controles de edición/importación.
7. Salir y volver a Play para comprobar persistencia.

## Importadores de escritorio

1. Abrir `VR Puzzle Academy > M5 > Import Exam Documents`.
2. Seleccionar JSON, DOCX o PDF con texto. Revisar errores y cada pregunta.
3. No marcar automáticamente respuestas ausentes; corregirlas manualmente.
4. Confirmar el borrador y revisarlo desde Profesor antes de publicar.
5. Un PDF escaneado debe indicar que necesita OCR; un DOC debe solicitar
   conversión a DOCX. Un ID repetido debe bloquear el guardado salvo que se
   marque Guardar como copia.

## Transferencia y Quest 2

1. Exportar con `VR Puzzle Academy > M5 > Export Catalog for Quest 2` usando
   el nombre `catalog-import.json`.
2. Instalar el APK 0.5.0, crear el directorio de importación y transferir:

   ```bash
   adb install -r Builds/Android/VRPuzzleAcademy-Quest2-v0.5.0-m5.apk
   adb shell mkdir -p /sdcard/Android/data/com.vrpuzzleacademy.game/files/Import
   adb push catalog-import.json /sdcard/Android/data/com.vrpuzzleacademy.game/files/Import/catalog-import.json
   ```

3. Cerrar y abrir la aplicación. La bandeja se procesa una vez y el archivo se
   renombra con sufijo `.imported-*`; IDs ya existentes se conservan sin cambios.
4. Profesor: revisar/publicar. Alumno: confirmar que solo ve el publicado.
5. Completar quiz y puzzle con manos y mandos, reiniciar la app y comprobar que
   el examen continúa disponible. Probar también una pieza fuera de la mesa y
   su recuperación por SafetyFloor.

La aceptación física M5 permanece pendiente hasta completar estos pasos en
Meta Quest 2.
