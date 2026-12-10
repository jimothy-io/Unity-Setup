# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

### Types of changes

- `Added` for new features.
- `Changed` for changes in existing functionality.
- `Deprecated` for soon-to-be removed features.
- `Removed` for now removed features.
- `Fixed` for any bug fixes.
- `Security` in case of vulnerabilities.

---

## [Unreleased]

### Changed

- Updated changelog formatting.

---

## [2.0.0] - 2026-12-10

### Added

- Added separate import menu item for bulk importing v-assets; removed these assets from Essential Assets.
- Added separate Specific Assets menu item for Advanced FPS Counter; removed from Essential Assets.

### Changed

- Updated minimum Unity version to 6.7.
- Updated `vTabs 2` to new version (seperate package for some reason).
- Update `Grabbit` to `Grabbit 2` (separate packages).
- Sorted menu items explicitly.
- Improve documentation formatting.

### Fixed

- Update obsolete pacakge import API call.

### Removed

- Removed `Logwin` from Essential Assets due to bugs and lack of maintenance.
- Removed `Final IK` Specific Assets menu item.
- Removed `UMotion Pro` Specific Assets menu item.
- Removed `Beautify` Specific Assets menu item.
- Removed `Animancer Pro` Specific Assets menu item.

---

## [1.3.2] - 2026-07-31

### Added

- Re-added `vRuler` to essential asset imports (updated to comply with EntityId API).
- Added `Ultimate Preview 2 - Pro Edition` to essential asset imports.
- Added `Ultimate Preview 2 - Animator Add-on` to essential asset imports.
- Added `Ultimate Thumbnails` to essential asset imports.

---

## [1.3.1] - 2026-06-29

### Removed

- Removed `UIPreview` from essential asset imports.
- Removed `VRuler` from essential asset imports.

---

## [1.3.0] - 2026-06-10

### Removed

- Removed a bunch of outdated, rarely, and situationally used assets. See documentation for remaining packages.

---

## [1.2.6] - 2026-05-26

### Removed

- Removed `Better Hierarchy` from essential asset imports.

---

## [1.2.5] - 2026-03-27

### Added

- Added `Better Mesh` to essential asset imports.

---

## [1.2.4] - 2025-12-18

### Added

- Added `Scene Selection Tool` to essential asset imports.
- Added `Scene View Bookmark Tool` to essential asset imports.

---

## [1.2.3] - 2025-11-30

### Fixed

- Fixed broken gist URL.

### Added

- Added `ALINE` to essential asset imports.

---

## [1.2.2] - 2025-08-25

### Fixed

- Moved `Folders` to the correct namespace

---

## [1.2.1] - 2025-08-25

### Fixed

- Updated gist URLs to point to the most recent version instead of specific ones.

---

## [1.2.0] - 2025-08-24

### Added

- Added "Fetch non-LFS .gitattributes" menu item.

### Changed

- Renamed "Fetch .gitattributes" to "Fetch LFS .gitattributes".

### Removed

- Removed "All of the above" menu item.

---

## [1.1.7] - 2025-08-03

### Changed

- Changed `Scripts` folder to `Code`.

---

## [1.1.6] - 2025-08-03

### Fixed

- Switched to new `Better Transform` asset (old one was deprecated).

---

## [1.1.5] - 2025-06-12

### Removed

- Removed `Logwin` from essential asset imports due to issues with the current version.
- Removed `Editor Auto Save` from essential asset imports due to how invasive it is in the editor.

### Added

- Added `Advanced FPS Counter` to essential asset imports.

---

## [1.1.4] - 2025-06-11

### Added

- Added the following assets to essential asset imports:
    - `Selection History`
    - `Logwin`
    - `Editor Auto Save`

### Removed

- Removed `Logwin` from specific asset imports.

---

## [1.1.3] - 2025-06-09

### Added

- Added `Wingman` to essential asset imports.

---

## [1.1.2] - 2025-06-06

### Fixed

- Updated gist URL for fetching `.gitignore`.

---

## [1.1.1] - 2025-05-13

### Fixed

- Fixed a dependency issue caused by Unity not allowing git dependencies in package.json.

---

## [1.1.0] - 2025-05-12

### Changed

- Renamed this package from `Unity Setup Automation` to `jUnitySetup`.
- Moved `jUnityUtilities` from essential package imports to dependencies.

---

## [1.0.16] - 2025-04-30

### Added

- Added `UMotion Pro` to specific asset imports.

---

## [1.0.15] - 2025-04-26

### Added

- Re-added `Better Hierarchy` to essential asset imports.

---

## [1.0.14] - 2025-04-24

### Added

- Added the following assets to essential asset imports:
    - `vRuler`
    - `vFolders 2`
    - `vInspector 2`
    - `vHierarchy 2`
    - `vTabs 2`
    - `vFavorites 2`

### Removed

- Removed `Better Hierarchy` from essential asset imports.

---

## [1.0.13] - 2025-01-20

### Added

- Added `Final IK` to specific asset imports.
- Added `UI Preview` to essential asset imports.

---

## [1.0.12] - 2024-12-22

### Added

- Added `Beautify 3` to specific asset imports.

---

## [1.0.11] - 2024-12-20

### Changed

- Moved the following assets from essential to specific imports:
    - `Logwin` (using deprecated API)
    - `Audio Preview Tool`
    - `Asset Inventory 2`

---

## [1.0.10] - 2024-12-18

### Added

- Added `Better Transform` to essential asset imports.

---

## [1.0.9] - 2024-12-08

### Added

- Added `Logwin` to essential asset imports.

---

## [1.0.8] - 2024-12-08

### Added

- Added menu item to fetch .gitattributes from gist:
    - `Tools/Setup/Fetch .gitattributes`

---

## [1.0.7] - 2024-12-06

### Removed

- Removed `Selection History` from essential asset imports.

### Changed

- Moved `Grabbit` to specific asset imports.

---

## [1.0.6] - 2024-12-02

### Added

- Added the following asset to specific asset imports:
    - `Grabbit`
    - `Asset Inventory 2`

---

## [1.0.5] - 2024-11-03

### Fixed

- Changed assembly definition platform to Editor to prevent build errors.

---

## [1.0.4] - 2024-09-03

### Added

- Added `Odin Validator` to specific asset imports.

### Fixed

- Fixed duplicate menu item warning.

---

## [1.0.3] - 2024-08-18

### Added

- Added `Animancer Pro` to specific asset imports.

---

## [1.0.2] - 2024-08-18

### Added

- Adds `Eflatun.SceneReference` to essential packages:

---

## [1.0.1] - 2024-08-12

### Changed

- Changed the name of `Tools/Setup/Specific Packages/Import Odin Inspector and Serializer` to
  `Tools/Setup/Specific Assets/Import Odin Inspector and Serializer`.

### Added

- Added `Tools/Setup/Specific Assets/Import DOTween Pro` menu item.

---

## [1.0.0] - 2024-08-12

### Added

- Added the following menu items:
    - `Tools/Setup/Create Folders`
    - `Tools/Setup/Import Essential Assets`
    - `Tools/Setup/Install Essential Packages`
    - `Tools/Setup/Remove Junk Packages`
    - `Tools/Setup/Fetch .gitignore`
    - `Tools/Setup/Specific Packages/Import Odin Inspector and Serializer`
