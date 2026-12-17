# Changelog

All notable changes to this project will be documented in this file.

The format is inspired by Keep a Changelog.

---

## [1.1.0]

- Ported initial container search and per-item reveal timing to SPT 4.1.6 (EFT build 40743).
- Resolve both async methods through their state machine attributes and check each delay before patching.

## [0.1.0] - 2026-07-04

### Added

- Initial project structure.
- GitHub repository.
- Plugin information system.
- Centralized patch manager.
- Logging utility.
- Configuration system.
- BepInEx ConfigurationManager support.
- Vanilla container search research documentation.
- Clean patch architecture.
- Configurable container search delay multiplier.
- Configurable item reveal delay multiplier.
- Clean Harmony transpiler implementation.
- Tested on SPT 4.0.13.

### Changed

- Refactored plugin architecture.
- Improved project folder layout.
- Simplified patch registration.

### Notes

This is the first public release.
The mod modifies only vanilla search delays without skipping animations or changing game logic.
