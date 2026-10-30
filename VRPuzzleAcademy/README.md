# VR Puzzle Academy

Proyecto Unity URP para Meta Quest 2. La versión del editor está fijada en `ProjectSettings/ProjectVersion.txt`.

## Abrir

Abre la carpeta `VRPuzzleAcademy/` con Unity Hub y deja que Unity Package Manager resuelva `Packages/manifest.json`.

## Primera escena

1. Confirma que TMP Essentials está importado (`Window > TextMeshPro > Import TMP Essential Resources`).
2. Ejecuta `VR Puzzle Academy > Build first VR scene` desde el menú del Editor.
3. Completa el XR Origin, OpenXR Android loader, hand tracking y los interactors de UI usando los Starter Assets de XR Interaction Toolkit y Meta XR Project Setup Tool. La guía en `../docs/SETUP_CACHYOS.md` registra ese flujo.

El generador crea el escenario estático, panel World Space y un botón con feedback. La escena generada por sí sola todavía no valida seguimiento ni interacción en Quest; revisar el checklist `../docs/TEST_PLAN_M1_M2.md`.
