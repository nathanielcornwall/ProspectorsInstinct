# Changelog

All notable changes to Prospector's Instinct will be documented in this file.

## v1.0.0 — Detection Settings & Accessibility

- Search Detection Settings by resource name. Bulk buttons still apply to all listed resources or the full category, including resources hidden by the search.
- Distinguish resource categories with an updated optional particle palette and matching swatches beside category names. Gold remains the default and fallback.
- Toggle the feedback pulse independently of particle presets and continuous guidance.
- Use a shorter main settings dialog with the Save and Cancel controls closer to the settings.

---

## v0.9.5 — Enhanced Prospecting & Performance

### Added

- Subtle, Balanced, and High Visibility particle presets. Manual changes to density, size, or visibility switch to Custom. Existing settings migrate as Custom.
- Optional resource-category particle colors. Unclassified resources use the default gold.
- A brief particle pulse when guidance begins or resumes after an interruption.

### Improved

- Particle density, size, and lifetime adapt gradually to proximity within the existing scan range.
- Reduced repeated block reads and allocations during ore scans and particle occlusion checks.
- Scanning waits for world readiness and stops on disconnect. Guidance uses the current dimension and waits for the local player chunk to load.
- Debug Mode checks the kick privilege when displaying controls, saving settings, and logging ore detections.

---

## v0.9.4 — Usability & Foundations

### Added

- Configuration schema versioning and migration that preserve existing resource choices and add missing resource defaults.
- Reset to Defaults in the configuration menu; Save applies the reset and Cancel discards it.
- Enable and Disable buttons for individual resource categories, alongside the existing global controls.
- English language assets for menu text, resource names, category headings, and the configuration hotkey, providing a foundation for community translations.

### Improved

- Validate scan radius, scan interval, particle density, and particle size when loading and saving configuration.
- Repair null resource maps and preserve custom resource entries during migration.
- Leave unreadable configuration files unchanged during startup and avoid automatically rewriting configuration from a newer schema.
- Include language assets in release packages and keep a single latest test ZIP with automatic staging cleanup.

Existing particle guidance, detection range limits, and staff-only Debug Mode behavior remain unchanged.

---

## v0.9.3

### Added

- Added configurable particle size from 0.5x to 2.0x.
- Added High Visibility Particles accessibility option for improved particle visibility.

### Improved

- Particle guidance now becomes subtly stronger as the player approaches a detected resource.
- Improved the located-resource particle effect with a cleaner, slower orbit around the search area.
- High Visibility mode increases particle opacity and lifetime without changing detection range or accuracy.
- Particle size, density, and visibility can now be configured independently.

---
## v0.9.2

### Improved

- Debug Mode is now restricted to server moderators and administrators.
- Added runtime permission enforcement for Debug Mode in multiplayer.
- Improved multiplayer configuration security by preventing regular players from enabling debug logging through manual config edits.

### Fixed

- Prospecting Pick Heads no longer incorrectly activate ore detection.
- Finished Prospecting Picks continue to activate ore detection normally.

---

## v0.9.1

### Added

- Scrollable Detection Settings panel
- Full dynamic resource list
- Category-based resource grouping
- Category headers for metals, precious metals, industrial minerals, chemical minerals, fuels, gemstones, and other resources
- Enable All and Disable All controls

### Improved

- Detection Settings layout and spacing
- Resource ordering using existing metadata categories
- Detection Settings wording and overall usability
- Support for viewing and configuring all detectable resources in one panel

### Fixed

- Detection Settings no longer expands off-screen when displaying larger resource lists
- Scrollbar interaction now works correctly with the dynamic resource list

---

## v0.7.0

### Added

- Runtime Ore Database
- Automatic ore parsing during startup
- OreDatabase.json diagnostic export
- GitHub Issue Tracker with issue templates
- Improved Runtime compatibility system

### Improved

- Simplified ore detection architecture
- Reduced hardcoded ore mappings
- Better compatibility with Quartz, Sulfur, Lignite, Coal and other ores
- Cleaner scanner implementation
- Improved project documentation

### Fixed

- Multiple ore detection edge cases
- Improved scanner reliability
- Various internal stability improvements

---

## v0.6.0 Beta

- Initial public beta release
- Particle guidance system
- Configurable ore detection
- Prospecting Pick integration
