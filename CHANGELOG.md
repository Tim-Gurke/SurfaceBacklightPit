# Changelog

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
