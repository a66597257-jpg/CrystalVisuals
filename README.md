# Crystal Visuals v0.2.0 — WPF starter

Windows desktop prototype targeting .NET 8.

## What works now
- Dark purple launcher UI and navigation.
- Version selector for Minecraft 1.16.5, 1.21, 1.21.4 (display/selection only).
- Mods manager: copies selected `.jar` files into the launcher's local `mods` folder.
- Shaders manager: copies selected `.zip` files into `shaderpacks`.
- Resource Packs manager: copies selected `.zip` files into `resourcepacks`.
- Refresh and open-folder actions for those managers.
- Local nickname profile saved in `%AppData%\\.crystalvisuals\\profile.txt`.

## Not implemented yet
- Minecraft installation/download and real game launch.
- Microsoft/Xbox/Minecraft OAuth authentication.
- Automatic loader installation (Fabric/Forge/NeoForge), mod compatibility checks,
  shader activation, and resource-pack activation in-game.
- Java/RAM launch configuration and packaged installer.

Do not enter Microsoft passwords into this app. Official browser-based OAuth will be required for real account support.

## Run
1. Install Visual Studio 2022 with **.NET desktop development** and .NET 8 SDK.
2. Open `CrystalVisuals/CrystalVisuals.csproj`.
3. Press F5.


## Build a Windows 10 executable
1. Install the **.NET 8 SDK** for Windows (not only the runtime).
2. Extract this ZIP file.
3. Double-click `build.bat` in the extracted project root.
4. After a successful publish, run `publish\CrystalVisuals.exe`.

The script publishes a self-contained Windows x64 executable. The first build requires an internet connection to restore .NET packages. This is still a prototype: Minecraft downloading, authentication, and actual game launching are not implemented.
