# ShootXR

ShootXR is a Unity XR shooting game project built with the XR Interaction Toolkit.

## Requirements

- Unity `2022.3.62f2`
- XR Interaction Toolkit `2.6.5`
- A compatible XR headset and controller setup for device testing

The project also includes the XR Interaction Toolkit Device Simulator sample for editor-based testing.

## Open the project

1. Open Unity Hub.
2. Select **Add** and choose this project folder.
3. Open the project with Unity `2022.3.62f2`.
4. Open `Assets/Scenes/SampleScene.unity` and press **Play**.

Unity will restore the packages listed in `Packages/manifest.json` on first open.

## Project layout

- `Assets/Scenes/` - Unity scenes.
- `Assets/Scripts/` - Gameplay and UI scripts.
- `Assets/Prefab/` - Reusable prefabs.
- `Assets/Material/` - Materials and texture assets.
- `Packages/` - Unity package manifest and lock file.
- `ProjectSettings/` - Shared Unity project settings.

## Main scripts

- `GunShootXR.cs` and `XRGunFireController.cs` - XR gun and firing behavior.
- `Target.cs` - Target behavior.
- `StartPanel.cs`, `GamePanel.cs`, and `EndPanel.cs` - Game flow UI panels.

## Version control

Generated Unity folders such as `Library/`, `Temp/`, and `Obj/` are excluded by `.gitignore`. Commit the contents of `Assets/`, `Packages/`, and `ProjectSettings/` needed to reproduce the project.
