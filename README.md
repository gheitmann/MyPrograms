# MyPrograms for MediaPortal 1.39

MyPrograms (assembly `GUIPrograms.dll`) is a MediaPortal window plugin that
launches applications, emulators and games from inside MediaPortal. It keeps an
application database (`ProgramDatabaseV4.db3`), supports views, favourites,
per-application settings and pre/post launch commands.

This repository is an **unofficial MediaPortal 1.39 port** of MyPrograms 1.0.1.0
(original: MediaPortal 1 plug-ins SVN, `trunk/plugins/MyPrograms`).

## Version and package

| Item | Value |
|---|---|
| Version | **1.0.1.999** (upstream assembly 1.0.1.0) |
| Package | `dist/MyPrograms-1.0.1.999-MP139.mpe1` - 4 payload files, 108.7 KB |
| Plugin | `%Plugins%\Windows\GUIPrograms.dll` - AnyCPU, 356.352 B, .NET Framework 4.7.2 |
| Config | `%Config%\FileDetailContents.xml`, `%Config%\ProgramSettingProfiles.xml`, `%Base%\defaults\ProgramViews.xml` |

## Port changes

- `WindowPlugins` reference -> `Common.GUIPlugins.dll` (1.39 still ships
  `WindowPluginBase` there); `Microsoft.DirectX.Direct3D` -> `SharpDX.Direct3D9`
  + `SharpDX`; .NET 3.5 -> 4.7.2.
- `using WindowPlugins;` -> `using Common.GUIPlugins;`; `OnShowViews()` no longer
  overrides (the 1.39 base class calls `SetView` itself).
- `Util.Picture.Load/RenderImage` now run with the SharpDX `Texture` type.
- `GUIGraphicsContext.DX9Device.PresentationParameters` ->
  `GUIGraphicsContext.PresentationParameters`.
- `CompatibleVersion("1.39.0.0", "1.1.6.27644")`.
- Installer re-built from the upstream xmp2: version 1.0.1.999, obsolete
  `Skin`/`DefaultWide` groups + old wizard images removed, MediaPortal
  dependency 1.4.0.0 - 1.999 (warning only).

## Verification

| Check | Result |
|---|---|
| Build x64 / x86 (MSBuild, Build Tools 18) | 0 errors (12 / 14 warnings) |
| Client x64 | `GUIPrograms.dll file version: 1.0.1.0`, `ProgramDatabase opened`, loaded without errors (580 ms) |
| Client x86 | same, loaded without errors (647 ms) |
| Package install (x64) | 8 files written (plugin, 2 config XML, defaults\ProgramViews.xml); plugin loads and creates `data\database\ProgramDatabaseV4.db3` |

Notes:
- The upstream package only ships skin files for the old `default`/`defaultWide`
  skins; both no longer exist in 1.39. The plugin loads without them, but a
  skin's own `myprograms.xml` is needed to display the window nicely.
- Before the data files were in place the constructor threw a
  `TypeInitializationException` (`ProgramViewHandler` copies
  `%Base%\defaults\ProgramViews.xml`; missing file) - with the package's files
  installed the plugin loads cleanly.

Origin and licence: see `NOTICE.md`.
