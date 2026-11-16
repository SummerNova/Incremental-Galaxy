# 0005: Saves are versioned JSON files with a backup and a restorable delete

- **Status:** Accepted
- **Date:** 2026-11-15
- **Design source:** Technical only

## Context
Lost saves are a recurring complaint in comparable games (Evidence A4). The rules ask for plain data objects with a version, atomic writes, a backup of the last good save, stable ids, and no `PlayerPrefs`.

## Options considered
1. **`PlayerPrefs`**: forbidden, and unsuitable for more than a few values.
2. **Binary files**: small, but unreadable when something goes wrong.
3. **JSON files written through Unity's `JsonUtility`**: readable, no extra package, and enough for a save this small.

## Decision
Option 3.

- `SaveData` is a plain class with a `Version`. `SaveMigrator` upgrades older text one version at a time before it is read.
- Skill nodes are saved by their string ids, never by position in a list.
- `FileSaveStorage` writes to a temporary file and swaps it in with `File.Replace`, which keeps the previous file as a backup. A slot that can't be read falls back to its backup.
- Deleting a slot moves it aside. The slot screen can restore it until another delete replaces it.
- `PlayerProfiles` saves after every purchase and every banked run, and banks a run in progress when the game closes.
- Settings are one more JSON file in the same folder, shared by all slots.
- Files live under `Application.persistentDataPath/Saves`.

## Consequences
- A crash mid-write can't destroy a save.
- Loading clamps values to what the current content allows, so a save from a build with different content still opens.
- JSON is easy to edit by hand. The game has no competitive side, so that is accepted.
- `JsonUtility` can't serialize dictionaries, which is why owned nodes are a list of id and level pairs.
- The company name in Player Settings is still "DefaultCompany", and it is part of the save path. Changing it later moves the folder, so it should be set before anyone keeps a save they care about.
