# Technology Stack

## Engine & Version

- Unity Engine (version indicated by URP 17.2.0 compatibility)
- C# scripting
- .NET Standard 2.1 API compatibility level

## Rendering

- Universal Render Pipeline (URP) 17.2.0
- Separate renderer configurations for PC and Mobile platforms
- Post-processing with Volume Profiles
- HDR and Linear color space

## Key Packages & Dependencies

- `com.unity.render-pipelines.universal` (17.2.0) - Core rendering pipeline
- `com.unity.inputsystem` (1.14.2) - New Input System for cross-platform input
- `com.unity.ai.navigation` (2.0.9) - AI navigation and pathfinding
- `com.unity.ugui` (2.0.0) - UI system
- `com.unity.timeline` (1.8.9) - Cinematic and animation sequencing
- `com.unity.visualscripting` (1.9.8) - Visual scripting tools
- `com.unity.test-framework` (1.6.9) - Unit and play mode testing
- `com.unity.multiplayer.center` (1.0.0) - Multiplayer setup tools
- `com.unity.collab-proxy` (2.10.1) - Version control integration

## Build System

Unity uses its own build system. Projects are opened and built through the Unity Editor.

### Common Commands

Since this is a Unity project, most operations are performed through the Unity Editor GUI. However, for CI/CD or command-line operations:

- Open project: Launch Unity Editor and select the `action` folder
- Build: Use Unity Editor → File → Build Settings, or Unity command-line batch mode
- Run tests: Unity Editor → Window → General → Test Runner

### Platform-Specific Notes

- Android: IL2CPP scripting backend enabled, minimum SDK 23
- iOS: Metal graphics API, minimum iOS 13.0
- Standalone: Supports Windows, macOS, Linux

## File Formats

- `.unity` - Scene files (YAML format)
- `.asset` - Unity asset files (YAML format)
- `.cs` - C# scripts
- `.meta` - Unity metadata files (required for asset tracking)
- `.inputactions` - Input System action maps

## Important Conventions

- Never manually delete `.meta` files - they track asset GUIDs
- All assets must be placed within the `Assets/` folder
- Use Unity's serialization system for data persistence
- Input System uses action-based input (not legacy Input Manager)
