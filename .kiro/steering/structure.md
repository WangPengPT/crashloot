# Project Structure

## Root Directory Layout

```
action/
├── Assets/              # All game content and scripts
├── Packages/            # Package manifest and lock files
├── ProjectSettings/     # Unity project configuration
├── Library/             # Unity-generated cache (not version controlled)
├── Logs/                # Build and package logs
├── Temp/                # Temporary Unity files (not version controlled)
└── UserSettings/        # User-specific editor settings (not version controlled)
```

## Assets Folder Organization

```
Assets/
├── Scenes/              # Unity scene files
│   └── SampleScene.unity
├── Settings/            # Rendering and pipeline settings
│   ├── PC_RPAsset.asset           # PC render pipeline asset
│   ├── PC_Renderer.asset          # PC renderer settings
│   ├── Mobile_RPAsset.asset       # Mobile render pipeline asset
│   ├── Mobile_Renderer.asset      # Mobile renderer settings
│   ├── DefaultVolumeProfile.asset # Default post-processing
│   └── SampleSceneProfile.asset   # Scene-specific post-processing
├── TutorialInfo/        # Template tutorial content (can be removed)
│   ├── Scripts/
│   └── Icons/
└── InputSystem_Actions.inputactions  # Input action definitions
```

## Key Directories

### Assets/
The main content folder. All game assets, scripts, prefabs, materials, and scenes must be placed here or in subfolders.

### Packages/
Contains `manifest.json` (package dependencies) and `packages-lock.json` (locked versions). Managed by Unity Package Manager.

### ProjectSettings/
Unity project configuration files including:
- `ProjectSettings.asset` - Main project settings
- `TagManager.asset` - Tags and layers
- `InputManager.asset` - Legacy input settings
- `QualitySettings.asset` - Quality presets
- Graphics, physics, audio, and other system settings

### Library/
Auto-generated cache directory. Should be in `.gitignore`. Contains:
- Compiled assets
- Imported asset data
- Build artifacts
- Package cache

## Naming Conventions

- Scene files: PascalCase (e.g., `SampleScene.unity`)
- C# scripts: PascalCase matching class name (e.g., `Readme.cs`)
- Asset files: PascalCase with descriptive names
- Folders: PascalCase for organization

## Version Control Notes

**Include in version control:**
- `Assets/`
- `Packages/manifest.json`
- `ProjectSettings/`

**Exclude from version control:**
- `Library/`
- `Temp/`
- `Logs/`
- `UserSettings/`
- `*.csproj`, `*.sln` (auto-generated)

## Recommended Future Structure

As the project grows, consider organizing Assets like:

```
Assets/
├── _Project/           # Project-specific content
│   ├── Scripts/
│   ├── Prefabs/
│   ├── Materials/
│   ├── Textures/
│   ├── Audio/
│   └── Animations/
├── Scenes/
├── Settings/
└── ThirdParty/         # External assets/plugins
```
