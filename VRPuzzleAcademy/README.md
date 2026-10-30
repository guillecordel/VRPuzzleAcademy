# VR Puzzle Academy

Proyecto Unity URP en desarrollo para Meta Quest 2. Unity está fijado en `6000.3.27f2`; paquetes XR instalados y resueltos: XR Plug-in Management 4.5.4, OpenXR 1.15.1, XR Interaction Toolkit 3.3.2 y XR Hands 1.6.3.

## Abrir

Abre esta carpeta con Unity Hub y deja que Unity Package Manager resuelva el manifiesto. La instalación local ya contiene Android Build Support, SDK/NDK y OpenJDK; revisa `../docs/TECH_STACK.md` para versiones y límites.

## Escena inicial y manos

`Assets/_VRPuzzleAcademy/Scenes/MainScene.unity` contiene el escenario inicial, panel World Space, `Start Button` y un EventSystem. En el estado actual, el objeto llamado XR Origin es todavía un placeholder: no ejecutar build APK hasta aplicar la configuración XR.

1. En el Editor ejecuta `VR Puzzle Academy > Hands > 1. Import official XRI hands samples` y espera a que importe/compile.
2. Ejecuta `VR Puzzle Academy > Hands > 2. Configure Quest 2 hand tracking`. El menú asigna OpenXR para Android, configura Quest/hand tracking, añade el rig XRI de ambas manos si falta, prepara el poke de UI y mueve MainScene al inicio de la lista de escenas.
3. Ejecuta `VR Puzzle Academy > Hands > 3. Validate Quest 2 hand setup` y resuelve cualquier diagnóstico.
4. En File > Build Profiles selecciona Android/Meta Quest, confirma MainScene, genera el APK y revisa el manifest.

El setup utiliza la demo oficial de manos de XR Interaction Toolkit con OpenXR; Meta XR Interaction SDK no está importado. El gesto inicial previsto para UI es el toque con índice del `XRPokeInteractor`. La comprobación en Editor no sustituye la prueba real en Quest.

## Verificación

Consulta `../docs/TEST_PLAN_M1_M2.md` para comprobaciones de Editor, build Android, prueba manual hands-only y análisis de los artefactos de Scene View. No se ha compilado/instalado APK ni se ha probado Quest 2; por tanto, no se afirma que seguimiento de cabeza/manos o pulsación de UI funcionen todavía en hardware.
