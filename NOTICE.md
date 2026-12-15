# NOTICE

MyPrograms (GUIPrograms) for MediaPortal 1.39 is an unofficial community port of
the MyPrograms plugin (version 1.0.1.0).

## Original project

- Name: MyPrograms / GUIPrograms (application and game launcher plugin)
- Source: MediaPortal 1 plug-ins SVN (mp-plugins, `trunk/plugins/MyPrograms`)
- Author: MediaPortal community (plugin author in AssemblyInfo)
- Licence: no licence file in the repository; all rights remain with the authors.

## Changes made for this port

1. `MyPrograms.csproj`: `WindowPlugins` reference (removed in 1.39) replaced by
   `Common.GUIPlugins.dll` (1.39 core window plugins - still contains
   `Common.GUIPlugins.WindowPluginBase`); `Microsoft.DirectX.Direct3D`
   reference replaced by `SharpDX.Direct3D9` + `SharpDX` (the renderer in
   MediaPortal 1.3+ is SharpDX); all other references point to the MediaPortal
   1.39 assemblies; target framework raised from .NET 3.5 to .NET 4.7.2.
2. `GUIPrograms.cs`: `using WindowPlugins;` -> `using Common.GUIPlugins;`;
   `OnShowViews()` no longer overrides a base method (the 1.39
   `WindowPluginBase` handles the Views button itself and calls `SetView`).
3. `GUIProgramInfo.cs`: `using Microsoft.DirectX.Direct3D;` -> `using SharpDX.Direct3D9;`
   (`Util.Picture.Load`/`RenderImage` keep working with the SharpDX `Texture`).
4. `ApplicationItems/appDirBrowse.cs`: `GUIGraphicsContext.DX9Device.PresentationParameters`
   -> `GUIGraphicsContext.PresentationParameters` (the 1.39 device has no
   `PresentationParameters` property; the context exposes a static field).
5. `Properties/AssemblyInfo.cs`: `CompatibleVersion("1.39.0.0", "1.1.6.27644")`
   (old single-argument attribute is rejected by 1.39 as incompatible).
6. New installer package from `MPEI/myprograms-mpei.xmp2` via
   `tools/xmp2_to_template.py`, `MpeIndex`, `tools/package.py`: version
   1.0.1.999, obsolete skin groups (`%Skin%\default`, `%Skin%\defaultWide`) and
   the old skin image wizard parameters removed, PDB entries dropped,
   MediaPortal dependency widened to 1.4.0.0 - 1.999 (warning only).

MediaPortal is a trademark of its respective owners. This port is not affiliated
with or endorsed by the MediaPortal team.
