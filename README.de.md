<img src="docs/images/icon.png" width="72" alt="SurfaceBacklightPit keyboard icon" align="right" />

# SurfaceBacklightPit

[English – full English documentation](README.md) · **Deutsch**

**Surface-Tastaturbeleuchtung dauerhaft einschalten oder Abschaltzeit verlängern.**

Kostenloses, quelloffenes Windows-Tool für das Type Cover am Surface Pro. Ein bestätigter HID-Befehl verlängert die Beleuchtung, ohne den internen Timer zu verändern.

[Testversion herunterladen](https://github.com/Tim-Gurke/SurfaceBacklightPit/actions) · [Einrichtung](#einrichtung-portabel-ohne-installation) · [FAQ](#faq)

> Version 1.0.1: privater Diagnose-Build, keine öffentliche Freigabe. Version 1.0.0-rc.1 wurde nach einem Windows-Absturz zurückgezogen; die Ursache ist noch nicht bestätigt.

## Funktionen

- Netzbetrieb (voreingestellt 60 s), Akkubetrieb (30 s) und optionales Profil bei niedrigem Akku (unter 30 %, Windows-Standard). Akkugrenze in 5-Prozent-Schritten wählbar; Netzbetrieb hat Vorrang. Keine Erkennung des Windows-Energiesparmodus in dieser Testversion.
- Windows-Standard, ca. 30 bis 120 Sekunden in 10-Sekunden-Schritten, 5/10 Minuten oder Dauerbeleuchtung.
- Wahlweise Maus und Touch als Auslöser, stoppbarer Lichttest (60 Sekunden), optionaler Autostart und Infobereich.
- Automatische Pause bei Sperre und Standby, optional bei ausgeschaltetem Display.
- Oberfläche: Deutsch, English, Français, Español, हिन्दी.
- Keine Installation, Telemetrie, eigenen Treiber, Firmware-Änderungen oder simulierten Tastendrücke.

Das Symbol ist weiß und zeigt bei aktiver Steuerung oder Lichttest gelbe Strahlen. Es misst nicht den tatsächlichen LED-Zustand.

**Kompatibilität:** HID-Befehl und Anwendung am Surface Pro 5 (2017) mit Type Cover USB VID:PID 045E:09C0 praktisch bestätigt. Der Diagnose-Build 1.0.1 und andere Modelle müssen noch praktisch getestet werden. Unbekannte Geräte werden abgewiesen. Windows x64; Windows 10 bislang nicht getestet.

## Einrichtung (portabel, ohne Installation)

1. Die Windows-x64-ZIP aus dem [letzten erfolgreichen Actions-Build](https://github.com/Tim-Gurke/SurfaceBacklightPit/actions) herunterladen. Eine stabile Version ist noch nicht veröffentlicht.
2. Die ZIP vollständig in einen festen Ordner entpacken, etwa `C:\Tools\SurfaceBacklightPit`.
3. Die SHA-256-Prüfsumme mit `SHA256SUMS.txt` aus dem offiziellen Build abgleichen: in PowerShell `Get-FileHash .\SurfaceBacklightPit.exe -Algorithm SHA256` ausführen. Die Datei mit dem Virenschutz prüfen. Eine übereinstimmende Prüfsumme bestätigt die Integrität, nicht die Unbedenklichkeit.
4. EXE normal starten. Microsoft Defender SmartScreen kann bei einer unbekannten Anwendung folgende Warnung anzeigen. Nur fortfahren, wenn Quelle und Datei überprüft sind, du ihnen vertraust und der Virenschutz keine Bedrohung meldet. Schadsoftwaremeldungen oder Administratorrichtlinien nicht umgehen.

<img src="docs/images/smartscreen-1.webp" width="480" alt="SmartScreen: Weitere Informationen" />

Über **Weitere Informationen** werden Dateiname und Herausgeber angezeigt.

Bei einem geprüften, vertrauenswürdigen Download bietet der Dialog gegebenenfalls **Trotzdem ausführen** an. Das startet das portable Programm, es installiert nichts. Falls die Meldung keine normale Fortsetzung zulässt, abbrechen und den Schutz nicht deaktivieren. [Microsoft erklärt SmartScreen hier](https://learn.microsoft.com/de-de/windows/apps/package-and-deploy/smartscreen-reputation).

5. Zunächst Oberfläche und Sprachen testen. Die Diagnoseversion startet mit deaktivierter Steuerung und ohne automatische HID-Gerätesuche. Lichttest erst nach Freigabe des Hardwaretests starten.
6. Nach erfolgreichem Oberflächentest und Freigabe des Hardwaretests zunächst Gerät suchen. Danach Lichttest oder Steuerung aktivieren. Autostart während der Diagnose ausgeschaltet lassen. Das Niedrigakku-Profil gilt nur im Akkubetrieb. Windows-Standard sendet keine Verlängerungsbefehle.

## FAQ

**Muss SurfaceBacklightPit installiert werden?**  
Nein. Die Windows-x64-ZIP aus dem [letzten erfolgreichen GitHub-Actions-Build](https://github.com/Tim-Gurke/SurfaceBacklightPit/actions) vollständig in einen festen Ordner entpacken, beispielsweise `C:\Tools\SurfaceBacklightPit\`. Danach `SurfaceBacklightPit.exe` starten. Ein Installer oder eine separate .NET-Installation sind nicht erforderlich; die Laufzeitumgebung ist enthalten. Die EXE vor dem Start mit einem Virenscanner prüfen.

**Benötige ich Administratorrechte?**  
Zunächst normal starten. Bei verweigertem HID-Zugriff (Win32-Fehler 5) das Programm über das Infobereich-Menü beenden und testweise als Administrator starten. Der Autostart erhöht die Rechte nicht automatisch. Der Zugriff ohne Administratorrechte ist noch nicht auf allen Systemen bestätigt.

**Wie aktiviere und beende ich die Beleuchtungssteuerung?**  
Bei dunkler Tastatur zunächst Lichttest starten anklicken. Mit derselben Schaltfläche beenden oder nach 60 Sekunden automatisch beenden lassen. Danach die Beleuchtungssteuerung aktivieren und Netz-, Akku- und Niedrigakku-Profil einstellen. Das X schließt nur das Fenster; das Programm bleibt im Infobereich aktiv. Über Pausieren werden keine weiteren Befehle gesendet, über Beenden wird das Programm vollständig geschlossen. Danach greift die normale Abschaltzeit des Type Covers wieder.

**Startet das Programm automatisch mit Windows?**  
Nur wenn Mit Windows starten aktiviert wird. Diese Diagnoseversion startet dennoch immer mit deaktivierter Lichtsteuerung. Das Programm legt eine Verknüpfung im persönlichen Windows-Autostartordner an, ohne einen Dienst oder Registry-Autostart-Eintrag zu erstellen. Die EXE sollte deshalb an ihrem festen Speicherort bleiben. Nach einem Umzug Autostart am neuen Speicherort aus- und wieder einschalten.

**Wo werden meine Einstellungen gespeichert?**  
Lokal unter `%LOCALAPPDATA%\SurfaceBacklightPit\settings.json`. Im Programm sind weder Cloudkonto noch Telemetrie oder Internetverbindungen implementiert. Es wird nur die Dauer der Inaktivität abgefragt. Im optionalen Tastaturmodus werden ausschließlich Raw-Input-Header ausgewertet, um den letzten Tastaturzeitpunkt zu bestimmen. Keine Tastencodes oder Texte werden ausgelesen.

**Wie aktualisiere oder deinstalliere ich SurfaceBacklightPit?**  
Für Updates die laufende Anwendung vollständig beenden und die alte EXE am selben Ort durch die neue ersetzen. Die Einstellungen bleiben bei künftigen Versionen unter dem neuen Namen erhalten. Alte SurfaceLightPit-Einstellungen werden nicht übernommen; eine alte Autostart-Verknüpfung gegebenenfalls manuell entfernen. Zur Deinstallation Autostart deaktivieren, über den Infobereich beenden und den Programmordner löschen. Optional auch `%LOCALAPPDATA%\SurfaceBacklightPit\` löschen. Falls Autostart versehentlich aktiv geblieben ist: `shell:startup` über Windows+R öffnen und die SurfaceBacklightPit-Verknüpfung entfernen.

**Ist das Programm sicher und unabhängig geprüft?**  
Der Quellcode enthält keine Firmware-Updates, eigenen Treiber, Tastaturaufzeichnung oder beabsichtigten Netzwerkverbindungen. Die EXE ist noch nicht signiert und eine unabhängige Sicherheitsprüfung steht aus. Eine Virenprüfung wird empfohlen. Meldungen des Virenschutzes nicht einfach übergehen, sondern zunächst untersuchen.

**Wird die eigentliche Abschaltzeit der Tastatur geändert?**  
Nein. Der bestätigte HID-Befehl hält die Beleuchtung aktiv; der interne Timer bleibt unverändert. Die Zeitwerte sind ungefähr. Dauerbeleuchtung kann den Akku zusätzlich belasten. Die vorhandenen Helligkeitstasten bleiben nutzbar.

**Aktiviert auch die Maus die Beleuchtung?**
Wenn Maus und Touch aktiviert sind, ja – auch eine Bluetooth-Maus. Ohne Haken verlängert nur eine physische Tastatureingabe die Leuchtdauer. Das eigene Touchpad des Type Covers kann die Beleuchtung weiterhin nativ aktivieren.

## Technische Details

Das getestete Type Cover stellt eine HID-Collection mit Usage Page FF05, Usage 0050 und Feature Report 24 (Usage 0086, Nutzdaten FF 00 FF 01) bereit. Die Anwendung prüft Geräte-ID und Report-Descriptor und sendet ausschließlich den bekannten Befehl über die Windows-HID-API. Sie erneuert die Beleuchtung bei Bedarf alle 15 Sekunden; die Dauer berücksichtigt die beobachtete hardwareseitige Nachleuchtzeit von etwa 20 Sekunden. Einstellungen werden lokal gespeichert, optionaler Autostart erfolgt über eine persönliche Verknüpfung. Es werden keine Tasteninhalte erfasst.

Der Befehl ist auch im [Linux-Surface-Projekt](https://github.com/linux-surface/kernel/pull/69/files) dokumentiert. Die Windows-Implementierung ist eigenständig. [Microsoft HID-API](https://learn.microsoft.com/en-us/windows-hardware/drivers/ddi/hidsdi/nf-hidsdi-hidd_setfeature).

## Selbst kompilieren

.NET 10 SDK unter Windows installieren und ausführen:

```powershell
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o publish
```

GitHub Actions erstellt bei jedem Push auf main eine portable x64-EXE.

## Kompatibilität verbessern

Bitte Surface-Generation, Type-Cover-Modell, Windows-Version, USB VID/PID und Testergebnis als Issue melden. Keine Seriennummern oder privaten Daten angeben. Weitere Modelle werden erst nach Überprüfung freigeschaltet.

MIT-Lizenz. Unabhängiges Community-Projekt, nicht mit Microsoft verbunden.

[Änderungsverlauf](CHANGELOG.md) · [Internationale Suchbegriffe](docs/search-terms.md)
