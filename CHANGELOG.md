# Changelog

All notable changes to `com.nicorueda.tools` will be documented in this file.

## [1.0.0] - 2026-12-04

### Added
- Standard Unity Package Manager (UPM) layout at repository root (`package.json`, `Runtime/`, `Editor/`, `Samples~/`, `Tests/`).
- Assembly Definitions (`NicoRueda.Tools.Runtime`, `NicoRueda.Tools.Editor` restricted to Editor platform, `NicoRueda.Tools.Tests`).
- `TextFileReader` runtime component with cross-platform line-ending parsing (`\r\n`, `\n`, `\r`) and read-only `Lines` API.
- EditMode NUnit test suite covering `Singleton<T>` and `TextFileReader`.
- MIT `LICENSE`.

### Fixed
- Fixed infinite recursion (`StackOverflowException`) in `Singleton<T>.Instance` getter and replaced `lock (typeof(T))` with a private `syncRoot` object.
- Fixed typo in `PackageInstaller.ReplaceManifestFile` (`../Packages.manifest.json` → `../Packages/manifest.json`).
- Removed tracked Unity `Library/`, `obj/`, `UserSettings/`, `.idea/`, and scratch test assets from the repository.
