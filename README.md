# Input System Backport

Hollow Knight mod that backports the new Unity Input System to Hollow Knight 1.5.78.11833. Until the modding API is updated for 1.5.12459 and https://github.com/hk-modding/api/pull/164 is finished, this should allow broader controller support for modded Hollow Knight. Note: this will only *replace* the old Unity Input System if it is activated on boot i.e. the Native Controller Input option in Hollow Knight settings is off, otherwise it does nothing.

For context: my use case for this is to use a wired Nintendo Switch Pro Controller on MacOS, which only works with this new Input System.

## Installation

After setting up https://github.com/hk-modding/api or https://github.com/TheMulhima/Lumafly, just put the mod files into `<hollow knight directory>/hollow_knight_Data/Managed/Mods`. After initial mod installation **the game will close on first boot, THIS IS INTENTIONAL**. The mod needs to change the `globalgamemanagers` file to enable the new Input System, which requires a restart of the game. To steer users into doing that, the mod shuts down the game on first launch, which should hopefully make the user retry launching it, which should load the correctly next time.

## Building

1. Install either https://github.com/hk-modding/api or https://github.com/TheMulhima/Lumafly and enable mods, so that the `Assembly-CSharp.dll` is patched
2. Copy over `<hollow knight directory>/hollow_knight_Data/Managed` to `HollowKnightManaged` in this directory or change `HollowKnightRefs` in the `InputSystemBackport.csproj` file
3. Run
```
dotnet publish -c Release
```
4. Collect `InputSystemBackport.dll` and `InputSystemBackport.pdb` from `bin/Release/net472/publish/` and the blobs from the root of this directory into a folder structure like:
```
InputSystemBackport
├-─ globalgamemanagers.linux
├── globalgamemanagers.macos
├── globalgamemanagers.windows
├── InputSystemBackport.dll
├── InputSystemBackport.pdb
├── Unity.InputSystem.dll
```

## Blobs

It is bad form to put blobs in an open source repository, but it is even worse form to do so without any explanation of where they came from. So this will briefly explain how I got them. For the full story, see [DEVELOPMENT_STORY.md](DEVELOPMENT_STORY.md).

- `Unity.InputSystem.dll` - I took this from the `Managed` folder by building the InputDeviceTester sample from https://github.com/Unity-Technologies/InputSystem/releases/download/1.6.3/InputDeviceTester-1.6.3.unitypackage with Unity 2019.4.31f1 and the Input System 1.12.0 package downloaded from the Unity package manager.
- `globalgamemanagers.*` - taken from each respective platform's depot on Steam for Hollow Knight 1.5.78.11833 with the only modification being PlayerSettings' `activateInputHandler` changed from 0 (old Input System) to 2 (new Input system).

## Development story

While the end result is really nothing special, it took an unexpectedly insane amount of work to get done. What I had to do to get it work can be read in a quite lengthy story in [DEVELOPMENT_STORY.md](DEVELOPMENT_STORY.md). If you are technically minded and have 20 minutes, I would recommend looking through it, seeing as that took 2/6 days of the time I spent on this :).

## Development references

In the process of making this mod, I had to use a bunch of techniques and small steps to get to the goal. Some composable steps that I think I may need in the future are included here. This is mostly for me, but someone else may find certain parts of this useful.

### C# snippet

This gets a reference to a member of a class. The `BindingFlags` are required for private static ones.

```c#
List<InputDeviceManager> deviceManagers = (List<InputDeviceManager>)typeof(InControl.InputManager)
    .GetField("deviceManagers", BindingFlags.NonPublic | BindingFlags.Static)
    .GetValue(null);
```

### Steam filtering and downloading downloading

Open the Steam console with URI steam://open/console.
Get app and depot ID from https://steamdb.info. Optionally, get a manifest ID.
Downloads are in `Steam\steamapps\content\app_<app_id>\depot_<depot_id>`

In the console:
```
sDepotDownloadFileFilter "<filter>" # filtering, can take wildcards, paths string checked as listed in the file list on steamdb (or more internally, manifest)
download_depot <app_id> <depot_id> <manifest_id>
```

### Fetch symbols for Unity Engine

```sh
symchk /s srv*c:\Symbols*http://symbolserver.unity3d.com/ UnityPlayer.dll
```

### UABEA

In order to make https://github.com/nesrak1/UABEA work for newer games, replace `classdata.tpk` with one from https://github.com/AssetRipper/Tpk.

### Unity game log location

- Windows `%USERPROFILE%\AppData\LocalLow\CompanyName\ProductName\Player.log`
- MacOS `~/Library/Logs/Company Name/Product Name/Player.log`
- Linux `~/.config/unity3d/CompanyName/ProductName/Player.log`

## Useful links

A collection of useful links, mostly referenced in the development story. Non labeled links used specifically so part of the URL can be searched in a rendered view.

- https://github.com/hk-modding/api - the actual modding API this was built upon
- https://prashantmohta.github.io/ModdingDocs/Hooks/onhooks.html - some very good documentation with examples on how to use MonoMod hooks
- https://github.com/dnSpy/dnSpy - C# decompiler and editor used throughout the whole development of this
- http://symbolserver.unity3d.com/ - Unity symbol server
- https://github.com/nesrak1/UABEA - Unity Asset Bundle Extractor Avalonia, a tool that allows extracting and editing Unity asset bundles
- https://github.com/AssetRipper/Tpk - compressed type trees that can be used with UABEA for newer versions of Unity games
- https://steamdb.info/app/367520/depots/ - source of various Steam IDs, the specific link is for Hollow Knight
