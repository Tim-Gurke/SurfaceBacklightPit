# SurfaceLightPit

**Keep your Microsoft Surface Type Cover keyboard backlight on longer — or always on.**  
**Surface-Tastaturbeleuchtung dauerhaft einschalten oder Abschaltzeit verlängern.**

SurfaceLightPit is a small, free, open-source Windows tray utility for the Surface keyboard backlight timeout problem. It sends a verified HID keep-alive command, rather than editing the firmware or replacing drivers. This is a workaround for the automatic shutoff, not a modification of the internal firmware timer.

## English

- Separate plugged-in and battery profiles: Windows default, ~30/60/120 seconds, ~5 minutes, or always on.
- Optional Windows startup, tray controls, pause when display is off, and automatic pause on lock/suspend.
- Automatic device detection, a one-shot light test, and English/German interface.
- No telemetry, simulated keypresses, driver installation or firmware changes.
- The utility is disabled by default; enable it after the light test. Closing the window hides it in the tray. Choose Exit to stop it.

**Compatibility:** The HID command was verified in PowerShell on a Surface Pro (2017 / Surface Pro 5) Type Cover, USB VID:PID 045E:09C0. Version 0.1.0 is a prerelease; the full Windows app and other models still need physical testing. Unknown devices are deliberately rejected. Windows x64 build targets current Windows 11; older Windows 10 versions are not yet tested.

### Download and test

In the [Actions tab](https://github.com/Tim-Gurke/SurfaceLightPit/actions), choose the latest successful build and download its Windows x64 artifact. Extract it to a permanent folder and start SurfaceLightPit.exe. Click Test light while the keyboard is dark, then enable and choose your profiles. If access is denied, test manually as administrator; autostart does not elevate automatically. The build is unsigned. Only use artifacts from this repository. Do not ignore security warnings from unrelated downloads.

## Deutsch

Bei Microsoft Surface Pro und Type Cover erlischt die Tastaturbeleuchtung nach kurzer Inaktivität. SurfaceLightPit soll sie länger leuchten lassen oder im Netzbetrieb dauerhaft aktiv halten – ohne Registry-Eingriffe, Firmware-Modifikation oder Treiberwechsel.

- Netz- und Akkubetrieb getrennt einstellbar
- Ungefähre Nachleuchtdauer oder dauerhaft an
- Autostart, Infobereich, Pause bei gesperrtem PC, Standby und optional ausgeschaltetem Display
- Beleuchtungstest und automatische Hardwareerkennung
- Deutsch und Englisch, kostenlos und quelloffen

**Status:** Experimentell, zunächst für das getestete Type Cover am Surface Pro 5 (2017). Die Zeiten sind Näherungswerte, da das Cover nach dem letzten HID-Befehl selbst abschaltet (im Versuch ca. 20 Sekunden). Auch Maus- und Touch-Aktivität zählen zur Windows-Inaktivitätszeit. Die Einstellung der Helligkeit erfolgt weiterhin am Type Cover. Eine manuell deaktivierte Beleuchtung kann beim aktiven Workaround wieder eingeschaltet werden; in diesem Fall die Steuerung pausieren.

## Find this project / Problem descriptions in other languages

- English: Surface Pro keyboard backlight turns off too quickly; Type Cover backlight timeout; keep Surface keyboard light always on.
- Deutsch: Surface Pro Tastaturbeleuchtung geht aus; Type Cover Beleuchtung Zeit einstellen; Tastaturbeleuchtung dauerhaft an.
- Français : rétroéclairage du clavier Surface Pro s'éteint trop vite ; garder le clavier éclairé ; délai d'extinction du Type Cover.
- Español: la retroiluminación del teclado Surface Pro se apaga sola; mantener encendida la luz del teclado; tiempo de espera del Type Cover.
- हिन्दी: Microsoft Surface Pro कीबोर्ड की बैकलाइट जल्दी बंद हो जाती है; Type Cover कीबोर्ड की लाइट हमेशा चालू रखें; बैकलाइट टाइमआउट बदलें।

The application currently offers English and German; the additional phrases describe the same problem for international users, not extra language support.

## Technical details

The tested Microsoft Type Cover exposes a HID collection with usage page FF05, usage 0050 and feature report 24 (usage 0086, payload FF 00 FF 01). The application validates the known device ID and report descriptor, then uses the Windows HID API. It does not write arbitrary reports. It refreshes every 15 seconds while allowed; finite profiles account for the observed hardware grace period. Settings are local in %LOCALAPPDATA%/SurfaceLightPit; the optional autostart uses a per-user Startup shortcut. No keyboard content is recorded.

The enable command was also independently documented by the [Linux Surface project](https://github.com/linux-surface/kernel/pull/69/files). The Windows implementation here is independent. See Microsoft's [HidD_SetFeature API](https://learn.microsoft.com/en-us/windows-hardware/drivers/ddi/hidsdi/nf-hidsdi-hidd_setfeature).

## Build from source

Install the .NET 10 SDK on Windows and run:

```powershell
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o publish
```

GitHub Actions also builds the portable x64 executable on each push to main.

## Help improve compatibility

Report the Surface generation, Type Cover model, Windows version, USB VID/PID and test outcome in an issue. Please do not include device serial numbers or private information. Additional hardware will only be enabled after validation.

MIT License. Independent community project, not affiliated with Microsoft.
