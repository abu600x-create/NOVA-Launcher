# NOVA Launcher 0.4.0

NOVA is an independently developed Roblox launcher and companion app. Its UI, launcher logic, icon, overlay and winter theme are original NOVA work. No Voidstrap source code, assets or UI are included.

## 0.4.0

- Original NOVA launcher shell, app icon and startup splash.
- Direct activation of the current Roblox - Windows Store app by its validated App User Model ID; legacy desktop Player remains a fallback. No `roblox://` launch and no Voidstrap handler.
- Roblox installation initiated through the Microsoft Store winget source.
- NOVA AI floating companion window. Toggle it with the top-bar button or `Ctrl+Shift+Space`. It can stay above the game window in windowed/borderless mode.
- AI uses OpenAI's Responses API and the `gpt-6-luna` model. A user-provided API key is stored using Windows DPAPI for the current Windows user. API calls are billed separately by OpenAI.
- NOVA Frost/Aurora theme is applied to the NOVA companion overlay. The helper sends only text the user types; it does not capture the Roblox screen, inspect the game process or modify Roblox.
- Fonts and cursor selections continue to personalize NOVA itself.
- Added a shortcut to open Roblox and configure Roblox's own App Themes in Device preferences.

## Roblox compatibility and safety

Roblox's current policy prohibits modified Roblox clients and software that changes how the Roblox app works. NOVA therefore does not replace Roblox assets, fonts, cursors, DLLs or executable files and does not inject code into the client. This avoids tampering with the official app.

The current Roblox - Windows app supports curated App Themes for eligible Roblox Plus subscribers. Open Roblox > Settings > Device preferences > App Themes to choose an official theme if available on the account. NOVA Frost affects the NOVA overlay, not the Roblox menu.

NOVA AI does not view the game screen or extract game content. Send only text you choose to type. Never paste Roblox passwords, cookies or session tokens into the assistant.

## Configure NOVA AI

1. Open NOVA and click **NOVA AI** or press `Ctrl+Shift+Space`.
2. Click the gear button.
3. Paste your own OpenAI API key.
4. The key is encrypted with Windows DPAPI and saved under your Windows user profile.

OpenAI API usage has separate billing from a ChatGPT subscription. A key is not included with NOVA.

## Build

On Windows with the .NET 10 SDK, run `BuildNOVA.bat`. GitHub Actions executes layout, launch, installer and assistant serialization tests before publishing a self-contained win-x64 EXE.

## Project rules

- Do not use any Voidstrap code, assets or visual resources.
- Do not modify the Roblox client or interfere with anti-cheat.
- Do not restore the `roblox://` launch path.
- Keep credentials out of source control and plain-text settings.
