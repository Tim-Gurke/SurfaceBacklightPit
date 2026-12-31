<img src="docs/images/icon.png" width="72" alt="SurfaceBacklightPit keyboard icon" align="right" />

# SurfaceBacklightPit

[English – full English documentation](README.md) · **Deutsch**

**Surface-Tastaturbeleuchtung dauerhaft einschalten oder Abschaltzeit verlängern.**

Kostenloses, quelloffenes Windows-Tool für das Type Cover am Surface Pro. Ein bestätigter HID-Befehl verlängert die Beleuchtung, ohne den internen Timer zu verändern.

[Downloads / Releases](https://github.com/Tim-Gurke/SurfaceBacklightPit/releases) · [Einrichtung](#einrichtung-portabel-ohne-installation) · [Taskleistensymbol](#symbol-dauerhaft-im-infobereich-anzeigen) · [Sicherheit](#sicherheit-und-überprüfung) · [FAQ](#faq)

[![Build SurfaceBacklightPit](https://github.com/Tim-Gurke/SurfaceBacklightPit/actions/workflows/build.yml/badge.svg?branch=main)](https://github.com/Tim-Gurke/SurfaceBacklightPit/actions/workflows/build.yml)

> **Aktuelle stabile Version: [1.2.1](https://github.com/Tim-Gurke/SurfaceBacklightPit/releases/tag/v1.2.1)**. Am Surface Pro 5 (2017) des Entwicklers mit Windows 11 und Type Cover 045E:09C0 einschließlich Windows-Neustart getestet. Version 1.0.0-rc.1 wurde nach einem Windows-Absturz zurückgezogen; die Ursache ist noch nicht bestätigt.

## Kompatibilität und neue Cover-Diagnose

Version 1.2.1 enthält die Neuerungen des Testbuilds 1.2.0: experimentelle Unterstützung für sieben weitere klassische Type-Cover-IDs nach ausdrücklicher Zustimmung sowie eine rein lesende Diagnose mit Berichten in allen fünf App-Sprachen. Die [Kompatibilitätstabelle mit Testanleitung](docs/compatibility.de.md) trennt bestätigte Hardware, experimentelle Kandidaten und nicht freigegebene Geräte. Die experimentelle Freigabe gilt nur für die aktuelle Sitzung; beim Autostart werden keine Lichtbefehle an experimentelle Cover gesendet. Der bisherige bestätigte Steuerungspfad bleibt unverändert.

## Screenshots

| Helle Darstellung | Dunkle Darstellung |
| --- | --- |
| <img src="docs/images/app-de.webp" width="370" alt="SurfaceBacklightPit 1.1.0 im Hellmodus" /> | <img src="docs/images/app-de-dark.webp" width="370" alt="SurfaceBacklightPit 1.1.0 im Dunkelmodus" /> |

Version 1.1.0, deutsche Oberfläche; in beiden Beispielen ist die Steuerung deaktiviert.

## Funktionen

- Netzbetrieb (voreingestellt 60 s), Akkubetrieb (30 s) und optionales Profil bei niedrigem Akku (bei oder unter 30 %, Windows-Standard). Akkugrenze einschließlich des gewählten Prozentwertes in 5-Prozent-Schritten wählbar; Netzbetrieb hat Vorrang vor der Akkugrenze. Der Windows-Energiesparmodus ist zusätzlich unabhängig zuschaltbar und hat bei gemeldetem aktivem Zustand Vorrang, auch im Netzbetrieb. Voreinstellung: Windows-Standard. Die Oberfläche zeigt Profil, Leuchtdauer und Windows-Energiesparstatus an. Bei unbekanntem Status gelten die bisherigen Netz-, Akku- und Niedrigakku-Profile.
- Windows-Standard, ca. 30 bis 120 Sekunden in 10-Sekunden-Schritten, 5/10 Minuten oder Dauerbeleuchtung.
- Wahlweise Maus und Touch als Auslöser, stoppbarer Lichttest (60 Sekunden), optionaler Autostart und Infobereich.
- Automatische Pause bei Sperre und Standby, optional bei ausgeschaltetem Display.
- Rein lesende Cover-Diagnose mit kopierbaren Berichten in der gewählten App-Sprache; ohne Seriennummern oder Gerätepfade.
- Oberfläche: Deutsch, English, Français, Español, हिन्दी.
- Darstellung: Systemdarstellung (voreingestellt), Hell oder Dunkel. Unter Windows 11 wird die Wahl nach vollständigem Beenden und erneutem Start der App wirksam. Windows-Kontrastdesigns haben Vorrang.
- Keine Installation, Telemetrie, eigenen Treiber, Firmware-Änderungen oder simulierten Tastendrücke.

Das Symbol ist weiß und zeigt bei aktiver Steuerung oder Lichttest gelbe Strahlen. Es misst nicht den tatsächlichen LED-Zustand.

**Kompatibilität:** Am Surface Pro 5 (2017) mit Type Cover USB VID:PID 045E:09C0 unter Windows 11 praktisch bestätigt. In früheren Versionen wurden HID-Steuerung, Energieprofile, Einstellungswiederherstellung, Autostart und Darstellung bestätigt. Für 1.2.0 bestätigte der Entwickler Geräteerkennung und Lichtsteuerung, für 1.2.1 die lokalisierte Diagnose und den erfolgreichen Neustart-Test. Weitere klassische Type-Cover-IDs sind experimentell und erfordern exakt passende HID-Strukturen sowie einen ausdrücklich bestätigten Praxistest; nicht unterstützte Geräte bleiben gesperrt. Siehe [Kompatibilitätstabelle](docs/compatibility.de.md). Windows x64; Windows 10 bislang nicht getestet.

## Einrichtung (portabel, ohne Installation)

1. Die Windows-x64-ZIP aus den [GitHub-Releases](https://github.com/Tim-Gurke/SurfaceBacklightPit/releases) herunterladen. Der exakte geprüfte Build ist unter Sicherheit und Überprüfung verlinkt.
2. Die ZIP vollständig in einen festen Ordner entpacken, etwa `C:\Tools\SurfaceBacklightPit`.
3. Die SHA-256-Prüfsumme mit `SHA256SUMS.txt` aus dem offiziellen Build abgleichen: in PowerShell `Get-FileHash .\SurfaceBacklightPit-1.2.1.exe -Algorithm SHA256` ausführen. Die Datei mit dem Virenschutz prüfen. Eine übereinstimmende Prüfsumme bestätigt die Integrität, nicht die Unbedenklichkeit.
4. EXE normal starten. Microsoft Defender SmartScreen kann bei einer unbekannten Anwendung folgende Warnung anzeigen. Nur fortfahren, wenn Quelle und Datei überprüft sind, du ihnen vertraust und der Virenschutz keine Bedrohung meldet. Schadsoftwaremeldungen oder Administratorrichtlinien nicht umgehen.

<img src="docs/images/smartscreen-1.webp" width="480" alt="SmartScreen: Weitere Informationen" />

Auf **Weitere Informationen** klicken. Dadurch werden der Dateiname und der Herausgeber angezeigt. Da die EXE nicht digital signiert ist, kann dort trotz der Dateimetadaten Tim-Gurke „Unbekannter Herausgeber“ stehen.

<img src="docs/images/smartscreen-2.webp" width="480" alt="Geöffnete SmartScreen-Details für Version 1.1.0 mit unbekanntem Herausgeber und Trotzdem ausführen" />

Bei einem geprüften, vertrauenswürdigen Download bietet der Dialog gegebenenfalls **Trotzdem ausführen** an. Das startet das portable Programm, es installiert nichts. Falls die Meldung keine normale Fortsetzung zulässt, abbrechen und den Schutz nicht deaktivieren. [Microsoft erklärt SmartScreen hier](https://learn.microsoft.com/de-de/windows/apps/package-and-deploy/smartscreen-reputation).

5. Vor dem ersten Test die alte Version vollständig beenden und deren Autostart vorher deaktivieren. Gespeicherte Einstellungen einschließlich der Lichtsteuerung werden übernommen; bei einer Ersteinrichtung ist die Steuerung aus. Für einen reinen Oberflächentest die Steuerung vor dem Beenden der alten Version deaktivieren.
6. Gerät suchen und Lichttest durchführen. Bei experimentellen Covern zunächst die [Anleitung zur Cover-Diagnose](docs/compatibility.de.md) befolgen. Steuerung aktivieren, Akkugrenze testen und anschließend den Windows-Energiesparmodus separat in den Windows-Einstellungen oder Schnelleinstellungen umschalten. Aktives Profil und Status prüfen, erst danach Autostart einschalten. Windows-Standard sendet keine Verlängerungsbefehle.

## Symbol dauerhaft im Infobereich anzeigen

<img src="docs/images/tray.webp" width="290" alt="SurfaceBacklightPit-Tastatursymbol mit gelben Strahlen im Windows-11-Infobereich" />

1. SurfaceBacklightPit starten und auf **Minimieren** klicken (oder das Fenster über X schließen).
2. Unten rechts neben der Uhr den kleinen Pfeil (^) anklicken, um ausgeblendete Symbole einzublenden.
3. Das Tastatursymbol mit gedrückter linker Maustaste aus diesem Bereich neben die sichtbaren Symbole wie Akku oder WLAN ziehen.
4. Per Doppelklick auf das Symbol die Einstellungen öffnen, per Rechtsklick das Menü zum Pausieren und Beenden aufrufen.

Alternativ: **Einstellungen → Personalisierung → Taskleiste → Andere Taskleistensymbole** öffnen (Bezeichnung je nach Windows-Version) und SurfaceBacklightPit einschalten. Das Programm muss dafür laufen. Mit **Mit Windows starten (Infobereich)** steht es auch nach der Anmeldung wieder zur Verfügung.

## FAQ

**Muss SurfaceBacklightPit installiert werden?**  
Nein. Die Windows-x64-ZIP aus den [GitHub-Releases](https://github.com/Tim-Gurke/SurfaceBacklightPit/releases) vollständig in einen festen Ordner entpacken, beispielsweise `C:\Tools\SurfaceBacklightPit\`. Danach `SurfaceBacklightPit-1.2.1.exe` starten. Ein Installer oder eine separate .NET-Installation sind nicht erforderlich; die Laufzeitumgebung ist enthalten. Die EXE vor dem Start mit einem Virenscanner prüfen.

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

Das getestete Type Cover stellt eine HID-Collection mit Usage Page FF05, Usage 0050 und Feature Report 24 (Usage 0086, Nutzdaten FF 00 FF 01) bereit. Die Anwendung prüft Geräte-ID und Report-Descriptor und sendet ausschließlich den bekannten Befehl über die Windows-HID-API. Experimentelle Geräte erfordern zusätzlich eine exakt passende HID-Struktur und ausdrückliche Zustimmung; siehe Kompatibilitätsanleitung. Sie erneuert die Beleuchtung bei Bedarf alle 15 Sekunden; die Dauer berücksichtigt die beobachtete hardwareseitige Nachleuchtzeit von etwa 20 Sekunden. Einstellungen werden lokal gespeichert, optionaler Autostart erfolgt über eine persönliche Verknüpfung. Es werden keine Tasteninhalte erfasst. Der optionale Windows-Energiesparmodus nutzt ab Windows 11 24H2 (Build 26100) GUID_ENERGY_SAVER_STATUS und bei älteren Windows-Versionen GUID_POWER_SAVING_STATUS. Die neue Benachrichtigung unterscheidet deaktiviert, Standard- und hohe Energieeinsparung. Bei unbekanntem Status greifen die bisherigen Profile. Er ändert keine Windows-Energieeinstellungen und verwendet keine neue direkte native Statusabfrage. [Microsoft-Energiebenachrichtigungen](https://learn.microsoft.com/de-de/windows/win32/power/power-setting-guids).

Der Befehl ist auch im [Linux-Surface-Projekt](https://github.com/linux-surface/kernel/pull/69/files) dokumentiert. Die Windows-Implementierung ist eigenständig. [Microsoft HID-API](https://learn.microsoft.com/en-us/windows-hardware/drivers/ddi/hidsdi/nf-hidsdi-hidd_setfeature).

## Sicherheit und Überprüfung

Der Entwickler hat am 31. Dezember 2026 die folgenden VirusTotal-Dateiberichte bereitgestellt. Ihre SHA-256-Kennungen stimmen mit der EXE aus dem 1.2.1-Build und dem originalen GitHub-Actions-ZIP überein. Aktuelle Erkennungsergebnisse sind in den verlinkten Berichten einzusehen. Eine Virenprüfung ist weder eine unabhängige Sicherheitsprüfung noch eine Sicherheitsgarantie.

| Datei | Prüfbericht |
| --- | --- |
| `SurfaceBacklightPit-1.2.1.exe` | [VirusTotal](https://www.virustotal.com/gui/file/7676d7b7b95bd02e86d0f04de7c3ba965045050d04b5445eb69ecabbad240392) |
| `SurfaceBacklightPit-1.2.1-win-x64.zip` | [VirusTotal](https://www.virustotal.com/gui/file/4635ebe512e1dd223769b24ab6b87d16f1e478d41e97d8d941d45bba8a1281ac) |

SHA-256-Prüfsummen:

```text
7676d7b7b95bd02e86d0f04de7c3ba965045050d04b5445eb69ecabbad240392  SurfaceBacklightPit-1.2.1.exe
4635ebe512e1dd223769b24ab6b87d16f1e478d41e97d8d941d45bba8a1281ac  SurfaceBacklightPit-1.2.1-win-x64.zip
```

[Originaler GitHub-Actions-Build](https://github.com/Tim-Gurke/SurfaceBacklightPit/actions/runs/52922035869). Das Release-Archiv muss genau dieser ZIP entsprechen, ohne erneuten Build oder erneutes Packen. Vor dem Ausführen ZIP und EXE auf übereinstimmende Prüfsummen prüfen.

## Selbst kompilieren

.NET 10 SDK unter Windows installieren und ausführen:

```powershell
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o publish
```

GitHub Actions erstellt die portable x64-EXE und führt 189 automatisierte Prüfungen zu Profilen, Cover-Kompatibilität und Berichtssprachen aus. Das veröffentlichte Archiv ist das originale geprüfte Artefakt aus dem Branch test/1.2.1, ohne erneuten Build oder erneutes Packen. Main-CI-Builds dienen der Verifikation, nicht als veröffentlichte Binärdatei.

## Kompatibilität verbessern

Bitte Surface-Generation, Type-Cover-Modell, Windows-Version, USB VID/PID, Cover-Diagnose und Testergebnis als [Issue](https://github.com/Tim-Gurke/SurfaceBacklightPit/issues) melden. Keine Seriennummern oder privaten Daten angeben. Siehe [Kompatibilitätstabelle und Testanleitung](docs/compatibility.de.md). Experimentelle IDs werden erst nach erfolgreicher praktischer Prüfung als bestätigt eingestuft.

MIT-Lizenz. Unabhängiges Community-Projekt, nicht mit Microsoft verbunden.

[Änderungsverlauf](CHANGELOG.md) · [Internationale Suchbegriffe](docs/search-terms.md)
