# Plan de pruebas M5 — autoría, roles y persistencia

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
