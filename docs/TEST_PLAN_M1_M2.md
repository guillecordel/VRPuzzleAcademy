# Verificación M1/M2 — escena VR y manos

Actualizado: 2026-10-30

## Automatizable en este entorno

| Verificación | Resultado actual |
| --- | --- |
| Versión Editor frente a `ProjectVersion.txt` | Coinciden: `6000.3.27f2` |
| Android Build Support | `Editor/Data/PlaybackEngines/AndroidPlayer` existe |
| SDK / Build Tools | SDK platforms 34–36 y Build Tools 36.0.0 presentes |
| NDK | r27c (`27.2.12479018`) presente |
| JDK | Temurin OpenJDK 17.0.18 presente |
| ADB | `37.0.0.p1` está instalado; daemon no puede abrir socket USB en este sandbox |
| Paquetes XR en manifest | Versiones fijadas en `Packages/manifest.json`; lock/cache aún no los resuelven |
| Compilación de scripts/escena | Pendiente: no se pudo abrir batch mientras el Editor tenía el proyecto en uso y Licensing Client no estaba disponible en el sandbox |
| APK | No generado |

## Revisión en Unity Editor

1. Abrir `VRPuzzleAcademy/` en Unity `6000.3.27f2`; resolver paquetes sin errores.
2. Confirmar en Package Manager XR Plug-in Management 4.5.4, OpenXR 1.15.1, XR Interaction Toolkit 3.3.2 y XR Hands 1.6.3.
3. Importar Meta XR SDK 207.0 por el canal oficial y ejecutar las correcciones recomendadas de Meta XR Project Setup Tool.
4. Importar TMP Essentials y ejecutar el menú `VR Puzzle Academy > Build first VR scene`.
5. Añadir el XR Origin Action-based y los interactors/raycaster de Starter Assets; configurar OpenXR Android y Meta Quest Hand Tracking desde Project Settings/Meta tool.
6. Revisar Console sin errores, abrir `MainScene`, verificar la cámara y botón, y ejecutar Play Mode según simulación disponible.
7. Ejecutar Edit Mode tests cuando se añadan pruebas de lógica; no existe aún suite propia.

## Prueba física requerida en Quest 2

- Configurar Android como plataforma, ARM64 y backend IL2CPP; construir APK sin errores.
- Con modo desarrollador activo y ADB autorizado, confirmar `adb devices -l` muestra `device`, instalar APK y lanzar aplicación.
- En el visor, activar Hand Tracking y dejar ambos mandos fuera de uso.
- Confirmar imagen estereoscópica estable, posición de cámara correcta y representación de ambas manos.
- Tocar el botón con poke y/o pinch; confirmar que muestra el mensaje de respuesta una sola vez.
- Repetir con pérdida temporal de seguimiento, diferente iluminación y mano izquierda/derecha.
- Registrar modelo/versión de Horizon OS, APK/build ID, pasos, resultado y defectos observados.

Hasta completar las pruebas en headset, el funcionamiento en Quest 2 está pendiente y no se declara validado.
