<img src="docs/images/icon.png" width="72" alt="SurfaceBacklightPit keyboard icon" align="right" />

# SurfaceBacklightPit

**English** · [Deutsch – vollständige deutsche Dokumentation](README.de.md)

**Keep your Microsoft Surface Type Cover keyboard backlight on longer — or always on.**

Free, open-source Windows tray utility for the Surface Pro keyboard backlight timeout problem. It sends a verified HID keep-alive command without changing the hardware timer.

[Downloads / Releases](https://github.com/Tim-Gurke/SurfaceBacklightPit/releases) · [Setup](#setup-portable-no-installer) · [Tray icon](#show-the-tray-icon-permanently) · [Security](#security--verification) · [FAQ](#faq)

[![Build SurfaceBacklightPit](https://github.com/Tim-Gurke/SurfaceBacklightPit/actions/workflows/build.yml/badge.svg?branch=main)](https://github.com/Tim-Gurke/SurfaceBacklightPit/actions/workflows/build.yml)

> **Latest stable version: [1.2.1](https://github.com/Tim-Gurke/SurfaceBacklightPit/releases/tag/v1.2.1)**. Tested on the developer's Surface Pro 5 (2017), Windows 11 / Type Cover 045E:09C0, including a Windows restart. The previous 1.0.0-rc.1 is withdrawn from testing after a Windows crash; cause not confirmed.

## Compatibility and new cover diagnosis

Version 1.2.1 includes the changes from the 1.2.0 test build: opt-in experimental support for seven additional classic Type Cover IDs, read-only diagnosis and reports in all five app languages. See the [compatibility matrix and test instructions](docs/compatibility.md) for verified hardware, experimental candidates and devices not enabled. Experimental approval is session-only and never sends light commands on startup. The existing verified control path remains unchanged.

## Screenshots

| Light appearance | Dark appearance |
| --- | --- |
| <img src="docs/images/app-de.webp" width="370" alt="SurfaceBacklightPit 1.1.0 in light mode" /> | <img src="docs/images/app-de-dark.webp" width="370" alt="SurfaceBacklightPit 1.1.0 in dark mode" /> |

Version 1.1.0, German interface; control disabled in both examples.

## Features

- Separate AC (60 s by default), battery (30 s) and optional low-battery profile (at or below 30% by default, Windows default). Low-battery threshold adjustable in 5% increments, including the selected percentage; AC takes priority over the percentage threshold. Independently enable the Windows energy saver profile (Windows default duration by default); when reported active, it takes priority even on AC. The UI shows the selected profile, duration and Windows saver status. If the status is unknown, the AC/battery/threshold profiles remain in effect.
- Windows default, ~30–120 seconds in 10-second increments, ~5/10 minutes, or always on.
- Optional mouse and touch activity, toggleable 60-second light test, optional autostart and tray controls.
- Automatic pause when locked or suspended; optional pause when the display is off.
- Read-only cover diagnosis, with copyable reports in the selected app language; no serial numbers or device paths included.
- Interface: English, Deutsch, Français, Español, हिन्दी.
- Appearance: Windows system default (initial setting), Light or Dark. On Windows 11 the chosen appearance applies after completely exiting and reopening the application. Windows high-contrast settings take precedence.
- No installation, telemetry, custom driver, firmware modification or simulated keystrokes.

The tray icon is white with amber rays when control or the light test is active. It does not measure the actual LED state.

**Compatibility:** Verified by the developer on Surface Pro (2017 / Surface Pro 5) with Type Cover USB VID:PID 045E:09C0, Windows 11. Earlier versions established the HID control, power profiles, settings restoration, autostart and appearance. The developer confirmed detection and light control on 1.2.0 and successful localized diagnosis and restart testing on 1.2.1. Other classic Type Cover IDs are experimental and require an exact descriptor match and an explicitly approved physical test; unsupported devices are not enabled. See the [compatibility matrix](docs/compatibility.md). Windows x64; Windows 10 not yet tested.

## Setup (portable, no installer)

1. Download the Windows x64 ZIP from [GitHub Releases](https://github.com/Tim-Gurke/SurfaceBacklightPit/releases). For the exact verified build, see the security section.
2. Extract the entire ZIP into a permanent folder, e.g. `C:\Tools\SurfaceBacklightPit`.
3. Check the SHA-256 hash against `SHA256SUMS.txt` from the official build using PowerShell: `Get-FileHash .\SurfaceBacklightPit-1.2.1.exe -Algorithm SHA256`. Scan the file with your antivirus. A matching hash checks integrity, not safety.
4. Open the executable normally. If Microsoft Defender SmartScreen identifies an unrecognized app, it may show the following warning (German Windows shown). Only proceed if you have verified the source, trust the file and your security scan is clear. Never ignore a malware detection or circumvent administrator policy.

<img src="docs/images/smartscreen-1.webp" width="480" alt="SmartScreen: More info" />

Select **More info** to display the executable name and publisher details. The current executable is unsigned, so the publisher may show as Unknown publisher despite the Tim-Gurke file metadata.

<img src="docs/images/smartscreen-2.webp" width="480" alt="Expanded SmartScreen details for version 1.1.0, showing Unknown publisher and Run anyway" />

The dialog may offer **Run anyway** for a verified, trusted download. This starts the portable program; it does not install it. If the warning cannot be dismissed normally, stop rather than disabling protection. See [Microsoft's explanation of SmartScreen reputation](https://learn.microsoft.com/en-us/windows/apps/package-and-deploy/smartscreen-reputation).

5. For the first test, exit the previous version and disable its autostart before launching the new EXE. The app restores saved settings, including the control switch. New installations start with control off. To test the UI alone, disable control in the old version before exiting.
6. Find the device and test the light. On experimental covers, first follow the [cover diagnosis test procedure](docs/compatibility.md). Then enable control, test the percentage profile and separately toggle Windows energy saver in Windows settings or Quick Settings. Check the displayed active profile and status before enabling autostart. Windows default stops refresh commands.

## Show the tray icon permanently

<img src="docs/images/tray.webp" width="290" alt="SurfaceBacklightPit keyboard icon with amber rays in the Windows 11 tray" />

1. Start SurfaceBacklightPit and click **Minimize** (or close its window using X).
2. Click the upward arrow (^) beside the Windows clock to show hidden tray icons.
3. Drag the keyboard icon from the overflow panel to the visible area near the clock and battery icon.
4. Double-click the keyboard icon to open settings, or right-click for the tray menu and its pause/exit controls.

Alternatively, open **Settings → Personalization → Taskbar → Other system tray icons** and turn on SurfaceBacklightPit (the label may vary by Windows version). The application must be running to appear. Enable **Start with Windows (tray)** for access after signing in.

## FAQ

**Do I need to install SurfaceBacklightPit?**  
No. Download the Windows x64 ZIP from [GitHub Releases](https://github.com/Tim-Gurke/SurfaceBacklightPit/releases), extract it completely to a permanent folder such as `C:\Tools\SurfaceBacklightPit\`, and launch `SurfaceBacklightPit-1.2.1.exe`. No installer and no separate .NET runtime installation are required; the runtime is bundled. Scan the executable with your antivirus before running it.

**Do I need administrator rights?**  
Try launching normally first. If the HID access is denied (Win32 error 5), close the program via the tray menu and test once using Run as administrator. Automatic startup does not elevate privileges. Whether standard-user access works on every system has not yet been verified.

**How do I enable or stop it?**  
Click Start light test when the backlight is dark. Stop it with the same button, or it ends automatically after 60 seconds. Then enable backlight control and set the plugged-in, battery and low-battery profiles. The window's X button hides it in the tray. Choose Pause to stop sending commands, or Exit to quit completely. The keyboard then returns to its normal timeout; the light need not go out immediately.

**Does it start automatically with Windows?**  
Only if you enable Start with Windows. The saved control switch and other settings are restored; at sign-in the app opens in the tray and waits five seconds before automatic light commands. A shortcut is created in the current user's Startup folder; no service or registry startup entry is created. Keep the executable at the same path. If you move it or upgrade to a versioned filename, disable autostart in the old version before exiting and enable it again in the new version.

The autostart entry also appears in Task Manager → Startup apps. The screenshot documents the verified 1.0.2 autostart; the executable includes developer name Tim-Gurke in the file metadata.

<img src="docs/images/autostart.webp" width="640" alt="SurfaceBacklightPit enabled in Windows 11 Task Manager Startup apps" />

**How do I change light or dark appearance?**  
Choose System default, Light or Dark under Appearance. Exit via the tray menu and reopen the EXE to apply the choice (a Windows restart is not necessary). In System default the Windows application color mode is read at application startup; if Windows changes mode while the tool is running, reopen the tool. Native light/accessible colors remain in use on unsupported Windows or high-contrast configurations.

**Where are my settings stored?**  
Locally in `%LOCALAPPDATA%\SurfaceBacklightPit\settings.json`. The app has no cloud account, telemetry or network access implemented. It measures session idle time or, in optional keyboard-only mode, receives only raw input headers to note keyboard activity timestamps. It does not retrieve key codes, typed keys or text.

**How do I update or uninstall it?**  
For updates, disable autostart in the old version, exit it completely, and place the new versioned EXE in the permanent folder. Enable autostart again in the new version if desired. Settings remain for future versions under the new name; previous SurfaceLightPit settings are not migrated. Remove the old SurfaceLightPit startup shortcut manually if present. To uninstall, disable autostart, exit via the tray, delete the extracted program folder and optionally delete `%LOCALAPPDATA%\SurfaceBacklightPit\` to remove settings. If autostart was left enabled, remove the SurfaceBacklightPit shortcut from the folder opened by `shell:startup`.

**Is it safe, and has it been independently audited?**  
The source contains no firmware flashing, custom drivers, key logging or intentional network connections. The build has developer metadata (Tim-Gurke), is unsigned and has not yet received an independent security audit. File metadata is not a verified publisher signature; SmartScreen may show Unknown publisher. An antivirus scan is recommended. Do not bypass an antivirus detection; report it and investigate first.

**Does it change the real keyboard timeout?**  
No. The verified HID command refreshes the backlight; the hardware's own timeout remains intact. Finite times are approximate. Always-on operation can increase battery use. The original brightness keys remain in use.

**Does mouse movement wake the light?**
Yes, if mouse and touch activity is enabled, including a Bluetooth mouse. Disable it for keyboard-only extension. The Type Cover may still wake from its own touchpad natively. No native timeout is changed.

## Technical details

The tested Microsoft Type Cover exposes a HID collection with usage page FF05, usage 0050 and feature report 24 (usage 0086, payload FF 00 FF 01). The application validates the known device ID and report descriptor, then uses the Windows HID API. It does not write arbitrary reports. Experimental devices additionally require an exact descriptor/report match and explicit user approval; see the compatibility guide. It refreshes every 15 seconds while allowed; finite profiles account for the observed hardware grace period. Settings are local in %LOCALAPPDATA%/SurfaceBacklightPit; the optional autostart uses a per-user Startup shortcut. No keyboard content is recorded. The optional Windows energy saver mode listens for GUID_ENERGY_SAVER_STATUS on Windows 11 24H2 (build 26100) and newer, and GUID_POWER_SAVING_STATUS on older Windows. The modern event distinguishes off, standard and high savings; unknown status falls back to the existing profiles. It neither changes Windows energy settings nor uses a new native polling declaration. [Microsoft power setting notifications](https://learn.microsoft.com/en-us/windows/win32/power/power-setting-guids).

The enable command was also independently documented by the [Linux Surface project](https://github.com/linux-surface/kernel/pull/69/files). The Windows implementation here is independent. See Microsoft's [HidD_SetFeature API](https://learn.microsoft.com/en-us/windows-hardware/drivers/ddi/hidsdi/nf-hidsdi-hidd_setfeature).

## Security & verification

The following VirusTotal file-report links were supplied by the developer on 31 December 2026. The SHA-256 identifiers match the 1.2.1 build EXE and original GitHub Actions ZIP. Consult the live reports for current detection results; antivirus scans are not an independent security audit or safety guarantee.

| File | Report |
| --- | --- |
| `SurfaceBacklightPit-1.2.1.exe` | [VirusTotal](https://www.virustotal.com/gui/file/7676d7b7b95bd02e86d0f04de7c3ba965045050d04b5445eb69ecabbad240392) |
| `SurfaceBacklightPit-1.2.1-win-x64.zip` | [VirusTotal](https://www.virustotal.com/gui/file/4635ebe512e1dd223769b24ab6b87d16f1e478d41e97d8d941d45bba8a1281ac) |

SHA-256:

```text
7676d7b7b95bd02e86d0f04de7c3ba965045050d04b5445eb69ecabbad240392  SurfaceBacklightPit-1.2.1.exe
4635ebe512e1dd223769b24ab6b87d16f1e478d41e97d8d941d45bba8a1281ac  SurfaceBacklightPit-1.2.1-win-x64.zip
```

[Original GitHub Actions build](https://github.com/Tim-Gurke/SurfaceBacklightPit/actions/runs/52922035869). The release archive must be the same ZIP, not a rebuilt or repackaged copy. Verify the archive and EXE hashes before running.

## Build from source

Install the .NET 10 SDK on Windows and run:

```powershell
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o publish
```

GitHub Actions builds the portable x64 executable and runs 189 automated checks covering profiles, cover compatibility and report localization. The released archive is the original tested artifact from the test/1.2.1 branch; it is not rebuilt or repackaged. Main CI builds are verification builds, not the published binary.

## Compatibility feedback

Report the Surface generation, Type Cover model, Windows version, USB VID/PID, cover diagnosis and test outcome in an [issue](https://github.com/Tim-Gurke/SurfaceBacklightPit/issues). Please do not include device serial numbers or private information. See the [compatibility matrix and testing guide](docs/compatibility.md). Experimental IDs only become verified after successful physical validation.

MIT License. Independent community project, not affiliated with Microsoft.


[International search terms](docs/search-terms.md) · [Changelog](CHANGELOG.md)
