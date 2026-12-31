# Type Cover compatibility — 1.2.1

**Status: developer test build; not a published stable release.** Version 1.1.0 remains the stable download. This matrix describes keyboards, not blanket support for every Surface computer.

| Type Cover family | USB VID:PID | 1.2.1 status |
|---|---|---|
| Surface Pro (2017) / classic Signature Type Cover | `045E:09C0` | Verified on the developer's Surface Pro 5, Windows 11 (1.1.0 and 1.2.0); 1.2.1 regression test pending |
| Type Cover with fingerprint reader (reported) | `045E:09C2` | Experimental, descriptor match required, hardware test pending |
| Surface Pro 4 Type Cover variants | `045E:07E4`, `045E:07E8` | Experimental, descriptor match required, hardware test pending |
| Surface Pro 3 Type Cover variants | `045E:07DC`, `045E:07E2` | Experimental, descriptor match required, hardware test pending |
| Surface Pro 3 Japanese variants | `045E:07DD`, `045E:07E3` | Experimental, descriptor match required, hardware test pending |
| Surface Go Type Cover | e.g. `045E:096F` | Not enabled; separate verification needed |
| Surface Pro X / 8 / 9 / 10 / later | Different interface/keyboard family | Not enabled; separate investigation needed |

Microsoft lists classic Signature Type Covers as physically compatible with Pro 3, 4, 5, 6, 7 and 7+. This does NOT mean every keyboard variant supports the same HID feature command. The device identifier is only the first test; the exact top-level HID collection and Windows-generated feature report must also match. See [Microsoft keyboard compatibility](https://support.microsoft.com/en-us/surface/accessories/cover-keyboard/learn-more-about-surface-pro-keyboards-and-type-covers), [Linux HID IDs](https://code.googlesource.com/linux/torvalds/linux/+/11e3b725cfc282efe9d4a354153e99d86a16af08/drivers/hid/hid-ids.h), [Japanese Type Cover patch](https://lkml.iu.edu/1512.1/05128.html), and [fingerprint Type Cover report](https://github.com/linux-surface/linux-surface/issues/353).

## Experimental testing

1. Save your work. Exit any previous version and disable its autostart before launching the new executable.
2. Run **Cover diagnosis**. The report is read-only, uses the selected app language (Deutsch, English, Français, Español, हिन्दी) and can be copied to the clipboard. Technical identifiers and codes are unchanged. It contains VID/PID, collection and descriptor information, but not device paths or serial numbers. It sends nothing and makes no network requests.
3. Only a single matching experimental collection is eligible for a test. Explicitly approve one light command, ideally using an external mouse after the keyboard has gone dark. If the light responds correctly and the keyboard works normally, confirm the result. Otherwise choose No.
4. Only then can you manually enable normal control for that experimental keyboard for the current app session. Approval is not stored; startup will never send commands to an experimental keyboard. On communication/descriptor failure, experimental approval is revoked and control stops.
5. The verified 09C0 uses the existing 1.1.0 control path. An experiment does not prove that the hardware supports every profile or has the same internal timeout.

Report the Surface generation, keyboard model, Windows edition, diagnosis report, whether the light activated and stayed on, and whether sleep/resume and the keyboard/touchpad worked normally. Report failures as well. If Windows crashes, stop testing and do not retry. No serial numbers or private paths, please.

Every new hardware ID requires review and validation before it can move from experimental to verified.
