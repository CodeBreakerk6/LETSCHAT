# Android APK app to load and view an FBX model

This repository provides a **Unity-based Android app workflow** for loading a 3D FBX model and exporting an APK.

> Why Unity? Unity imports FBX natively and is one of the fastest paths to a working Android APK viewer.

## What you get

- `unity/Scripts/ModelViewerController.cs`
  - Mobile-friendly camera orbit + pinch zoom.
- `unity/Scripts/RuntimeModelSwitcher.cs`
  - Lets you toggle between FBX model prefabs at runtime.

## Requirements

- Unity 2022.3 LTS or newer
- Android Build Support module installed in Unity Hub
- Android SDK/NDK + OpenJDK (can be managed by Unity)

## Setup (Unity)

1. Create a new **3D (URP or Built-in)** Unity project.
2. Copy the scripts from this repo into your project under `Assets/Scripts/`.
3. Import your FBX file(s): drag `.fbx` into `Assets/Models/`.
4. For each FBX, create a prefab in `Assets/Prefabs/`.
5. In your scene:
   - Add an empty GameObject named `ModelRoot`.
   - Add `RuntimeModelSwitcher` to a new object named `App`.
   - Assign:
     - `Model Root` = `ModelRoot`
     - `Model Prefabs` = your FBX prefabs
   - Add `ModelViewerController` to your `Main Camera` and set `Target = ModelRoot`.
6. Ensure your first model is centered (or call `CenterCurrentModel` from the switcher).

## Build APK

1. Open **File → Build Settings**.
2. Select **Android** and click **Switch Platform**.
3. In **Player Settings**:
   - Set package name (e.g., `com.example.fbxviewer`)
   - Set minimum API level (e.g., Android 8.0/API 26 or above)
4. Click **Build** to export APK.

## Notes about runtime FBX loading

This starter uses **imported FBX prefabs** (best reliability on mobile).
If you need true runtime loading of arbitrary FBX files from storage, you typically need a runtime importer plugin (commercial or custom), which is more complex and may impact APK size/performance.
