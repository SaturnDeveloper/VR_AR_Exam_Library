# VRMaze Unity Library

Unity scripts for the AR/VR practical exam maze exercise.

Target: Cardboard-like VR maze with gaze interaction, world-space UI, mini-map, random pickups/enemies on NavMesh, health bar, goal summary, torch flicker + spatial sound.

## Quick setup
1. Create folders in Unity: `Scripts`, `Prefabs`, `Materials`, `Audio`, `UI`.
2. Copy all `.cs` files from `Scripts` into your Unity `Assets/Scripts` folder.
3. Install/enable packages as needed: TextMeshPro, AI Navigation/NavMeshSurface, ProBuilder.
4. Bake NavMesh after building the maze.
5. Create empty objects: `GameManager`, `Pickups`, `Enemies`, `SpawnPoint`, `GUIFront`, `BottomGUI`.
6. Add `GameManager.cs` to `GameManager` and assign all inspector references.
7. Put a trigger sphere on the player/camera child, tag it `Player`, hide its renderer.
8. On collectable/enemy prefabs add collider + EventTrigger or collider trigger as needed.
9. On goal prefab add trigger collider/rigidbody and `GoalController.cs`.
10. Use `GameManager.ResetGame()` for Reset button, `OpenMenu()/CloseMenu()/QuitGame()` for menu buttons.

All scripts contain English comments to match submission requirements.
