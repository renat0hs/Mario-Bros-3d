Unity Prototype - Mario-style 3D Pilot
=====================================

This is ...... TADAAAAAAA mario 
-------------
This folder contains a minimal set of C# scripts and instructions to assemble a small playable pilot level in Unity (URP). The pilot demonsrates:

- Player movement (run, jump, double-jump)
- Basic enemies (walker, jumper)
- Collectibles (crystals)
- Checkpoints and level manager
- Camera follow

Recommended Unity setup
-----------------------
- Unity Editor: use Unity 2022.3 LTS (recommended) or later LTS that supports URP.
- Create a new 3D project and install Universal Render Pipeline (URP) via Package Manager.
- Create a URP pipeline asset and assign it in Project Settings -> Graphis

How to import these scripts
---------------------------
1. Copy the `unity_prototype` folder into your Unity project's `Assets/` folder (or copy files into `Assets/Scripts/`).
2. In Unity, create GameObjects and attach the corresponding scripts as described below.

Quick scene setup (minimal)
--------------------------
1. Create an empty Scene `PilotScene`.
2. Create a ground Plane (GameObject -> 3D Object -> Plane). Add a `BoxCollider` and mark as static.
3. Create platforms: 3D -> Cube. Scale and position as platforms. Add `BoxCollider` and optionally `Rigidbody` (set isKinematic=true).
4. Player:
   - Create an empty GameObject `Player` and add a `Capsule` or `Cube` sprite as child for visuals.
   - Add `Rigidbody` (mass ~1, freeze rotations X/Z) and `CapsuleCollider`
   - Attach `PlayerController.cs` script
5. Camera:
   - Create a Camera and attach `CameraController.cs`. Set target to Player
6. Enemies:
   - Create simple spheres/cubes for enemies. Attach `EnemyWalker.cs` or `EnemyJumper.cs`. Add collider and Rigidbody (isKinematic true for walker movement by script)
7. Collectibles:
   - Create small crystal object (sphere) with `Collectible.cs` and set tag `Collectible`
8. LevelManager:
   - Create empty GameObject `LevelManager` and attach `LevelManager.cs`

Wiring
------
- Assign references in the Inspector (player, camera target, spawn points, UI elements)
- Set physics layers and tags if needed (Player, Enemy, Collectible, Ground)

Controls
--------
- Keyboard: A/D or Left/Right to move, Space to jump, LeftShift to run.

Files included
--------------
- PlayerController.cs
- CameraController.cs
- EnemyWalker.cs
- EnemyJumper.cs
- Collectible.cs
- LevelManager.cs
- Checkpoint.cs
- UIManager.cs
- EnemyPatrol.cs (28-10-2025)
- GameManager.cs (28-10-2025)