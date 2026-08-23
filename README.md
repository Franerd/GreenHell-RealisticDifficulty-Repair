# Green Hell RealisticDifficulty Repair

Unofficial compatibility repair and continuation of Leuan's
`RealisticDifficulty` mod for Green Hell.

The original concept and code belong to **Leuan**. This repository preserves
that attribution and contains the repair work maintained by **FraNerd**.

## Current development build

`1.0.1-test26.2`

The test26.2 build stabilizes hunting and preserves the approved metabolism.
Kill progression now requires the local player to be the final damager, while
corpse activation is visual-only and cannot double-count. Tracking retains one
anonymous 0.01 alert stimulus at 8 m without repeating damage, changing animal
layers or rotating the player's aim. Temporary glow materials are restored and
released when animals leave the scan radius. Urine and defecation production
remain consumption-triggered and per-save. Their compact HUD bars use white
normal fill, red warnings above 60% and lighter native-style transparency; they
draw only during a configured gameplay session and hide immediately in menus,
loading screens and blackouts.
The underlying persistence isolates all maintained state by game mode and save
slot. Main mod state, bodily needs, drains and hunting population data no
longer share files between single-player and multiplayer games. Invalid JSON
is recovered safely and preserved for diagnosis. The active slot is detected
directly from Green Hell's `SPSlot`/`MPSlot` save name after entering the world,
with the legacy callback retained only as a fallback. Existing hunting data
from a matching legacy `SPSlotN.ini` or `MPSlotN.ini` file is imported once
when that save's isolated tracker file does not exist. The removed achievement
system and removed F5/F8 cheats remain absent.

### Volta Lamp

- Two native `Long_Stick` supports.
- Four native empty/open cans using `Can_small_open`.
- Automatic warm light during the night.
- Persistent placement and removal with `I`.
- Code-generated BuildMenu icon when the original `pila.png` asset is absent.
- Construction cost remains disabled while the prototype is being refined.

## Installation

1. Download `RealisticDifficulty_1.0.1-test26.2.ghmod` from this repository.
2. Place it in the Green Hell ModLoader mods folder.
3. Start the game and confirm that the mod compiles.
4. Press `F6` to open the LJO construction menu.

This is a development build. Back up important saves before testing.

## Project structure

- `Features/` — original gameplay features and compatibility repairs.
- `Systems/` — LJO BuildMenu, aqueduct and Volta Lamp systems.
- `REPAIR_NOTES.txt` — chronological repair and test notes.
- `RealisticDifficulty_1.0.1-test26.2.ghmod` — packaged test build.

## Known limitations

- Matching legacy hunting files are imported once. Ambiguous global legacy
  files remain preserved because their original SP/MP ownership is unknown.
- The Volta Lamp is still a free visual prototype.
- Native meshes are available only when the corresponding game item asset is
  loaded; unavailable meshes use controlled fallbacks.
- `metal_armor_part` and `metal_blade` were identified as enum values but their
  native meshes were not loaded during test20 diagnostics.
- Some original external BuildMenu assets are absent and use code fallbacks.

## License

The mod declares the GNU Affero General Public License v3.0 in `modinfo.json`.
Original authorship remains credited to Leuan.
