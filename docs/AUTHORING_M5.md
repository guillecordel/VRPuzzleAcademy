# Autoría de exámenes M5

## JSON

El importador acepta un `ExamImportDocument` con schema 1:

```json
{
  "schemaVersion": 1,
  "subjectName": "Interfaces",
  "exam": {
    "id": "interfaces-final-1",
    "subjectId": "se-asigna-al-guardar",
    "title": "Examen final",
    "description": "Descripción opcional",
    "questions": [
      {
        "id": "q1",
        "prompt": "¿Enunciado?",
        "answers": ["A", "B", "C", "D"],
        "correctIndex": 0,
        "explanation": "Explicación opcional"
      }
    ]
  }
}
```

También admite los bancos JSON M3. `correctIndex` usa 0–3. Para publicar se
requieren cuatro opciones no vacías, IDs únicos y entre 6 y 12 preguntas.

## DOCX y PDF

El reconocimiento fiable usa una pregunta numerada, cuatro opciones A–D y una
respuesta explícita:

```text
1. Enunciado
A. Primera opción
B. Segunda opción
C. Tercera opción
D. Cuarta opción
Correcta: B
Explicación: Texto opcional
```

También se acepta `*` delante de la opción correcta. Las respuestas ausentes no
se inventan: quedan sin marcar para revisión. PDF requiere una capa de texto y
`pdftotext` en el ordenador. Para PDF escaneado debe hacerse OCR previamente.
DOC binario antiguo debe convertirse a DOCX fuera de Unity.

## Persistencia y transferencia

El catálogo se guarda en `Application.persistentDataPath/education-catalog-v1.json`
y crea `.backup` al reemplazarlo. Los datos iniciales solo se copian cuando no
hay catálogo; actualizar el APK no reemplaza datos del profesor.

El menú de exportación crea un JSON transferible. En Quest 2 se coloca como
`Android/data/com.vrpuzzleacademy.game/files/Import/catalog-import.json`. Al
arrancar se añaden únicamente asignaturas/exámenes con IDs nuevos. Los
conflictos se omiten y el archivo procesado se renombra, evitando importaciones
repetidas y sobrescrituras silenciosas.
