# Plan de pruebas M5 — Profesor, Alumno y catálogo

## Estado de implementación

El catálogo versionado, la persistencia y el portal de roles están implementados.
La importación JSON/PDF/DOCX y la edición detallada de preguntas siguen pendientes;
no deben considerarse verificadas hasta añadir sus pruebas y ejecutar Unity.

## Desktop Simulation

1. Abrir MainScene, activar `VR Puzzle Academy > Testing > Desktop Simulation`
   y pulsar Play.
2. Confirmar que la primera capa ofrece Profesor y Alumno sobre el Canvas XR.
3. Profesor: crear una asignatura y un borrador, cambiar de examen, intentar
   publicar un borrador incompleto y comprobar el error; un examen completo
   puede publicarse, despublicarse y probarse con el motor existente.
4. Alumno: comprobar que solo aparecen exámenes publicados y que no existen
   botones de crear, importar, editar o publicar. Elegir examen, volver a la
   bienvenida y completar quiz y puzzle.
5. Reiniciar Unity y confirmar que el catálogo persiste. Guardar una segunda
   vez y comprobar `education-catalog-v1.json.backup` en persistentDataPath.

## Automatización registrada

- Catálogo/persistencia: 44/44 EditMode en `/tmp/vrpa-m5-catalog-editmode.xml`.
- Portal inicial: **44/44 EditMode** y **7/7 PlayMode** en
  `/tmp/vrpa-m5-role-playmode-final2.xml`. La prueba específica confirma la
  separación de controles Profesor/Alumno. No se genera APK M5 hasta completar
  importadores y edición de preguntas.

## Quest 2

Pendiente. Verificar legibilidad, toque y rayo en ambos portales, persistencia
tras cerrar la aplicación y el flujo completo Alumno → quiz → puzzle. La
selección local de Profesor no es autenticación; una distribución real necesita
un proveedor de identidad implementado sobre `IRoleAuthorization`.
