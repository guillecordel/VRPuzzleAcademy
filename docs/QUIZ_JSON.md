# Cuestionarios JSON de VR Puzzle Academy

Los bancos de preguntas son archivos locales en
`VRPuzzleAcademy/Assets/_VRPuzzleAcademy/Resources/QuestionBanks/`. Se incluyen
en el APK y funcionan sin conexión. Modificar un banco requiere generar e
instalar un APK nuevo.

Se incluyen dos bancos de ejemplo: `interfaces_usuario.json` y
`accesibilidad.json`. Se puede elegir entre ellos en la pantalla de bienvenida.

## Crear otro banco

1. Copiar `interfaces_usuario.json` a `nombre_asignatura.json` en la misma carpeta.
2. Editar `subject` y añadir al menos seis objetos en `questions`.
3. En el visor, seleccionar la asignatura con los botones `<` y `>` del panel
   de bienvenida. Aparecen cuando hay al menos dos bancos válidos.
4. Para definir la selección inicial, en MainScene seleccionar `Welcome Panel`
   y cambiar `Quiz Game Controller > Question Bank Resource Path` a
   `QuestionBanks/nombre_asignatura`, sin la extensión `.json`.
5. Ejecutar las pruebas EditMode y probar el flujo completo en Quest 2.

Ejemplo de una pregunta:

```json
{
  "id": "iu-01",
  "prompt": "¿Qué describe la usabilidad?",
  "answers": ["Respuesta A", "Respuesta B", "Respuesta C", "Respuesta D"],
  "correctIndex": 0,
  "explanation": "Explicación educativa opcional."
}
```

`id` debe ser único dentro del banco; `correctIndex` comienza en cero. No se
aceptan respuestas vacías. La partida utiliza las seis primeras preguntas del
archivo, en orden. Las respuestas incorrectas permiten reintentar y no quitan
vidas. Cada pregunta acertada entrega exactamente una pieza.

Si el archivo falta o es inválido, el mensaje de error aparece en el panel de
bienvenida y se registra con el prefijo `[QUIZ]` en logcat/Console. El botón
Comenzar no avanza hasta disponer de un banco válido.
