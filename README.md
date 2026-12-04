# NOVA Launcher

Early Windows Forms prototype of a Roblox launcher, built with C# and .NET 10.

## Current prototype

- Dark NOVA desktop UI with Home, Appearance, and Optimization pages.
- Launcher font selection and launcher cursor selection.
- Roblox launch via the `roblox://` protocol, with website fallback.
- FPS preference note that points users to Roblox's own Maximum Frame Rate setting.
- Optional cleanup of Roblox log files older than 14 days.
- Local JSON settings stored under `%AppData%\NovaRobloxLauncher\settings.json`.

The prototype does not patch Roblox, inject DLLs, modify game memory, or bypass Roblox protections. The current FPS selector is a reminder/preference only; it does not unlock or force an FPS limit. Launcher font/cursor settings affect NOVA itself, not the Roblox game window.

## Build on Windows

Install the .NET 10 SDK, then double-click `BuildNOVA.bat`.

The script invokes one `dotnet publish` command. There is no separate `dotnet restore` step. On a clean project, the .NET SDK may perform its normal implicit dependency/framework restore as part of `dotnet publish`.

Output:

```text
publish\NOVA Launcher.exe
```

## Build with GitHub Actions

The workflow at `.github/workflows/build-windows.yml` builds a self-contained, single-file Windows x64 executable on pushes to `main` and on manual workflow dispatch. The executable is uploaded as the `NOVA-Launcher-win-x64` workflow artifact.

## Project files

- `Program.cs` — application source.
- `NovaRobloxLauncher.csproj` — .NET project configuration.
- `BuildNOVA.bat` — local Windows build helper.
- `.github/workflows/build-windows.yml` — automated Windows build.
