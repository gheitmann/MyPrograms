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
| Version | **1.0.2.0** (upstream assembly 1.0.1.0) |
| Package | `dist/MyPrograms-1.0.2.0-MP139.mpe1` - 8 payload files, 112.3 KB |
| Plugin | `%Plugins%\Windows\GUIPrograms.dll` - AnyCPU, 351.232 B, .NET Framework 4.7.2 |
| Config | `%Config%\FileDetailContents.xml`, `%Config%\ProgramSettingProfiles.xml`, `%Base%\defaults\ProgramViews.xml` |
| Skins | `%Skin%\Titan\{myprograms.xml,DialogFileInfo.xml}`, `%Skin%\DefaultWideHD\{myprograms.xml,DialogFileInfo.xml}` (1920x1080) |

## Port changes

- `WindowPlugins` reference -> `Common.GUIPlugins.dll` (1.39 still ships
  `WindowPluginBase` there); `Microsoft.DirectX.Direct3D` -> `SharpDX.Direct3D9`
  + `SharpDX`; .NET 3.5 -> 4.7.2.
- `using WindowPlugins;` -> `using Common.GUIPlugins;`.
- `OnPageLoad` binds the base view handler to the plugin's `ProgramViewHandler`
  and `SetView` applies the selected view through the plugin's own view
  handling (the 1.39 `WindowPluginBase` calls both from its Views menu).
- `Util.Picture.Load/RenderImage` now run with the SharpDX `Texture` type.
- `GUIGraphicsContext.DX9Device.PresentationParameters` ->
  `GUIGraphicsContext.PresentationParameters`.
- `CompatibleVersion("1.39.0.0", "1.1.6.27644")`.
- 1.39 skin files for Titan and DefaultWideHD replace the obsolete
  `default`/`defaultWide` skin groups; the Views/Layouts buttons (ids 2 and 5)
  are `menubutton` controls as required by the 1.39 base class.
- Installer re-built from the upstream xmp2: version 1.0.2.0, MediaPortal
  dependency 1.4.0.0 - 1.999 (warning only), Force to uninstall on update = no.

## Verification

| Check | Result |
|---|---|
| Build (MSBuild, Build Tools 18, 1.39 x64 references) | 0 errors |
| Clean client x64 / x86 (Titan) | P0 preflight PASS, P1 PASS, P2 PASS, P3 PASS |
| Clean client x64 / x86 (DefaultWideHD) | P0 preflight PASS, P1 PASS, P2 PASS, P3 PASS |
| Functional fixture | `ProgramDatabaseV4.db3` with one APPEXEC application (cmd.exe writing `myprograms_marker.txt`); window 3 lists FixtureApp and ENTER launches it |

Notes:
- Log errors: Titan x64 0, x86 2 (baseline FilterChecker/SQLiteClient); the
  DefaultWideHD runs add the 6 stock DefaultWideHD `videoOverlay.xml` /
  `musicOverlay.xml` type errors that also occur without this plugin.
- Before the data files were in place the constructor threw a
  `TypeInitializationException` (`ProgramViewHandler` copies
  `%Base%\defaults\ProgramViews.xml`; missing file) - with the package's files
  installed the plugin loads cleanly.

Origin and licence: see `NOTICE.md`.
