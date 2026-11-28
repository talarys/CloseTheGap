# Close the Gap

A mod for **Pathfinder: Wrath of the Righteous** that makes characters move into a configurable distance before attacking, instead of stopping at their weapon's maximum reach.

Close the Gap was built with mounted combat in mind. A rider with a reach weapon (or any weapon longer than the mount's natural reach) normally stops far enough away that only the rider can attack. Close the Gap closes that gap first, so the mount can attack too.

## Features

- **All melee attacks** approach to the configured distance before attacking.
- **Weapon-range abilities** such as Cleave, Great Cleave and Vital Strike do the same.
- **Ranged weapons are always ignored**, so archers and thrown-weapon users keep their normal range automatically.
- **Optional mounted-only mode**: restrict the mod to riders and their mounts.
- **Optional mount attacks with weapon abilities**: when the rider uses Cleave or a similar weapon ability, the mount also moves and attacks the same target.
- No weapon range, threat range, or range-related UI is changed — only the distance moved before the action starts.

## Settings

Found in **Mod Menu → Close the Gap**.

| Setting                                                                    | Default | Description                                                                                                 |
| -------------------------------------------------------------------------- | ------- | ----------------------------------------------------------------------------------------------------------- |
| Distance to approach before attacking (feet)                               | `5`     | Stop distance measured from the target, but never closer than the two characters' body sizes. Range `1–30`. |
| Mount also attacks when the rider uses Cleave and similar weapon abilities | On      | Mirrors the game's normal full-attack mount delegation for weapon abilities.                                |
| Only affect mounted characters                                             | Off     | When enabled, only a rider and its mount are pulled closer. Everyone else keeps their normal weapon reach.  |

`5` ft is standard melee adjacency and is the recommended value for mounted combat. Very low values such as `1–4` ft may be unreachable on the turn-based grid.

## How it works

Attack commands store an _approach radius_: the distance from the target at which the unit stops moving and starts acting. The game derives that radius from the current weapon or ability range. Close the Gap rewrites it to:

```
stopDistance = max(body radius of both units, configured distance)
```

For weapon abilities, the mod also creates the same kind of mount attack command that the base game creates for a normal full attack.

## Requirements

- Pathfinder: Wrath of the Righteous **2.7.0** (tested; other versions may work)
- Unity Mod Manager
- [Mod Menu](https://www.nexusmods.com/pathfinderwrathoftherighteous/mods/110)

## Installation

1. Install Unity Mod Manager and Mod Menu.
2. Install Close the Gap through Unity Mod Manager, or extract `CloseTheGap.dll` and `Info.json` into `Mods/CloseTheGap/`.
3. Launch the game and enable the mod in Unity Mod Manager.

If you previously used a development build named `SnapshotApproach` / `Approach Distance`, delete the old `Mods/SnapshotApproach` folder before installing this mod.

## Building

Requirements: .NET Framework 4.8 reference assemblies and MSBuild (or Visual Studio 2022).

Build scripts are included for all platforms. Set `WrathPath` to the game folder containing `Wrath_Data` first.

### Windows

Command Prompt:
```
set WrathPath=C:\Path\To\Pathfinder Wrath of the Righteous - Enhanced Edition
build.bat
```

PowerShell:
```powershell
$env:WrathPath = "C:\Path\To\Pathfinder Wrath of the Righteous - Enhanced Edition"
.\build.ps1
```

Add `-Install` (PowerShell) or pass `-Install` through `build.bat` to also copy the mod into `<WrathPath>\Mods\CloseTheGap`.

### Linux

```
export WrathPath="/path/to/Pathfinder Wrath of the Righteous - Enhanced Edition"
./build.sh
./build.sh --install
```

The scripts build the solution in `Release` configuration, create `PublishOutput/CloseTheGap-<version>.zip`, and optionally install the mod. Manual build:
```
msbuild CloseTheGap.sln /t:Build /p:Configuration=Release
```

The mod DLL and `Info.json` are written to `CloseTheGap/bin/Release/`. The project references the game's assemblies directly and does not need an assembly publiciser.

## License

MIT. See [LICENSE](LICENSE).

## Changelog

See [CHANGELOG.md](CHANGELOG.md).
