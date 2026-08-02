# Green Hell RealisticDifficulty Repair

Unofficial compatibility repair and continuation of Leuan's
`RealisticDifficulty` mod for Green Hell.

The original concept and code belong to **Leuan**. This repository preserves
that attribution and contains the repair work maintained by **FraNerd**.

## Current development build

`1.0.1-test21`

The test21 build contains the repaired construction systems developed so far,
including the bamboo aqueduct fixes and the experimental Volta Lamp made from
native Green Hell item meshes.

### Volta Lamp test21

- Two native `Long_Stick` supports.
- Four native empty/open cans using `Can_small_open`.
- Automatic warm light during the night.
- Persistent placement and removal with `I`.
- Code-generated BuildMenu icon when the original `pila.png` asset is absent.
- Construction cost remains disabled while the prototype is being refined.

## Installation

1. Download `RealisticDifficulty_1.0.1-test21.ghmod` from this repository.
2. Place it in the Green Hell ModLoader mods folder.
3. Start the game and confirm that the mod compiles.
4. Press `F6` to open the LJO construction menu.

This is a development build. Back up important saves before testing.

## Project structure

- `Features/` — original gameplay features and compatibility repairs.
- `Systems/` — LJO BuildMenu, aqueduct and Volta Lamp systems.
- `REPAIR_NOTES.txt` — chronological repair and test notes.
- `RealisticDifficulty_1.0.1-test21.ghmod` — packaged test build.

## Known limitations

- The Volta Lamp is still a free visual prototype.
- Native meshes are available only when the corresponding game item asset is
  loaded; unavailable meshes use controlled fallbacks.
- `metal_armor_part` and `metal_blade` were identified as enum values but their
  native meshes were not loaded during test20 diagnostics.
- Some original external BuildMenu assets are absent and use code fallbacks.

## License

The mod declares the GNU Affero General Public License v3.0 in `modinfo.json`.
Original authorship remains credited to Leuan.
