# SurfaceLightPit

**Language / Sprache:** [English](#english) · [Deutsch – vollständige Beschreibung](#deutsch) · [FAQ auf Deutsch](#faq--häufig-gestellte-fragen)

**Keep your Microsoft Surface Type Cover keyboard backlight on longer — or always on.**  
**Surface-Tastaturbeleuchtung dauerhaft einschalten oder Abschaltzeit verlängern.**

SurfaceLightPit is a small, free, open-source Windows tray utility for the Surface keyboard backlight timeout problem. It sends a verified HID keep-alive command, rather than editing the firmware or replacing drivers. This is a workaround for the automatic shutoff, not a modification of the internal firmware timer.

## English

- Separate plugged-in and battery profiles: Windows default, ~30–120 seconds in 10-second steps, ~5/10 minutes, or always on.
- Optional Windows startup, tray controls, pause when display is off, and automatic pause on lock/suspend.
- Automatic device detection, a toggleable 60-second light test, and English/German interface.
- No telemetry, simulated keypresses, driver installation or firmware changes.
- The utility is disabled by default; enable it after the light test. Closing the window hides it in the tray. Choose Exit to stop it.

**Compatibility:** The HID command was verified in PowerShell on a Surface Pro (2017 / Surface Pro 5) Type Cover, USB VID:PID 045E:09C0. Version 0.1.2 is a prerelease; the full Windows app and other models still need physical testing. Unknown devices are deliberately rejected. Windows x64 build targets current Windows 11; older Windows 10 versions are not yet tested.

### Download and test

In the [Actions tab](https://github.com/Tim-Gurke/SurfaceLightPit/actions), choose the latest successful build and download its Windows x64 artifact. Extract it to a permanent folder and start SurfaceLightPit.exe. Click Test light while the keyboard is dark, then enable and choose your profiles. If access is denied, test manually as administrator; autostart does not elevate automatically. The build is unsigned. Only use artifacts from this repository. Do not ignore security warnings from unrelated downloads.

## Deutsch

Bei Microsoft Surface Pro und Type Cover erlischt die Tastaturbeleuchtung nach kurzer Inaktivität. SurfaceLightPit soll sie länger leuchten lassen oder im Netzbetrieb dauerhaft aktiv halten – ohne Registry-Eingriffe, Firmware-Modifikation oder Treiberwechsel.

- Netz- und Akkubetrieb getrennt einstellbar
- 30 bis 120 Sekunden in 10-Sekunden-Schritten, 5/10 Minuten oder Dauerbeleuchtung
- Maus und Touch optional als Auslöser, Lichttest start- und stoppbar
- Ungefähre Nachleuchtdauer oder dauerhaft an
- Autostart, Infobereich, Pause bei gesperrtem PC, Standby und optional ausgeschaltetem Display
- Beleuchtungstest und automatische Hardwareerkennung
- Deutsch und Englisch, kostenlos und quelloffen

**Status:** Experimentell, zunächst für das getestete Type Cover am Surface Pro 5 (2017). Die Zeiten sind Näherungswerte, da das Cover nach dem letzten HID-Befehl selbst abschaltet (im Versuch ca. 20 Sekunden). Optional zählen Maus und Touch zur Aktivität; bei deaktivierter Option werden für die Verlängerung nur physische Tastaturereignisse berücksichtigt. Die Einstellung der Helligkeit erfolgt weiterhin am Type Cover. Eine manuell deaktivierte Beleuchtung kann beim aktiven Workaround wieder eingeschaltet werden; in diesem Fall die Steuerung pausieren.

## FAQ – Frequently asked questions

**Do I need to install SurfaceLightPit?**  
No. Download the Windows x64 ZIP from the [latest successful GitHub Actions build](https://github.com/Tim-Gurke/SurfaceLightPit/actions), extract it completely to a permanent folder such as `C:\Tools\SurfaceLightPit\`, and launch `SurfaceLightPit.exe`. No installer and no separate .NET runtime installation are required; the runtime is bundled. Scan the executable with your antivirus before running it.

**Do I need administrator rights?**  
Try launching normally first. If the HID access is denied (Win32 error 5), close the program via the tray menu and test once using Run as administrator. Automatic startup does not elevate privileges. Whether standard-user access works on every system has not yet been verified.

**How do I enable or stop it?**  
Click Start light test when the backlight is dark. Stop it with the same button, or it ends automatically after 60 seconds. Then enable backlight control and set the plugged-in and battery profiles. The window's X button hides it in the tray. Choose Pause to stop sending commands, or Exit to quit completely. The keyboard then returns to its normal timeout; the light need not go out immediately.

**Does it start automatically with Windows?**  
Only if you enable Start with Windows. A shortcut is created in the current user's Startup folder; no service or registry startup entry is created. Keep the executable at the same path. If you move it, disable and re-enable autostart from the new location.

**Where are my settings stored?**  
Locally in `%LOCALAPPDATA%\SurfaceLightPit\settings.json`. The app has no cloud account, telemetry or network access implemented. It measures session idle time or, in optional keyboard-only mode, receives only raw input headers to note keyboard activity timestamps. It does not retrieve key codes, typed keys or text.

**How do I update or uninstall it?**  
For updates, exit the running program and replace the old EXE with the new one at the same path. Settings remain. To uninstall, disable autostart, exit via the tray, delete the extracted program folder and optionally delete `%LOCALAPPDATA%\SurfaceLightPit\` to remove settings. If autostart was left enabled, remove the SurfaceLightPit shortcut from the folder opened by `shell:startup`.

**Is it safe, and has it been independently audited?**  
The source contains no firmware flashing, custom drivers, key logging or intentional network connections. The build is unsigned and has not yet received an independent security audit. An antivirus scan is recommended. Do not bypass an antivirus detection; report it and investigate first.

**Does it change the real keyboard timeout?**  
No. The verified HID command refreshes the backlight; the hardware's own timeout remains intact. Finite times are approximate. Always-on operation can increase battery use. The original brightness keys remain in use.

## FAQ – Häufig gestellte Fragen

**Muss SurfaceLightPit installiert werden?**  
Nein. Die Windows-x64-ZIP aus dem [letzten erfolgreichen GitHub-Actions-Build](https://github.com/Tim-Gurke/SurfaceLightPit/actions) vollständig in einen festen Ordner entpacken, beispielsweise `C:\Tools\SurfaceLightPit\`. Danach `SurfaceLightPit.exe` starten. Ein Installer oder eine separate .NET-Installation sind nicht erforderlich; die Laufzeitumgebung ist enthalten. Die EXE vor dem Start mit einem Virenscanner prüfen.

**Benötige ich Administratorrechte?**  
Zunächst normal starten. Bei verweigertem HID-Zugriff (Win32-Fehler 5) das Programm über das Infobereich-Menü beenden und testweise als Administrator starten. Der Autostart erhöht die Rechte nicht automatisch. Der Zugriff ohne Administratorrechte ist noch nicht auf allen Systemen bestätigt.

**Wie aktiviere und beende ich die Beleuchtungssteuerung?**  
Bei dunkler Tastatur zunächst Lichttest starten anklicken. Mit derselben Schaltfläche beenden oder nach 60 Sekunden automatisch beenden lassen. Danach die Beleuchtungssteuerung aktivieren und Netz- sowie Akkuprofil einstellen. Das X schließt nur das Fenster; das Programm bleibt im Infobereich aktiv. Über Pausieren werden keine weiteren Befehle gesendet, über Beenden wird das Programm vollständig geschlossen. Danach greift die normale Abschaltzeit des Type Covers wieder.

**Startet das Programm automatisch mit Windows?**  
Nur wenn Mit Windows starten aktiviert wird. Das Programm legt eine Verknüpfung im persönlichen Windows-Autostartordner an, ohne einen Dienst oder Registry-Autostart-Eintrag zu erstellen. Die EXE sollte deshalb an ihrem festen Speicherort bleiben. Nach einem Umzug Autostart am neuen Speicherort aus- und wieder einschalten.

**Wo werden meine Einstellungen gespeichert?**  
Lokal unter `%LOCALAPPDATA%\SurfaceLightPit\settings.json`. Im Programm sind weder Cloudkonto noch Telemetrie oder Internetverbindungen implementiert. Es wird nur die Dauer der Inaktivität abgefragt. Im optionalen Tastaturmodus werden ausschließlich Raw-Input-Header ausgewertet, um den letzten Tastaturzeitpunkt zu bestimmen. Keine Tastencodes oder Texte werden ausgelesen.

**Wie aktualisiere oder deinstalliere ich SurfaceLightPit?**  
Für Updates die laufende Anwendung vollständig beenden und die alte EXE am selben Ort durch die neue ersetzen. Die Einstellungen bleiben erhalten. Zur Deinstallation Autostart deaktivieren, über den Infobereich beenden und den Programmordner löschen. Optional auch `%LOCALAPPDATA%\SurfaceLightPit\` löschen. Falls Autostart versehentlich aktiv geblieben ist: `shell:startup` über Windows+R öffnen und die SurfaceLightPit-Verknüpfung entfernen.

**Ist das Programm sicher und unabhängig geprüft?**  
Der Quellcode enthält keine Firmware-Updates, eigenen Treiber, Tastaturaufzeichnung oder beabsichtigten Netzwerkverbindungen. Die EXE ist noch nicht signiert und eine unabhängige Sicherheitsprüfung steht aus. Eine Virenprüfung wird empfohlen. Meldungen des Virenschutzes nicht einfach übergehen, sondern zunächst untersuchen.

**Wird die eigentliche Abschaltzeit der Tastatur geändert?**  
Nein. Der bestätigte HID-Befehl hält die Beleuchtung aktiv; der interne Timer bleibt unverändert. Die Zeitwerte sind ungefähr. Dauerbeleuchtung kann den Akku zusätzlich belasten. Die vorhandenen Helligkeitstasten bleiben nutzbar.

## Find this project / Problem descriptions in other languages

- English: Surface Pro keyboard backlight turns off too quickly; Type Cover backlight timeout; keep Surface keyboard light always on.
- Deutsch: Surface Pro Tastaturbeleuchtung geht aus; Type Cover Beleuchtung Zeit einstellen; Tastaturbeleuchtung dauerhaft an.
- Français : rétroéclairage du clavier Surface Pro s'éteint trop vite ; garder le clavier éclairé ; délai d'extinction du Type Cover.
- Español: la retroiluminación del teclado Surface Pro se apaga sola; mantener encendida la luz del teclado; tiempo de espera del Type Cover.
- हिन्दी: Microsoft Surface Pro कीबोर्ड की बैकलाइट जल्दी बंद हो जाती है; Type Cover कीबोर्ड की लाइट हमेशा चालू रखें; बैकलाइट टाइमआउट बदलें।

The application currently offers English and German; the additional phrases describe the same problem for international users, not extra language support.

## Input activity / Aktivität

The default setting includes mouse and touch (including Bluetooth mice). Turn it off to extend the light based on physical keyboard activity only. The Type Cover itself may still wake the light from its touchpad; this app does not disable native firmware behavior. The white/yellow tray icon indicates whether software control or a light test is active in the current power profile, not whether the physical LED is actually lit. If you disable control, the normal hardware behavior returns after its own timeout. The light test temporarily holds the light on for up to 60 seconds; stopping it returns to the selected profile, without sending a command that would disable native lighting.

Standardmäßig können auch Maus und Touch (einschließlich Bluetooth-Maus) das Licht auslösen. Ohne Haken verlängert nur eine physische Tastatureingabe die Leuchtdauer. Das Type Cover kann durch sein eigenes Touchpad weiterhin nativ aufleuchten. Das weiß-gelbe Symbol zeigt die aktive Softwaresteuerung bzw. den Lichttest an, nicht den gemessenen Zustand der LEDs. Bei deaktivierter Steuerung greift wieder der normale Hardware-Timer. Der Lichttest hält das Licht bis zu 60 Sekunden aktiv; beim Beenden gilt wieder das ausgewählte Profil (kein erzwungenes Abschalten der nativen Beleuchtung).

## Technical details

The tested Microsoft Type Cover exposes a HID collection with usage page FF05, usage 0050 and feature report 24 (usage 0086, payload FF 00 FF 01). The application validates the known device ID and report descriptor, then uses the Windows HID API. It does not write arbitrary reports. It refreshes every 15 seconds while allowed; finite profiles account for the observed hardware grace period. Settings are local in %LOCALAPPDATA%/SurfaceLightPit; the optional autostart uses a per-user Startup shortcut. No keyboard content is recorded.

The enable command was also independently documented by the [Linux Surface project](https://github.com/linux-surface/kernel/pull/69/files). The Windows implementation here is independent. See Microsoft's [HidD_SetFeature API](https://learn.microsoft.com/en-us/windows-hardware/drivers/ddi/hidsdi/nf-hidsdi-hidd_setfeature).

## Changelog / Änderungen

- 0.1.2: More timeout choices, optional mouse/touch activity, start/stop light test, monochrome stateful tray icon, German navigation. Physical verification pending.
- 0.1.1: HID descriptor detection now matches the tested feature fields; detailed mismatch diagnostics, custom backlit-keyboard icon, and DPI-aware window sizing. Physical verification pending.
- 0.1.0: Initial portable test version.

## Build from source

Install the .NET 10 SDK on Windows and run:

```powershell
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o publish
```

GitHub Actions also builds the portable x64 executable on each push to main.

## Help improve compatibility

Report the Surface generation, Type Cover model, Windows version, USB VID/PID and test outcome in an issue. Please do not include device serial numbers or private information. Additional hardware will only be enabled after validation.

MIT License. Independent community project, not affiliated with Microsoft.
