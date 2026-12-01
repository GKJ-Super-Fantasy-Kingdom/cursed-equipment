# Current release

- Status — Local package verified.
- Package — CursedEquipment 0.2.8
- Game — Super Fantasy Kingdom 0.8.071
- ZIP filename — CursedEquipment-0.2.8.zip
- ZIP SHA-256 — b04583efd79ebae5c59263cb6ce1eac70cc5e02b6ac116195cf3ea5cc0868e30
- DLL SHA-256 — 538154900d26ae6bd4eba787ddd8a7765de4def5ab1e88db37aefdc96c178eae
- Verified on — 2026-12-01
- Evidence scope — Installed game checks, package verification and managed-code equivalence with the live-tested candidate.

## Build and package inputs

- [Build project](../../CursedEquipment.csproj), [package recipe](../../package.py), [manifest](../../thunderstore/manifest.json), [player guide](../../thunderstore/README.md), and [icon](../../thunderstore/icon.png).
- Source revision 60e202c7c6ed6268f13d4e4ed60f9ed272a24a0d. The package was built from an isolated clean revision against Steam build 27039786 and the BepInEx 5 loader.

## Verification

- Checked manifest, plugin name and version, archive member inventory, icon, README and license bytes.
- Compared the release DLL with the candidate. Managed signatures, method bodies, exception handlers, dependency references, and embedded resources matched after allowing for version metadata.
- The prior-version DLL loaded in the combined Human and Undead gameplay and Continue checks.
