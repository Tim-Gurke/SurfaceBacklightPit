# Changelog

## 1.2.1 (stable release — 2026-12-31)

- Localize the read-only cover diagnosis and its copied report in all five app languages; preserve hardware identifiers, HID API names and numeric codes.
- Add automated report localization checks. No change to the HID validation conditions, transmitted reports or profile scheduler.
- The developer confirmed 1.2.0 detection, diagnosis and backlight control on Surface Pro 5 / 045E:09C0, plus 1.2.1 localized diagnosis, clipboard export and Windows restart. All 189 automated checks passed. The published package uses the original tested 1.2.1 artifact; see README verification links.

## 1.2.0 (developer test build — included in 1.2.1)

- Recognize seven additional classic Type Cover PIDs as experimental; keep verified 09C0 control unchanged.
- Read-only, clipboard-copyable diagnosis; validate the descriptor and exact Windows-generated feature report before a single explicitly approved test.
- Only enable experimental control after positive user confirmation, for the current session; revoke on error. Never persist experimental activation or send experimental commands at startup.
- Add English/German compatibility matrices and 16 automated hardware-ID/report checks; physical compatibility remains unverified.

## 1.1.0 (first stable release — 2026-12-26)

- Promotes the successfully tested 1.0.4 functionality without hardware or behavior changes.
- Independent AC, battery, inclusive low-battery threshold and Windows energy saver profiles; optional autostart, system/light/dark appearance and five UI languages.
- Portable x64 executable with SHA-256 checksum, Tim-Gurke metadata and MIT license.
- Published after developer approval and binary scans; no digital signature.

## 1.0.4 (private test build)

- Activate the low-battery profile at or below its configured percentage (inclusive). Boundary and AC transition covered by automated checks.
- Persist appearance preference (system default, light, dark). WinForms applies it at application restart on Windows 11; high contrast and older Windows retain native colors.
- Keep 1.0.3 energy saver handling and the tested HID, power-priority and autostart logic. Documentation now records successful 1.0.3 physical tests. New threshold and dark appearance await physical verification.

## 1.0.3 (private test build)

- Use modern GUID_ENERGY_SAVER_STATUS on Windows 11 24H2 and later; older systems retain GUID_POWER_SAVING_STATUS.
- Decode all three modern values; an unknown event does not pretend the saver is disabled.
- Preserve the validated 1.0.2 startup, settings, HID logic and profile priorities. Add developer metadata (Tim-Gurke); executable still unsigned.
- Expand automated profile/status checks and document the confirmed 1.0.2 autostart. Physical energy-saver test on 1.0.3 remains pending.

## 1.0.2 (private test build)

- Restores saved control state and all profiles on restart; optional per-user autostart, with a five-second startup delay.
- Optional independent Windows energy saver profile using Windows power-setting notifications. Unknown status falls back to the existing battery/AC profile logic. Active profile and status shown separately.
- Versioned portable executable and SHA-256 checksum; automated profile priority checks.
- HID code unchanged from 1.0.1. Physical testing and final screenshots pending.

## 1.0.1 (private diagnostic build)

- Renamed to SurfaceBacklightPit. New settings folder; shared single-instance guard with previous versions.
- Restored the 0.1.2 HID implementation; no direct native energy-saver status call.
- Default AC 60 s, battery 30 s; optional low-battery profile below 30%, Windows default. Threshold configurable 5–95%.
- Diagnostic startup: control disabled and no automatic HID probe. Test UI and scan binary before hardware testing.
- Existing translated UI and icons preserved; stale screenshots removed.
- Previous release candidate with reported crash is not recommended for use; cause remains under investigation.


## 1.0.0-rc.1

- Separate Windows energy saver profile, defaulting to Windows standard behavior.
- French, Spanish and Hindi UI alongside English and German.
- Longer amber icon rays; updated portable setup and separate language documentation.
- SHA-256 checksum generated alongside the executable.
- Release candidate: final hardware and independent security checks remain pending.

## 0.1.2

- More timeout choices, optional mouse/touch activity, start/stop light test, monochrome stateful tray icon, German navigation. Confirmed working by the developer on the tested Surface Pro 5.

## 0.1.1

- HID descriptor detection, detailed mismatch diagnostics, custom icon and DPI-aware window sizing.

## 0.1.0

- Initial portable test version.
