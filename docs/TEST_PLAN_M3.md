# Plan de pruebas M3 — Cuestionario configurable

## Resultado de aceptación física (2026-11-25)

El usuario confirmó 10/10 criterios en Meta Quest 2 con el APK v0.3: arranque,
ambas manos, Comenzar por índice, dos asignaturas, seis preguntas con cuatro
respuestas, reintentos, una pieza por acierto, contador 6/6, mensaje final,
reinicio y respuesta por mandos. M3 queda aceptado. La batería EditMode previa
terminó con 12 Passed / 0 Failed.

## EditMode en Unity 6.3 LTS

1. Abrir `VRPuzzleAcademy` en una única instancia del Editor.
2. Abrir `Window > General > Test Runner`, pestaña `EditMode`.
3. Ejecutar `QuizM3Tests` y `QuestHandsSetupTests`.
4. Confirmar 0 fallos y que MainScene sigue con un EventSystem, un XR
   Interaction Manager, Canvas World Space, `XRUIInputModule` y
   `TrackedDeviceGraphicRaycaster`.
5. Ejecutar `VR Puzzle Academy > Hands > 3. Validate Quest 2 hand setup`.

Las pruebas M3 cubren carga del JSON válido, rechazo de datos inválidos,
respuesta incorrecta sin recompensa, acierto, prevención de premios repetidos,
seis aciertos, finalización, reinicio y eventos Pointer del botón. Las pruebas
XR existentes siguen verificando el rig y el callback persistente de Comenzar.

Resultado automatizado del 2026-11-25: Unity 6000.3.27f2 en copia aislada del
proyecto ejecutó 12 pruebas EditMode, **12 Passed / 0 Failed**. El XML está en
`/tmp/vrpa-m3-acceptance-tests.xml`. La repetición en el proyecto original
queda pendiente mientras su Editor mantenga el bloqueo.
La batería se repitió tras el build final: 12/12 en
`/tmp/vrpa-m3-final-apk-tests.xml`.

Build de prueba del 2026-11-25: APK v0.3 generado por Unity en una copia
aislada y comprobado con `aapt` y el contenido ZIP. Antes de `adb install`, el
visor debe aparecer como `device` en `adb devices -l`; si aparece
`unauthorized`, aceptar la solicitud de depuración USB dentro de Quest 2.

## Comprobación en Quest 2

1. Generar el APK desde `VR Puzzle Academy > M3 > Build Quest 2 quiz APK`.
   El archivo esperado es `Builds/Android/VRPuzzleAcademy-Quest2-v0.3-m3.apk`,
   Android ARM64/IL2CPP, versión 0.3.0 (código 3) y
   `com.vrpuzzleacademy.game`. Instalar con
   `adb install -r Builds/Android/VRPuzzleAcademy-Quest2-v0.3-m3.apk`.
2. Abrir la aplicación. Confirmar manos y mandos como en el APK v0.2.
3. En bienvenida, cambiar entre los dos bancos con `<` y `>`; pulsar Comenzar
   con el índice. Debe aparecer `Pregunta 1 de 6` y la asignatura elegida.
4. Acercar el índice y pulsar una respuesta: observar cambio de color y evento.
   Repetir con el rayo y botón de un mando.
5. Elegir una opción incorrecta: debe mostrar `Incorrecto`, mantener la misma
   pregunta y `Piezas: 0/6`, y permitir reintentar.
6. Elegir la correcta: debe mostrar feedback, subir a `Piezas: 1/6` y pasar a
   la siguiente pregunta. Intentar pulsar dos veces: no debe entregar dos piezas.
7. Acertar las seis: observar `Piezas: 6/6` y
   `¡Has conseguido todas las piezas!`.
8. Pulsar Reiniciar y comprobar que vuelve a la pregunta 1 con 0/6.
9. Comprobar en logcat los prefijos `[QUIZ]`, `[QUIZ-UI]` y `[UI-DIAG]`.

Registrar resultado real, versión de APK y defectos observados. M3 permanece
abierto hasta superar esta prueba física.
