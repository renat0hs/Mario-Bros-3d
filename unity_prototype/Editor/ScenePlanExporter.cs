using UnityEngine;
using UnityEditor;

// Exports a .unitypackage containing the prototype assets. Can be called from the Editor menu
// or via command line using -executeMethod UnityPrototype.Editor.ScenePlanExporter.ExportPackageFromCommand

public static class ScenePlanExporter
{
    [MenuItem("Tools/Export Prototype Package")]
    public static void ExportPackageMenu()
    {
        string exportPath = "Pilot_Prototype.unitypackage";
        ExportPackage(exportPath);
        EditorUtility.DisplayDialog("Export", "Exported package to: " + exportPath, "OK");
    }

    public static void ExportPackage(string exportPath)
    {
        // Adjust these asset paths if you place scripts/prefabs elsewhere
        string[] assets = new string[] {
            "Assets/unity_prototype",
            "Assets/Prefabs"
        };
        AssetDatabase.ExportPackage(assets, exportPath, ExportPackageOptions.Recurse);
        Debug.Log("Exported unitypackage to: " + exportPath);
    }

    // Method suitable for batchmode CLI: -executeMethod UnityPrototype.Editor.ScenePlanExporter.ExportPackageFromCommand
    public static void ExportPackageFromCommand()
    {
        // Save current project and refresh before export
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        string exportPath = System.IO.Path.Combine(Application.dataPath, "..", "Pilot_Prototype.unitypackage");
        ExportPackage(exportPath);
        Debug.Log("Export completed: " + exportPath);
        // Quit if running in batchmode
        if (Application.isBatchMode)
        {
            EditorApplication.Exit(0);
        }
    }
}
