# Asset Store submission texts: Substance Unity Patch

Draft for the Publisher Portal. Field names and limits change, check them in the portal before pasting.

## Title

Substance Patch for Unity (the portal only accepts "Unity" in the form "for Unity", so the title differs from the repository name)

## Short description

Free editor tool that fixes your own installed copy of the Adobe Substance 3D for Unity plugin so it compiles and runs on recent Unity 6 versions.

## Description

Adobe no longer maintains the Substance 3D for Unity plugin (version of September 2024). On recent Unity 6 versions it stops compiling, and some of its behaviour needs fixing.

Substance Unity Patch is a small editor tool that applies a set of fixes to your own installed copy of the plugin. It does not contain the plugin, its native binaries or the Substance Engine. You import the Adobe plugin first, then run the tool from the menu.

How it works

1. Import the Adobe Substance 3D for Unity plugin into your project.
2. Open Tools, BSM, Substance Unity Patch, Apply patch.
3. Unity recompiles.

The tool checks all 23 edits before writing anything. If your plugin is another version, it changes nothing. The original files are saved in a folder named SubstanceUnityPatchBackup next to Assets, and the menu entry Restore original files puts them back. Running it twice is harmless.

What it fixes in the plugin

- Unity 6 API changes: obsolete calls replaced (object lookup, asset path, shader properties).
- Render pipeline detection: read from the active pipeline asset, so it works in builds and follows a pipeline or quality level change.
- HDRP: materials created from script are finished correctly.
- Importer: a new copy of a graph is imported automatically once its first render is done.
- One serialization fix on a Substance input type.

Free and non commercial. Source and notes: https://github.com/bsm3d/Substance-Unity-Patch

Not affiliated with or endorsed by Adobe. Adobe Substance 3D for Unity and the Substance Engine remain the property of Adobe.

## Key features

- Fixes the Adobe Substance 3D for Unity plugin on recent Unity 6 versions
- Applies to your own installed copy, nothing from the plugin is redistributed
- Checks every edit first, changes nothing on an unexpected plugin version
- Backup of the original files and one-click restore
- Safe to run twice
- Command line entry points for build machines (apply_batch, restore_batch)

## Requirements

- Unity 6 (6000.x), editor only
- The Adobe Substance 3D for Unity plugin, version of September 2024, imported in the project
- No render pipeline requirement for the tool itself

## Tested with

Unity 6000.5.10f1, empty project: the plugin does not compile before the tool, applies and compiles without errors after it. The menu was run in the graphical editor and in batch mode.

Tested at runtime: the patched plugin was used with .sbsar files in an HDRP project and works. Compatible with Unity 6000.5 (HDRP).

Not tested: other Unity versions, URP, builds.

## Release notes, version 1.0.2

- First public release.
- Accepts the files already updated by Unity's automatic API updater.
- The console prints the author line with the links once the patch is applied.

## Tags and keywords

substance, adobe, substance 3d, sbsar, procedural materials, unity 6, patch, fix, editor tool, hdrp, urp

## Category

Tools/Utilities (the portal has no Editor Extensions category).

## Price

Free.

## Publisher and support

- Publisher: Benoit Saint-Moulin
- Website: https://www.bsm3d.com
- Support and issues: https://github.com/bsm3d/Substance-Unity-Patch
- The portal asks for a support email in the publisher profile. It is set there, not in the texts.

## Package

File: Substance_Unity_Patch_Installer.unitypackage in the repository. The portal normally takes the package from the Asset Store Tools window in the Unity editor, which also runs its own validation.

## Images and documentation

- Icon (160x160), card (420x280) and cover (1950x1300) images are made. The screenshots are in the Screenshots folder.
- Documentation: the README.txt inside the package and the README of the repository.
- A screenshot of the console after applying the patch, with the author line, would fit the listing.

## Points the review may raise

- The package contains short fragments of Adobe source code, only to locate the edits. Adobe's copyright applies to them.
- The description states clearly that the plugin is not included and that the tool is not affiliated with Adobe.
