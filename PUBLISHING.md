# Publishing checklist

This file is for maintainers and is not needed inside the mod archive.

## Before publishing

1. Choose the final display name and ID if they differ from `Close the Gap` / `CloseTheGap`.
2. Replace `Author` in `CloseTheGap/Info.json` with your own name or handle.
3. Add your project URLs to `CloseTheGap/Info.json`:
   ```json
   "HomePage": "https://www.nexusmods.com/pathfinderwrathoftherighteous/mods/XXXX",
   "Repository": "https://raw.githubusercontent.com/YOUR_USER/CloseTheGap/main/Repository.json"
   ```
   `Repository` is used by Unity Mod Manager for update checks.
4. Update `Repository.json` so the release `Version` matches `Info.json`.
5. Keep the game version in `Info.json` up to date.

## Build and package

```bash
export WrathPath="/path/to/Pathfinder Wrath of the Righteous - Enhanced Edition"
./build.sh   # or: msbuild CloseTheGap.sln /t:Build /p:Configuration=Release
```

Create the archive with these files at the root:

```
CloseTheGap/
├── CloseTheGap.dll
├── CloseTheGap.pdb   (optional)
└── Info.json
```

For Unity Mod Manager downloads, zip the contents of the mod folder, not the folder itself.

## Test a clean install

1. Remove any old `SnapshotApproach` / `Approach Distance` folder from `Mods/`.
2. Install the new archive into `Mods/CloseTheGap/`.
3. Launch the game and verify:
   - the mod shows as **Close the Gap**;
   - the settings menu appears with defaults `5`, mount attacks on, mounted-only off;
   - a mounted melee attack closes to 5 ft;
   - Cleave closes to 5 ft and the mount attacks;
   - a ranged character attacks from its normal range;
   - the mounted-only toggle excludes a non-mounted character.
4. Check `Player.log` and Unity Mod Manager's `Log.txt` for Harmony or load errors.

## Nexus description template

> Close the Gap makes melee characters move to a configurable distance before attacking instead of stopping at their weapon's maximum reach. It was built for mounted combat, where a rider with a longer weapon otherwise stops too far away for the mount to attack. Ranged weapons are ignored automatically, and optional settings can restrict the mod to mounted characters or let the mount attack when the rider uses Cleave.
