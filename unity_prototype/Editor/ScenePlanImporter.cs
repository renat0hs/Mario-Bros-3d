using System;
using System.IO;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

// Simple editor importer that reads imported_docs/scene-plan.json (relative to the project root)
// and creates placeholder GameObjects (cubes/spheres) for platforms, enemies and collectibles.
// Place this file under Assets/Editor/ or any Editor folder in your Unity project.

[Serializable]
public class ScenePlan
{
    public Meta meta;
    public Vector3Data playerStart;
    public CameraData camera;
    public BoundsData levelBounds;
    public PlatformData[] platforms;
    public EnemyData[] enemies;
    public CollectibleData[] collectibles;
    public CheckpointData checkpoint;
    public GoalData goal;
}

[Serializable] public class Meta { public string title; public string description; }
[Serializable] public class Vector3Data { public float[] position; public float[] rotation; }
[Serializable] public class CameraData { public string type; public float[] offset; public float[] lookAtOffset; }
[Serializable] public class BoundsData { public float[] min; public float[] max; }
[Serializable] public class PlatformData { public string id; public string type; public float[] position; public float[] scale; public MovementData movement; }
[Serializable] public class MovementData { public string axis; public float[] range; public float speed; }
[Serializable] public class EnemyData { public string id; public string type; public string prefab; public float[] position; public float[] patrol; public string behavior; }
[Serializable] public class CollectibleData { public string id; public string type; public float[] position; }
[Serializable] public class CheckpointData { public string id; public float[] position; }
[Serializable] public class GoalData { public string id; public float[] position; public string type; }

public static class ScenePlanImporter
{
    private const string DEFAULT_RELATIVE_PATH = "../imported_docs/scene-plan.json"; // relative to Assets/ folder

    [MenuItem("Tools/Import Scene Plan from imported_docs/scene-plan.json")]
    public static void ImportScenePlanMenu()
    {
        string assetsPath = Application.dataPath; // .../ProjectName/Assets

        // Candidate locations to look for scene-plan.json. This covers common places
        // including a copy placed next to the unity_prototype folder (useful before copying to Assets).
        string[] candidatePaths = new string[] {
            Path.Combine(assetsPath, DEFAULT_RELATIVE_PATH), // ../imported_docs/scene-plan.json (project root imported_docs)
            Path.Combine(assetsPath, "StreamingAssets", "scene-plan.json"),
            Path.Combine(assetsPath, "unity_prototype", "scene-plan.json"), // if you left the json next to unity_prototype and then copied the folder to Assets
            Path.Combine(assetsPath, "scene-plan.json"), // Assets/scene-plan.json
            Path.Combine(assetsPath, "..", "imported_docs", "scene-plan.json") // alternative relative path
        };

        string jsonPath = null;
        foreach (var p in candidatePaths)
        {
            if (File.Exists(p))
            {
                jsonPath = p;
                break;
            }
        }

        if (string.IsNullOrEmpty(jsonPath))
        {
            string checkedPaths = string.Join("\n", candidatePaths);
            EditorUtility.DisplayDialog("Scene Plan Importer", "No scene-plan.json found. Place it in one of the checked locations (e.g. Assets/StreamingAssets/scene-plan.json or Assets/unity_prototype/scene-plan.json).\nChecked:\n" + checkedPaths, "OK");
            return;
        }

        string json = File.ReadAllText(jsonPath);
        ScenePlan plan = JsonUtility.FromJson<ScenePlan>(json);
        if (plan == null)
        {
            Debug.LogError("Failed to parse scene-plan.json with JsonUtility. Ensure structure matches the importer types.");
            return;
        }

        GameObject root = new GameObject("ScenePlan_Imported");

        // Create player start and a Player placeholder (capsule) with CharacterController and PlayerController if available
        if (plan.playerStart != null && plan.playerStart.position != null && plan.playerStart.position.Length >= 3)
        {
            Vector3 startPos = ToV3(plan.playerStart.position);
            var go = new GameObject("PlayerStart");
            go.transform.position = startPos;
            go.transform.SetParent(root.transform);

            // Create a visible Player placeholder
            GameObject player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            player.name = "Player";
            player.transform.position = startPos + Vector3.up * 0.9f; // sit on top of ground
            player.transform.SetParent(root.transform);

            // Ensure a CharacterController is available for movement scripts
            if (player.GetComponent<CharacterController>() == null)
            {
                player.AddComponent<CharacterController>();
            }

            // Try to attach a PlayerController script if exists in project
            Type playerCtrl = GetTypeByName("PlayerController");
            if (playerCtrl != null)
            {
                player.AddComponent(playerCtrl);
            }

            // Tag the gameobject as Player if tag exists (optional)
            try
            {
                player.tag = "Player";
            }
            catch { }
        }

        // Platforms
        if (plan.platforms != null)
        {
            GameObject platformsParent = new GameObject("Platforms");
            platformsParent.transform.SetParent(root.transform);
            foreach (var p in plan.platforms)
            {
                GameObject plat = GameObject.CreatePrimitive(PrimitiveType.Cube);
                plat.name = p.id ?? "Platform";
                if (p.position != null && p.position.Length >= 3) plat.transform.position = ToV3(p.position);
                if (p.scale != null && p.scale.Length >= 3) plat.transform.localScale = ToV3(p.scale);
                plat.transform.SetParent(platformsParent.transform);
                // Add tag/layer or marker component
                plat.AddComponent<BoxCollider>();
                // If platform is moving, add a MovingPlatform placeholder component if exists
                if (p.type != null && p.type.ToLower().Contains("moving") && p.movement != null)
                {
                    Type movingType = GetTypeByName("MovingPlatform");
                    if (movingType != null)
                    {
                        plat.AddComponent(movingType);
                    }
                    else
                    {
                        // attach a simple script to indicate movement parameters (optional)
                    }
                }
            }
        }

        // Enemies
        if (plan.enemies != null)
        {
            GameObject enemiesParent = new GameObject("Enemies");
            enemiesParent.transform.SetParent(root.transform);
            foreach (var e in plan.enemies)
            {
                GameObject enemy = GameObject.CreatePrimitive(PrimitiveType.Capsule);
                enemy.name = e.id ?? "Enemy";
                if (e.position != null && e.position.Length >= 3) enemy.transform.position = ToV3(e.position);
                enemy.transform.SetParent(enemiesParent.transform);
                // Try to attach script by prefab name
                Type t = GetTypeByName(e.prefab ?? e.type);
                if (t != null) enemy.AddComponent(t);
            }
        }

        // Collectibles
        if (plan.collectibles != null)
        {
            GameObject colParent = new GameObject("Collectibles");
            colParent.transform.SetParent(root.transform);
            foreach (var c in plan.collectibles)
            {
                GameObject crystal = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                crystal.name = c.id ?? "Crystal";
                if (c.position != null && c.position.Length >= 3) crystal.transform.position = ToV3(c.position);
                crystal.transform.localScale = Vector3.one * 0.6f;
                crystal.transform.SetParent(colParent.transform);
                // Add placeholder Collectible component if available
                Type collectType = GetTypeByName("Collectible");
                if (collectType != null) crystal.AddComponent(collectType);
            }
        }

        // Checkpoint
        if (plan.checkpoint != null && plan.checkpoint.position != null && plan.checkpoint.position.Length >= 3)
        {
            GameObject cp = new GameObject("Checkpoint");
            cp.transform.position = ToV3(plan.checkpoint.position);
            cp.transform.SetParent(root.transform);
            Type cpType = GetTypeByName("Checkpoint");
            if (cpType != null) cp.AddComponent(cpType);
        }

        // Goal
        if (plan.goal != null && plan.goal.position != null && plan.goal.position.Length >= 3)
        {
            GameObject goal = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            goal.name = plan.goal.id ?? "Goal";
            goal.transform.position = ToV3(plan.goal.position);
            goal.transform.localScale = new Vector3(1.6f, 0.4f, 1.6f);
            goal.transform.SetParent(root.transform);
        }

        Selection.activeGameObject = root;
        Debug.Log("Scene plan imported. Inspect the created GameObjects under 'ScenePlan_Imported'. Add real prefabs to replace placeholders.");
    }

    private static Vector3 ToV3(float[] a)
    {
        if (a == null || a.Length < 3) return Vector3.zero;
        return new Vector3(a[0], a[1], a[2]);
    }

    private static Type GetTypeByName(string name)
    {
        if (string.IsNullOrEmpty(name)) return null;
        // Try full search in loaded assemblies
        foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
        {
            var t = asm.GetType(name);
            if (t != null) return t;
        }
        // Try without namespace
        foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
        {
            foreach (var t in asm.GetTypes())
            {
                if (t.Name == name) return t;
            }
        }
        return null;
    }
}
