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
   `OnPageLoad` assigns the 1.39 base view handler (`handler = ViewHandler`) and
   `SetView` routes the Views menu selection through the plugin's own view
   handling; `OnShowViews` uses the same shared `ApplyView` helper.
3. `GUIProgramInfo.cs`: `using Microsoft.DirectX.Direct3D;` -> `using SharpDX.Direct3D9;`
   (`Util.Picture.Load`/`RenderImage` keep working with the SharpDX `Texture`).
4. `ApplicationItems/appDirBrowse.cs`: `GUIGraphicsContext.DX9Device.PresentationParameters`
   -> `GUIGraphicsContext.PresentationParameters` (the 1.39 device has no
   `PresentationParameters` property; the context exposes a static field).
5. `Properties/AssemblyInfo.cs`: `CompatibleVersion("1.39.0.0", "1.1.6.27644")`
   (old single-argument attribute is rejected by 1.39 as incompatible).
6. New installer package from `MPEI/myprograms-mpei.xmp2` via
   `tools/xmp2_to_template.py`, `MpeIndex`, `tools/package.py`: version
   1.0.2.0, obsolete skin groups (`%Skin%\default`, `%Skin%\defaultWide`)
   replaced by 1920x1080 skin files for `%Skin%\Titan` and
   `%Skin%\DefaultWideHD` (Views/Layouts buttons use the 1.39 `menubutton`
   control type), old skin image wizard parameters removed, PDB entries
   dropped, Force to uninstall on update = no, MediaPortal dependency widened
   to 1.4.0.0 - 1.999 (warning only).

MediaPortal is a trademark of its respective owners. This port is not affiliated
with or endorsed by the MediaPortal team.
