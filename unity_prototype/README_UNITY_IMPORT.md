Unity import & packaging — instrucciones rápidas

Qué hace esto
- Contiene editor scripts que te facilitan: (A) importar el `scene-plan.json` generado en `imported_docs/` como GameObjects placeholder en una escena Unity, y (B) exportar los assets del prototipo como `.unitypackage` desde la línea de comandos o desde el Editor.

Archivos añadidos
- `Editor/ScenePlanImporter.cs` — Menú: Tools > Import Scene Plan from imported_docs/scene-plan.json
  - Crea un GameObject root `ScenePlan_Imported` y añade placeholders para PlayerStart, Platforms, Enemies, Collectibles, Checkpoint y Goal.
- `Editor/ScenePlanExporter.cs` — Menú: Tools > Export Prototype Package
  - Exporta `Assets/unity_prototype` y `Assets/Prefabs` a `Pilot_Prototype.unitypackage` en la raíz del proyecto.

Pasos para usar (manualmente)
1. Abre tu proyecto Unity (recomendado: Unity 2021.3 LTS o 2022.3 LTS con URP si quieres usar URP).
2. Copia la carpeta `unity_prototype/` desde este workspace a `Assets/` dentro de tu proyecto Unity. Asegúrate de mantener la estructura `Assets/unity_prototype/Editor/ScenePlanImporter.cs`.
3. Copia `imported_docs/scene-plan.json` a la carpeta del proyecto Unity: preferentemente `Assets/StreamingAssets/scene-plan.json` o deja `imported_docs/scene-plan.json` en el directorio raíz del proyecto (el importador buscará en ambos lugares).
4. En Unity Editor, espera que compile los scripts. Ve a Tools > Import Scene Plan... para ejecutar la import. Verás un GameObject `ScenePlan_Imported` en la jerarquía.
  - Nota: el importer crea también un GameObject llamado `Player` (capsula) en la posición `PlayerStart`. Si tu proyecto contiene un script `PlayerController` o un prefab con ese nombre, el importer intentará asociarlo automáticamente. Puedes reemplazar el placeholder por tu prefab en `Assets/Prefabs` después de la importación.
5. Reemplaza manualmente los placeholders por tus prefabs reales (Player, EnemyWalker, EnemyJumper, Platform, MovingPlatform, Collectible, Checkpoint, Portal). El importer intenta asociar scripts por nombre si los encuentra; si no, crea primitivas y nombres descriptivos.

Exportar la package (.unitypackage)
- Opción gráfica: Menú Tools > Export Prototype Package. Esto generará `Pilot_Prototype.unitypackage` en la raíz del proyecto.

- Opción CLI (útil para CI o creación automática): desde PowerShell ejecuta (ajusta la ruta del Unity Editor y la ruta del proyecto):

```powershell
& "C:\Program Files\Unity\Hub\Editor\2022.3.18f1\Editor\Unity.exe" -projectPath "C:\Path\To\YourUnityProject" -batchmode -quit -executeMethod ScenePlanExporter.ExportPackageFromCommand
```

Reemplaza la ruta del editor y la del proyecto según tu instalación. El comando compilará los scripts en batchmode y ejecutará el método que exporta la package.

Limitaciones importantes
- No puedo ejecutar Unity aquí para generar el `.unitypackage`. Los scripts provistos te permiten generar/importar y exportar el paquete localmente en tu máquina con Unity instalado.
- El importer usa `JsonUtility`, que requiere que la estructura JSON coincida con las clases serializables dentro de `ScenePlanImporter.cs`. Si tu `scene-plan.json` sufre cambios estructurales importantes, avísame y actualizaré las clases.
- El importer crea primitivas como placeholders; reemplazar por prefabs reales es un paso manual (o puedo generar un importador adicional que busque prefabs en `Assets/Prefabs` y haga el reemplazo si me confirmas convención de nombres).

Siguientes pasos recomendados
- Si quieres, genero un pequeño Editor script adicional que, después de la importación, reemplace automáticamente placeholders por prefabs con nombres coincidentes en `Assets/Prefabs/`.
- Si quieres que yo prepare directamente el `.unitypackage` aquí, puedo generar los assets y un script que, al ejecutarlo en Unity mediante el comando de arriba, creará el paquete automáticamente.

Si quieres que prepare el reemplazo automático de placeholders por prefabs o que explique cómo ejecutar el comando con tu versión de Unity instalada, dime la versión de Unity que usas (ej.: 2022.3.18f1) y lo preparo todo listo para ejecutar.