# Type-Cover-Kompatibilität — 1.2.1

**Stand: Entwickler-Testbuild, noch nicht als stabile Version veröffentlicht.** Version 1.1.0 bleibt der stabile Download. Diese Tabelle beschreibt Tastaturen, keine pauschale Unterstützung aller Surface-Computer.

| Type-Cover-Familie | USB VID:PID | Status 1.2.1 |
|---|---|---|
| Surface Pro (2017) / klassisches Signature Type Cover | `045E:09C0` | Auf dem Surface Pro 5 des Entwicklers mit Windows 11 in 1.1.0 und 1.2.0 bestätigt; Regressionstest 1.2.1 ausstehend |
| Type Cover mit Fingerabdrucksensor (gemeldet) | `045E:09C2` | Experimentell, passende HID-Struktur erforderlich, Praxistest ausstehend |
| Surface Pro 4 Type Cover | `045E:07E4`, `045E:07E8` | Experimentell, passende HID-Struktur erforderlich, Praxistest ausstehend |
| Surface Pro 3 Type Cover | `045E:07DC`, `045E:07E2` | Experimentell, passende HID-Struktur erforderlich, Praxistest ausstehend |
| Japanische Pro-3-Varianten | `045E:07DD`, `045E:07E3` | Experimentell, passende HID-Struktur erforderlich, Praxistest ausstehend |
| Surface Go Type Cover | z. B. `045E:096F` | Nicht freigegeben; gesondert prüfen |
| Surface Pro X / 8 / 9 / 10 / neuere | Andere Tastaturfamilie / Schnittstelle | Nicht freigegeben; gesondert untersuchen |

Die klassischen Signature Type Cover passen laut Microsoft mechanisch zu Pro 3, 4, 5, 6, 7 und 7+. Das ist kein Nachweis für denselben HID-Lichtbefehl. Die Hardware-ID ist nur die erste Prüfung; die HID-Collection und der von Windows im Speicher erzeugte Feature Report müssen exakt übereinstimmen. Quellen: [Microsoft-Tastaturübersicht](https://support.microsoft.com/de-de/surface/accessories/cover-keyboard/learn-more-about-surface-pro-keyboards-and-type-covers), [Linux HID-IDs](https://code.googlesource.com/linux/torvalds/linux/+/11e3b725cfc282efe9d4a354153e99d86a16af08/drivers/hid/hid-ids.h), [japanische Varianten](https://lkml.iu.edu/1512.1/05128.html), [Fingerprint-Cover](https://github.com/linux-surface/linux-surface/issues/353).

## Experimentell testen

1. Arbeit speichern. Alte Version beenden und deren Autostart deaktivieren, bevor die neue EXE gestartet wird.
2. **Cover-Diagnose** starten. Der Bericht ist rein lesend, verwendet die gewählte App-Sprache (Deutsch, English, Français, Español, हिन्दी) und kann kopiert werden. Technische Kennungen und Codes bleiben unverändert. Er enthält VID/PID, Collection und HID-Struktur, keine Seriennummern oder Gerätepfade. Es werden keine Lichtbefehle gesendet und keine Daten übertragen.
3. Nur eine eindeutig passende experimentelle Collection ist für einen Test zugelassen. Einen einzelnen Lichtbefehl ausdrücklich bestätigen, am besten mit einer externen Maus, nachdem die Tastaturbeleuchtung ausgegangen ist. Nur wenn das Licht reagiert und die Tastatur normal funktioniert, das Ergebnis bestätigen; andernfalls Nein wählen.
4. Erst dann lässt sich die experimentelle Steuerung für die aktuelle Sitzung manuell aktivieren. Die Freigabe wird nicht gespeichert, beim Autostart werden keine Befehle an experimentelle Cover gesendet. Bei einem Kommunikations- oder Strukturfehler wird die Freigabe entzogen und die Steuerung gestoppt.
5. Das bestätigte 09C0-Cover verwendet weiterhin den bisherigen Steuerungspfad. Ein experimenteller Erfolg beweist noch nicht, dass alle Profile funktionieren oder die interne Abschaltzeit identisch ist.

Bitte Surface-Generation, genaue Tastatur, Windows-Version, Diagnosebericht und Testergebnis melden (Licht, Abschaltzeit, Standby, Tastatur/Touchpad). Auch Fehlschläge sind wichtig. Bei einem Windows-Absturz nicht erneut testen. Keine Seriennummern oder privaten Pfade angeben.

Neue IDs erst nach Prüfung und Validierung von experimentell auf bestätigt umstellen.
