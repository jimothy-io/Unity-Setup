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
### Adds essential asset imports
- Re-adds `vRuler` to essential asset imports (updated to comply with EntityId API).
- Adds `Ultimate Preview 2 - Pro Edition` to essential asset imports.
- Adds `Ultimate Preview 2 - Animator Add-on` to essential asset imports.
- Adds `Ultimate Thumbnails` to essential asset imports.

---

## [1.3.1] - 2026-06-29
### Removes non-compliant assets
- Removes `UIPreview` from essential asset imports.
- Removes `VRuler` from essential asset imports.

---

## [1.3.0] - 2026-06-10
### Massive cleanup
- Removes a bunch of outdated, rarely, and situationally used assets. See documentation for remaining packages.

---

## [1.2.6] - 2026-05-26
### Cleans up essential asset imports
- Removes `Better Hierarchy` from essential asset imports.

---

## [1.2.5] - 2026-03-27
### Adds essential asset import
- Adds `Better Mesh` to essential asset imports.

---

## [1.2.4] - 2025-12-18
### Adds two essential asset imports
- Adds `Scene Selection Tool` to essential asset imports.
- Adds `Scene View Bookmark Tool` to essential asset imports.

---

## [1.2.3] - 2025-11-30
### Minor fixes and essential assets addition
- Fixes broken gist URL.
- Adds `ALINE` to essential asset imports.

---

## [1.2.2] - 2025-08-25
### Namespace omission fix
- Adds `Folders` to the correct namespace

---

## [1.2.1] - 2025-08-25
### Gist URLs fixes
- Uses gist URLs that point to the most recent version instead of specific ones.

---

## [1.2.0] - 2025-08-24
### Adds non-LFS .gitattributes option and removes "fetch all of the above" method
- Adds "Fetch non-LFS .gitattributes" menu item.
- Renames "Fetch .gitattributes" to "Fetch LFS .gitattributes".
- Removes "all of the above" menu item.

---

## [1.1.7] - 2025-08-03
### Minor folder structure adjustments
- Uses `Code` instead of `Scripts`.

---

## [1.1.6] - 2025-08-03
### Minor asset adjustments
- Switches to new `Better Transform` asset (old one was deprecated).

---

## [1.1.5] - 2025-06-12
### Minor asset adjustments
- Removes `Logwin` from essential asset imports due to issues with the current version.
- Removes `Editor Auto Save` from essential asset imports due to how invasive it is in the editor.
- Adds `Advanced FPS Counter` to essential asset imports.

---

## [1.1.4] - 2025-06-11
### Re-adds disabled assets to essential asset imports
- Adds the following assets to essential asset imports:
  - `Selection History`
  - `Logwin`
  - `Editor Auto Save`
- Removes the following assets from specific asset imports:
  - `Logwin`

---

## [1.1.3] - 2025-06-09
### Adds asset to essential asset imports
- Adds the following asset to essential asset imports:
  - `Wingman`

---

## [1.1.2] - 2025-06-06
### Fixes minor bugs
- Updates gist URL for fetching `.gitignore`.

---

## [1.1.1] - 2025-05-13
### Fixes dependency issue.
- Fixes a dependency issue caused by Unity not allowing git dependencies in package.json.

---

## [1.1.0] - 2025-05-12
### Renames package, updates documentation, and cleans up essential package imports
- Renames this package from `Unity Setup Automation` to `jUnitySetup`.
- Moves `jUnityUtilities` from essential package imports to dependencies.

---

## [1.0.16] - 2025-04-30
### Adds asset to specific asset imports
- Adds the following asset to specific asset imports:
  - `UMotion Pro`

---

## [1.0.15] - 2025-04-26
### Re-adds removed asset to essential asset imports
- Adds the following asset to essential asset imports:
  - `Better Hierarchy`

---

## [1.0.14] - 2025-04-24
### Adds and removes assets from essential asset imports
- Adds the following assets to essential asset imports:
  - `vRuler`
  - `vFolders 2`
  - `vInspector 2`
  - `vHierarchy 2`
  - `vTabs 2`
  - `vFavorites 2`
- Removes the following asset from essential asset imports:
  - `Better Hierarchy`

---

## [1.0.13] - 2025-01-20
### Adds assets to specific and essential asset imports
- Adds the following asset to specific asset imports:
  - `Final IK`
- Adds the following asset to essential asset imports:
  - `UI Preview`

---

## [1.0.12] - 2024-12-22
### Adds Beautify 3 to specific asset imports
- Adds the following asset to specific asset imports:
  - `Beautify 3`

---

## [1.0.11] - 2024-12-20
### Reorganizes asset imports
- Moves the following assets from essential to specific imports:
  - `Logwin` (using deprecated API)
  - `Audio Preview Tool`
  - `Asset Inventory 2`

---

## [1.0.10] - 2024-12-18
### Adds asset to essential asset imports
- Adds the following asset to essential asset imports:
    - `Better Transform`

---

## [1.0.9] - 2024-12-08
### Adds asset to essential asset imports
- Adds the following asset to essential asset imports:
  - `Logwin`

---

## [1.0.8] - 2024-12-08
### Adds menu item to fetch .gitattributes from gist
- Adds the following menu item:
  - Tools/Setup/Fetch .gitattributes

---

## [1.0.7] - 2024-12-06
### Removes asset from essential asset imports, moves asset to specific asset imports
- Removes the following asset from essential asset imports:
    - `Selection History`
- Moves the following asset to specific asset imports:
    - `Grabbit`

---

## [1.0.6] - 2024-12-02
### Adds assets to essential asset imports
- Adds the following asset to specific asset imports:
    - `Grabbit`
    - `Asset Inventory 2`

---

## [1.0.5] - 2024-11-03
### Fix build errors
- Changes assembly definition platform to Editor to prevent build errors.

---

## [1.0.4] - 2024-09-03
### Adds asset to specific asset imports
- Fixes duplicate menu item warning.
- Adds the following asset to specific asset imports:
  - `Odin Validator`

---

## [1.0.3] - 2024-08-18
### Adds asset to specific asset imports
- Adds the following asset to specific asset imports:
  - `Animancer Pro`

---

## [1.0.2] - 2024-08-18
### Adds package to essential packages
- Adds the following package to essential packages:
  - `Eflatun.SceneReference`

---

## [1.0.1] - 2024-08-12
### Minor additions, improvements and reorganizing
- Changes the following name for accuracy:
  - Tools/Setup/Specific Packages/Import Odin Inspector and Serializer
  - to
  - Tools/Setup/Specific Assets/Import Odin Inspector and Serializer
- Adds the following menu items:
  - Tools/Setup/Specific Assets/Import DOTween Pro

---

## [1.0.0] - 2024-08-12
### First Release
- Adds the following menu items:
  - Tools/Setup/Create Folders
  - Tools/Setup/Import Essential Assets
  - Tools/Setup/Install Essential Packages
  - Tools/Setup/Remove Junk Packages
  - Tools/Setup/Fetch .gitignore
  - Tools/Setup/Specific Packages/Import Odin Inspector and Serializer
