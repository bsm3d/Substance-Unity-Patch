# Substance Unity Patch

Patch for the Adobe Substance 3D for Unity plugin (version of September 2024), made by Benoit Saint-Moulin, [www.bsm3d.com](https://www.bsm3d.com).

Adobe no longer maintains the plugin, and it needed fixes to work with the recent Unity 6 version I use. I fixed it for my own project and share the fixes here, free and non commercial.

The plugin, its binaries and the Substance Engine remain the property of Adobe. You need your own copy of the plugin (Unity Asset Store). This repository is not affiliated with or endorsed by Adobe.

## What it changes

Nine C# files of the plugin are modified:

- Unity 6 API changes: `FindObjectsByType`, `FindFirstObjectByType`, `GetAssetPath(Object)` and the shader property API replace the calls that are obsolete or removed.
- Render pipeline detection (`PluginPipelines.cs`): the pipeline is read lazily from the active pipeline asset, so it works in builds and follows a pipeline or quality level change without a domain reload.
- HDRP: materials created from script are finished through `HDShaderUtils.ResetMaterialKeywords` (called by reflection, so the plugin still has no dependency on HDRP).
- Importer: a new copy of a graph is imported automatically once its first render is done.
- `ISubstanceInput` is marked serializable.

## Screenshots

The menu entries:

![The Tools, BSM, Substance Unity Patch menu](Screenshots/menu_apply_patch.png)

A `.sbsar` rendered in an HDRP project after the patch, and the console line printed once it is applied:

![A sbsar graph rendered on a sphere in HDRP](Screenshots/editor_hdrp_sbsar.png)

![The console line with the author and the links](Screenshots/console_author_line.png)

## Install

`Substance_Unity_Patch_Installer.unitypackage` does not contain the plugin or any complete file of it. It adds an editor tool that edits your own installed copy.

1. Import `Substance_Unity_Patch_Installer.unitypackage` into your project (Assets, Import Package, Custom Package).
2. Import the original Substance 3D for Unity plugin (Package Manager, My Assets).
3. Menu Tools, BSM, Substance Unity Patch, Apply patch.
4. Unity recompiles.

Importing the installer before the plugin is the safe order: the original plugin does not compile on recent Unity versions, and Unity may offer to start in Safe Mode once it is there.

The tool checks all 23 edits before writing anything. If the plugin is another version, it changes nothing. The originals are saved in `SubstanceUnityPatchBackup`, next to `Assets`, and the menu entry Restore original files puts them back. Applying twice is harmless.

From the command line: `-executeMethod BSM.SubstanceUnityPatch.SubstanceUnityPatch.apply_batch` (or `restore_batch`).

The source of the tool is in `Installer`.

The console prints a line with my name and the links to my site and to this repository once the patch is applied.

Unity's own API updater may already have rewritten `GraphicsSettings.renderPipelineAsset` into `GraphicsSettings.defaultRenderPipeline` in the plugin when the graphical editor opened the project. The installer accepts both spellings.

## Tested

Unity 6000.5.10f1, in an empty project. The original plugin does not compile there.

- Batch mode: after the installer (apply, apply again, restore), the nine files are byte for byte the fixed ones (then the originals), and the project compiles without errors.
- Graphical editor: with the broken plugin and the installer already in the project, the menu entries are there and Apply patch applies the 23 fixes. The recompilation then reports no error.

- Runtime: I tested the patched plugin with `.sbsar` files in an HDRP project, and it works. The patch is therefore compatible with Unity 6000.5 (HDRP).

I did not test other Unity versions, URP or builds.

## Licence

The installer contains only short fragments of the Adobe source, needed to locate the edits. Adobe's copyright applies to them, all rights reserved. My changes are shared as is, without warranty.
