# Contributing to Cursed Equipment

## Report a Bug

Include the game, mod and BepInEx versions, the item, its wearer, and the sequence that reproduces the problem. For card or control issues, include the UI scale and input scheme. Remove personal paths from excerpts before sharing logs.

## Build and Test

Use the .NET SDK, Python 3, a reviewed Super Fantasy Kingdom build, and a BepInEx 5 profile. Set both paths in the PowerShell session that runs the build and packaging recipe.

~~~powershell
$env:GameDir = 'C:/path/to/Super Fantasy Kingdom'
$env:ProfileDir = 'C:/path/to/BepInEx profile'
dotnet build CursedEquipment.csproj -c Release
python package.py
~~~

Use the game directory containing `Super Fantasy Kingdom_Data/Managed` and the profile directory containing `BepInEx/core`. Individual builds accept `-p:GameDir=…` and `-p:ProfileDir=…`. Install any Python dependencies required by the package recipe. See the [test directory](tests) for this mod’s checks. Live playtests use a reviewed private player and copied saves.

### Repository Checks

Build with `dotnet build CursedEquipment.csproj -c Release` and package with `python package.py`. Pass `GameDir` and `ProfileDir` as MSBuild properties to use your own game and BepInEx installations. The [test guide](tests/README.md) covers the managed checks and copied-save playtests.

Keep game binaries, copied saves, raw personal logs and local build output out of commits.

## Submit a Change

Use a branch and Conventional Commits. Describe the player-visible behavior and which checks you ran.

## Commit Messages

Use Conventional Commits, for example `fix(ui): restore selection after closing the panel`.
