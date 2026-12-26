<img src="docs/images/icon.png" width="72" alt="SurfaceBacklightPit keyboard icon" align="right" />

# SurfaceBacklightPit

[English – full English documentation](README.md) · **Deutsch**

**Surface-Tastaturbeleuchtung dauerhaft einschalten oder Abschaltzeit verlängern.**

Kostenloses, quelloffenes Windows-Tool für das Type Cover am Surface Pro. Ein bestätigter HID-Befehl verlängert die Beleuchtung, ohne den internen Timer zu verändern.

[Testversion herunterladen](https://github.com/Tim-Gurke/SurfaceBacklightPit/actions) · [Einrichtung](#einrichtung-portabel-ohne-installation) · [FAQ](#faq)

> Version 1.1.0: Kandidat für die erste stabile Veröffentlichung; öffentliche Freigabe und Scannergebnisse stehen noch aus. Version 1.0.0-rc.1 wurde nach einem Windows-Absturz zurückgezogen; die Ursache ist noch nicht bestätigt.

## Funktionen

- Netzbetrieb (voreingestellt 60 s), Akkubetrieb (30 s) und optionales Profil bei niedrigem Akku (bei oder unter 30 %, Windows-Standard). Akkugrenze einschließlich des gewählten Prozentwertes in 5-Prozent-Schritten wählbar; Netzbetrieb hat Vorrang vor der Akkugrenze. Der Windows-Energiesparmodus ist zusätzlich unabhängig zuschaltbar und hat bei gemeldetem aktivem Zustand Vorrang, auch im Netzbetrieb. Voreinstellung: Windows-Standard. Die Oberfläche zeigt Profil, Leuchtdauer und Windows-Energiesparstatus an. Bei unbekanntem Status gelten die bisherigen Netz-, Akku- und Niedrigakku-Profile.
- Windows-Standard, ca. 30 bis 120 Sekunden in 10-Sekunden-Schritten, 5/10 Minuten oder Dauerbeleuchtung.
- Wahlweise Maus und Touch als Auslöser, stoppbarer Lichttest (60 Sekunden), optionaler Autostart und Infobereich.
- Automatische Pause bei Sperre und Standby, optional bei ausgeschaltetem Display.
- Oberfläche: Deutsch, English, Français, Español, हिन्दी.
- Darstellung: Systemdarstellung (voreingestellt), Hell oder Dunkel. Unter Windows 11 wird die Wahl nach vollständigem Beenden und erneutem Start der App wirksam. Windows-Kontrastdesigns haben Vorrang.
- Keine Installation, Telemetrie, eigenen Treiber, Firmware-Änderungen oder simulierten Tastendrücke.

Das Symbol ist weiß und zeigt bei aktiver Steuerung oder Lichttest gelbe Strahlen. Es misst nicht den tatsächlichen LED-Zustand.

**Kompatibilität:** HID-Befehl und Anwendung am Surface Pro 5 (2017) mit Type Cover USB VID:PID 045E:09C0 praktisch bestätigt. HID-Steuerung, sämtliche Energieprofile einschließlich Windows-Energiesparmodus, inklusive Akkugrenze und Wechsel zum Netzbetrieb, Einstellungswiederherstellung, Autostart sowie Darstellung wurden bis einschließlich 1.0.4 am Surface des Entwicklers bestätigt. 1.1.0 übernimmt diese Funktionen unverändert. Andere Modelle müssen noch praktisch getestet werden. Unbekannte Geräte werden abgewiesen. Windows x64; Windows 10 bislang nicht getestet.

## Einrichtung (portabel, ohne Installation)

1. Die Windows-x64-ZIP aus dem [letzten erfolgreichen Actions-Build](https://github.com/Tim-Gurke/SurfaceBacklightPit/actions) herunterladen. Eine stabile Version ist noch nicht veröffentlicht.
2. Die ZIP vollständig in einen festen Ordner entpacken, etwa `C:\Tools\SurfaceBacklightPit`.
3. Die SHA-256-Prüfsumme mit `SHA256SUMS.txt` aus dem offiziellen Build abgleichen: in PowerShell `Get-FileHash .\SurfaceBacklightPit-1.1.0.exe -Algorithm SHA256` ausführen. Die Datei mit dem Virenschutz prüfen. Eine übereinstimmende Prüfsumme bestätigt die Integrität, nicht die Unbedenklichkeit.
4. EXE normal starten. Microsoft Defender SmartScreen kann bei einer unbekannten Anwendung folgende Warnung anzeigen. Nur fortfahren, wenn Quelle und Datei überprüft sind, du ihnen vertraust und der Virenschutz keine Bedrohung meldet. Schadsoftwaremeldungen oder Administratorrichtlinien nicht umgehen.

<img src="docs/images/smartscreen-1.webp" width="480" alt="SmartScreen: Weitere Informationen" />

Über **Weitere Informationen** werden Dateiname und Herausgeber angezeigt.

Bei einem geprüften, vertrauenswürdigen Download bietet der Dialog gegebenenfalls **Trotzdem ausführen** an. Das startet das portable Programm, es installiert nichts. Falls die Meldung keine normale Fortsetzung zulässt, abbrechen und den Schutz nicht deaktivieren. [Microsoft erklärt SmartScreen hier](https://learn.microsoft.com/de-de/windows/apps/package-and-deploy/smartscreen-reputation).

5. Vor dem ersten Test die alte Version vollständig beenden und deren Autostart vorher deaktivieren. Gespeicherte Einstellungen einschließlich der Lichtsteuerung werden übernommen; bei einer Ersteinrichtung ist die Steuerung aus. Für einen reinen Oberflächentest die Steuerung vor dem Beenden der alten Version deaktivieren.
6. Gerät suchen und Lichttest durchführen. Steuerung aktivieren, Akkugrenze testen und anschließend den Windows-Energiesparmodus separat in den Windows-Einstellungen oder Schnelleinstellungen umschalten. Aktives Profil und Status prüfen, erst danach Autostart einschalten. Windows-Standard sendet keine Verlängerungsbefehle.

## Symbol dauerhaft im Infobereich anzeigen

<img src="docs/images/tray.webp" width="290" alt="SurfaceBacklightPit-Tastatursymbol mit gelben Strahlen im Windows-11-Infobereich" />

Den Pfeil nach oben im Infobereich anklicken und das Tastatursymbol per Maus zu den sichtbaren Symbolen neben der Uhr ziehen. Alternativ: Einstellungen → Personalisierung → Taskleiste → Andere Taskleistensymbole (bzw. Symbole in der Taskleistenecke, je nach Windows-Version) und SurfaceBacklightPit einschalten. Das Programm muss dafür laufen. Das Bild zeigt das unveränderte Symbol; ein aktuelles Programmfenster-Bild folgt nach Überprüfung des Release-Kandidaten.

## FAQ

**Muss SurfaceBacklightPit installiert werden?**  
Nein. Die Windows-x64-ZIP aus dem [letzten erfolgreichen GitHub-Actions-Build](https://github.com/Tim-Gurke/SurfaceBacklightPit/actions) vollständig in einen festen Ordner entpacken, beispielsweise `C:\Tools\SurfaceBacklightPit\`. Danach `SurfaceBacklightPit-1.1.0.exe` starten. Ein Installer oder eine separate .NET-Installation sind nicht erforderlich; die Laufzeitumgebung ist enthalten. Die EXE vor dem Start mit einem Virenscanner prüfen.

**Benötige ich Administratorrechte?**  
Zunächst normal starten. Bei verweigertem HID-Zugriff (Win32-Fehler 5) das Programm über das Infobereich-Menü beenden und testweise als Administrator starten. Der Autostart erhöht die Rechte nicht automatisch. Der Zugriff ohne Administratorrechte ist noch nicht auf allen Systemen bestätigt.

**Wie aktiviere und beende ich die Beleuchtungssteuerung?**  
Bei dunkler Tastatur zunächst Lichttest starten anklicken. Mit derselben Schaltfläche beenden oder nach 60 Sekunden automatisch beenden lassen. Danach die Beleuchtungssteuerung aktivieren und Netz-, Akku- und Niedrigakku-Profil einstellen. Das X schließt nur das Fenster; das Programm bleibt im Infobereich aktiv. Über Pausieren werden keine weiteren Befehle gesendet, über Beenden wird das Programm vollständig geschlossen. Danach greift die normale Abschaltzeit des Type Covers wieder.

**Startet das Programm automatisch mit Windows?**  
Nur wenn Mit Windows starten aktiviert wird. Die gespeicherte Lichtsteuerung und alle Profile werden wiederhergestellt. Beim Anmelden startet die App im Infobereich und wartet fünf Sekunden vor automatischen Lichtbefehlen. Das Programm legt eine Verknüpfung im persönlichen Windows-Autostartordner an, ohne einen Dienst oder Registry-Autostart-Eintrag zu erstellen. Die EXE sollte deshalb an ihrem festen Speicherort bleiben. Vor einem Umzug oder Update mit neuer EXE-Datei den Autostart in der alten Version deaktivieren und anschließend in der neuen Version wieder einschalten.

Der Autostart-Eintrag erscheint auch im Task-Manager → Autostart von Apps. Das Bild dokumentiert den in 1.0.2 bestätigten Autostart; die EXE enthält den Entwicklernamen Tim-Gurke in den Dateieigenschaften.

<img src="docs/images/autostart.webp" width="640" alt="SurfaceBacklightPit im Windows-11-Task-Manager unter Autostart von Apps aktiviert" />

**Wie ändere ich Hell- und Dunkelmodus?**  
Unter Darstellung Systemdarstellung, Hell oder Dunkel auswählen. Die App über das Infobereich-Menü beenden und die EXE erneut öffnen (kein Windows-Neustart nötig). Bei Systemdarstellung wird der Windows-App-Farbmodus beim Programmstart übernommen; ändert sich Windows während der Laufzeit, die App erneut öffnen. Auf älteren Windows-Versionen oder bei aktivem Kontrastdesign bleiben die nativen barrierearmen Farben erhalten.

**Wo werden meine Einstellungen gespeichert?**  
Lokal unter `%LOCALAPPDATA%\SurfaceBacklightPit\settings.json`. Im Programm sind weder Cloudkonto noch Telemetrie oder Internetverbindungen implementiert. Es wird nur die Dauer der Inaktivität abgefragt. Im optionalen Tastaturmodus werden ausschließlich Raw-Input-Header ausgewertet, um den letzten Tastaturzeitpunkt zu bestimmen. Keine Tastencodes oder Texte werden ausgelesen.

**Wie aktualisiere oder deinstalliere ich SurfaceBacklightPit?**  
Für Updates den Autostart in der alten Version deaktivieren, die Anwendung vollständig beenden und die neue versionierte EXE im festen Programmordner ablegen. Autostart in der neuen Version gegebenenfalls wieder einschalten. Die Einstellungen bleiben bei künftigen Versionen unter dem neuen Namen erhalten. Alte SurfaceLightPit-Einstellungen werden nicht übernommen; eine alte Autostart-Verknüpfung gegebenenfalls manuell entfernen. Zur Deinstallation Autostart deaktivieren, über den Infobereich beenden und den Programmordner löschen. Optional auch `%LOCALAPPDATA%\SurfaceBacklightPit\` löschen. Falls Autostart versehentlich aktiv geblieben ist: `shell:startup` über Windows+R öffnen und die SurfaceBacklightPit-Verknüpfung entfernen.

**Ist das Programm sicher und unabhängig geprüft?**  
Der Quellcode enthält keine Firmware-Updates, eigenen Treiber, Tastaturaufzeichnung oder beabsichtigten Netzwerkverbindungen. Die EXE enthält Entwicklermetadaten (Tim-Gurke), ist noch nicht digital signiert; eine unabhängige Sicherheitsprüfung steht aus. Die Dateimetadaten ersetzen keine verifizierte Herausgebersignatur. SmartScreen kann weiterhin „Unbekannter Herausgeber“ anzeigen. Eine Virenprüfung wird empfohlen. Meldungen des Virenschutzes nicht einfach übergehen, sondern zunächst untersuchen.

**Wird die eigentliche Abschaltzeit der Tastatur geändert?**  
Nein. Der bestätigte HID-Befehl hält die Beleuchtung aktiv; der interne Timer bleibt unverändert. Die Zeitwerte sind ungefähr. Dauerbeleuchtung kann den Akku zusätzlich belasten. Die vorhandenen Helligkeitstasten bleiben nutzbar.

**Aktiviert auch die Maus die Beleuchtung?**
Wenn Maus und Touch aktiviert sind, ja – auch eine Bluetooth-Maus. Ohne Haken verlängert nur eine physische Tastatureingabe die Leuchtdauer. Das eigene Touchpad des Type Covers kann die Beleuchtung weiterhin nativ aktivieren.

## Technische Details

Das getestete Type Cover stellt eine HID-Collection mit Usage Page FF05, Usage 0050 und Feature Report 24 (Usage 0086, Nutzdaten FF 00 FF 01) bereit. Die Anwendung prüft Geräte-ID und Report-Descriptor und sendet ausschließlich den bekannten Befehl über die Windows-HID-API. Sie erneuert die Beleuchtung bei Bedarf alle 15 Sekunden; die Dauer berücksichtigt die beobachtete hardwareseitige Nachleuchtzeit von etwa 20 Sekunden. Einstellungen werden lokal gespeichert, optionaler Autostart erfolgt über eine persönliche Verknüpfung. Es werden keine Tasteninhalte erfasst. Der optionale Windows-Energiesparmodus nutzt ab Windows 11 24H2 (Build 26100) GUID_ENERGY_SAVER_STATUS und bei älteren Windows-Versionen GUID_POWER_SAVING_STATUS. Die neue Benachrichtigung unterscheidet deaktiviert, Standard- und hohe Energieeinsparung. Bei unbekanntem Status greifen die bisherigen Profile. Er ändert keine Windows-Energieeinstellungen und verwendet keine neue direkte native Statusabfrage. [Microsoft-Energiebenachrichtigungen](https://learn.microsoft.com/de-de/windows/win32/power/power-setting-guids).

Der Befehl ist auch im [Linux-Surface-Projekt](https://github.com/linux-surface/kernel/pull/69/files) dokumentiert. Die Windows-Implementierung ist eigenständig. [Microsoft HID-API](https://learn.microsoft.com/en-us/windows-hardware/drivers/ddi/hidsdi/nf-hidsdi-hidd_setfeature).

## Sicherheit und Überprüfung

Die finale ZIP und EXE werden vor der öffentlichen Freigabe überprüft. Die SHA-256-Prüfsumme der EXE steht in `SHA256SUMS.txt`. Scannergebnis-Links, ZIP-Prüfsumme und Prüfdatum werden nach der Überprüfung ergänzt. Die veröffentlichten Dateien müssen den geprüften Prüfsummen entsprechen. Ein unauffälliges Scannergebnis ist keine Sicherheitsgarantie.

## Selbst kompilieren

.NET 10 SDK unter Windows installieren und ausführen:

```powershell
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o publish
```

GitHub Actions erstellt die portable x64-EXE und prüft die Profilprioritäten. Der finale Release-Kandidat 1.1.0 wird auf dem Branch release/1.1.0 gebaut. Nach der Sicherheitsüberprüfung wird genau das geprüfte Archiv als GitHub-Release angehängt, ohne erneuten Build.

## Kompatibilität verbessern

Bitte Surface-Generation, Type-Cover-Modell, Windows-Version, USB VID/PID und Testergebnis als Issue melden. Keine Seriennummern oder privaten Daten angeben. Weitere Modelle werden erst nach Überprüfung freigeschaltet.

MIT-Lizenz. Unabhängiges Community-Projekt, nicht mit Microsoft verbunden.

[Änderungsverlauf](CHANGELOG.md) · [Internationale Suchbegriffe](docs/search-terms.md)
