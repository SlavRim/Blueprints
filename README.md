# Blueprints

RimWorld mod that lets you save areas of existing constructions as blueprints and place
copies of them.
Built with the [SlavRim Mod SDK](https://github.com/SlavRim/ModSdk)
from the [ExampleMod](https://github.com/SlavRim/ExampleMod) template. Requires Harmony.

## Description

The part of this section between the `DESCRIPTION` markers is the mod's description.
`rim-mod-tool sync` writes it to `Assets/About/About.xml` for the in-game mod list, and
`rim-mod-tool publish` uploads it to the Steam Workshop converted to BBCode. Edit it here,
not in `About.xml`. See
[Workshop description from the README](https://github.com/SlavRim/ModSdk/blob/main/docs/usage/workshop-description.md)
for what Markdown is supported.

<!-- DESCRIPTION:START -->
Blueprints allow the quick construction of repetitive rooms/areas.

### Features

**Create blueprint**

Use the 'Create' designator to drag over an area with existing constructions. Floors, walls and furniture will all be designated, and included in the blueprint. once created, a popup will appear with a default name, giving you the option to set a more meaningful name.

_NOTE: Only constructions owned by you will be included, use the 'Claim' order if necessary._

**Place blueprint**

Once you've created a blueprint, you can use the new button to place copies of that blueprint. Blueprints can be rotated as normal. With a blueprint selected, you'll see an outline of what will be build on the main view, and a list of items and total cost in the lower left info panel. In this panel, you can click on furniture and walls made of stuff to change what stuff should be used in their construction.

_NOTE: You can shift-click with a designator selected to use the planning mode. In this case, any walls in the blueprint will be used to create a plan for your future rooms. This might be useful for mining out the required space._

**Copy & move**

Besides permanent blueprints you can copy or move existing constructions without creating a saved blueprint:

- **Copy** (area button, or hotkey **Ctrl+C**, configurable in the keybinding settings) makes a temporary blueprint of everything in the dragged area or the current selection. Place it anywhere, as many times as you like; nothing is saved. With a selection, right click the **Copy** button to turn it into a permanent blueprint instead.
- **Move** picks up an area (or, with several things selected, the selection) and the floors under it, and lets you place it somewhere else. Anything that can be minified gets a reinstall order, including wall-mounted buildings and everything made minifiable by mods like Minify Everything. Only what can't be minified (usually walls and floors) is rebuilt at the new spot and removed from the old one. A move is always a one-off.

**Rotate & flip blueprints**

While placing a blueprint, rotate it with the normal rotate keys (Q/E by default), the on-screen arrows, or a middle-click. Press **E** (or the middle on-screen button) to flip it left-to-right, mirroring the layout the way you would flip a building plan. Buildings facing east or west turn to face the other way. Because flip shares E with vanilla's 'rotate right', flip wins while placing a blueprint; rotate right is still available with the on-screen button and middle-click. Both keys can be changed in the game's keybinding settings.

**Select or remove a placed blueprint**

Once a blueprint is placed, select any part of it (a build ghost or a frame) to get two extra buttons:

- **Select whole blueprint** selects every remaining part of that placement, so you can act on it as a group.
- **Remove whole blueprint** (hotkey **X**) cancels every remaining part of that placement, just like vanilla cancel; materials already delivered to frames are dropped.

_NOTE: Only placements made with this version are remembered. Placements made in planning mode or god mode, or that left only one part behind, have nothing to track._

**Change the material of a placed blueprint**

Select any blueprint that has not been started yet, however it was placed (with this mod or with vanilla), and click **Change material** to pick another material for it. This works with several selected blueprints at once, walls and chairs for example: whatever can be made from the chosen material is changed, and the rest is left alone. The menu lists the materials vanilla offers when you place a blueprint. Floors have no material of their own, so for them the menu lists the other floors of the same architect category instead (wood floor, stone tile, carpet and so on), and the floor blueprint is swapped for one of the chosen floor. Floors are grouped to keep the menu short: first by the material they are made from (granite, steel, cloth and so on), then by the architect dropdown they belong to, which for mods with many floors, like Flooring Floors, means the shape or pattern. Pick the material and then the variant from the submenu that opens.

- **Change material of all** appears for blueprints placed with this mod. It also covers every other blueprint of the same kind that was placed together with the selected ones: select one wall to change all the walls of that placement, one chair to change all its chairs.

_NOTE: Frames (parts that are already being built) keep the material they were started with._

**Rename, import & export blueprints**

Once you've created a blueprint, you can right click the blueprint button to rename, remove or export the blueprint. Exported blueprints will be saved in the same location as RimWorlds save games and config files, in a directory called "Blueprints". If a blueprint has been exported, an option to remove and delete the exported blueprint will also appear.
You can import previously exported blueprints by right clicking the 'Create' button, and selecting the blueprint from the list of available blueprints.

_NOTE: While you can import/export blueprints between games, be careful with doing so when a blueprint contains (modded) items that are not available in the current game. If you import a blueprint containing items that are unavailable, an error will pop up, and the offending item will be deleted from the blueprint. I've tried to make sure the rest of the blueprint is still usable, but your results may vary._

### Credits

**Blueprints** was created by **Fluffy** (Karel Kroeze). This version updates it to the
SlavRim Mod SDK and builds it for RimWorld 1.3 to 1.7. The original features are Fluffy's work; this
version adds new functionality and prolongs support of the mod.

- [Original mod on the Steam Workshop](https://steamcommunity.com/sharedfiles/filedetails/?id=708455313)
- [Source code on GitHub](https://github.com/SlavRim/Blueprints)
- [BetterKeybinding](https://github.com/fluffy-mods/BetterKeybinding) by Fluffy, compiled into this mod for the copy key

## Think you found a bug?

Please read [this guide](http://steamcommunity.com/sharedfiles/filedetails/?id=725234314) before creating a bug report,
and then create a bug report [here](https://github.com/SlavRim/Blueprints/issues)

## Older versions

All current and past versions of this mod can be downloaded from [GitHub](https://github.com/SlavRim/Blueprints/releases).

## License

All original code in this mod is licensed under the [MIT license](https://opensource.org/licenses/MIT). Do what you want, but give Fluffy credit.
All original content (e.g. text, imagery, sounds) in this mod is licensed under the [CC-BY-SA 4.0 license](http://creativecommons.org/licenses/by-sa/4.0/).

Parts of the code in this mod, and some of the content may be licensed by their original authors. If this is the case, the original author & license will either be given in the source code, or be in a LICENSE file next to the content. Please do not decompile my mods, but use the original source code available on [GitHub](https://github.com/fluffy-mods/Blueprints/), so license information in the source code is preserved.

Parts of this mod were created by, or derived from works created by;
- Nikita Golubev/Flaticon.com: preview blueprint image ([BY-NC](https://www.flaticon.com/authors/nikita-golubev))

<!-- DESCRIPTION:END -->

## Package pins

- `global.json` and `src/Blueprints.csproj` pin `SlavRim.ModSdk`.
- `.config/dotnet-tools.json` pins `SlavRim.ModTool`.
- Keep them in sync when upgrading.

They are restored from NuGet by default, so no `Directory.Build.props` or manual SDK
import is required.

For local SDK development, copy the SDK repository's `NuGet.config.example` to
`NuGet.config`, pack the packages into `artifacts/local-packages`, and then build.
Delete `NuGet.config` to restore from nuget.org again.

## How the SDK is wired

- `global.json` pins the .NET SDK and the MSBuild SDK package.
- `src/Blueprints.csproj` uses the SDK as its project SDK:
  `<Project Sdk="SlavRim.ModSdk">`.
- `versions.json` defines the supported game versions.
- `Generated/` contains files produced by `rim-mod-tool sync`.

The SDK finds the mod root by walking up to `versions.json`, so no
`Directory.Build.props` or manual import is required.

## Publicized game assemblies

`Assembly-CSharp` is publicized by default with `Krafs.Publicizer`, so internal game
members are available to mod code.

Disable it for a build with:

```powershell
dotnet build src/Blueprints.csproj -p:PublicizeGameAssemblies=false
```

## Prerequisites

- [.NET SDK 10](https://dotnet.microsoft.com/download/dotnet/10.0)
- Optional: an installed game for local references, deployment, and F5.

Restore the CLI once after cloning:

```powershell
dotnet tool restore
```

## Quick start

```powershell
dotnet build src/Blueprints.csproj                  # default version, debug configuration
dotnet build src/Blueprints.csproj -c 1.6_DEBUG     # a specific game version
```

When building the solution directly, pass the configuration explicitly:

```powershell
dotnet build Blueprints.slnx -c 1.7_DEBUG
```

To discover the installed game and generate local paths / IDE launch profiles:

```powershell
dotnet tool run rim-mod-tool setup
```

## Supported versions

<!-- VERSIONS:START -->
| Configuration | Game | Target framework | Reference package |
|---|---|---|---|
| `1.3` / `1.3_DEBUG` | 1.3 | `net48` | `Krafs.Rimworld.Ref 1.3.3389` |
| `1.4` / `1.4_DEBUG` | 1.4 | `net48` | `Krafs.Rimworld.Ref 1.4.3901` |
| `1.5` / `1.5_DEBUG` | 1.5 | `net48` | `Krafs.Rimworld.Ref 1.5.4409` |
| `1.6` / `1.6_DEBUG` | 1.6 | `net48` | `Krafs.Rimworld.Ref 1.6.4871` |
| `1.7` / `1.7_DEBUG` | 1.7 | `net10.0` | `Krafs.Rimworld.Ref 1.7.5028` |
<!-- VERSIONS:END -->