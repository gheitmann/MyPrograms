# MyPrograms for MediaPortal 1.39

## Original project

- Original repository: https://svn.code.sf.net/p/mp-plugins/code/trunk/plugins/MyPrograms/
- Original author(s): weaberd
- Licence: No licence file was found in the original repository; all rights remain with the author.
- This repository is an unofficial MediaPortal 1.39 port maintained by the
  Mediaportal-Plugin-Team. All credit for the original work remains with its authors.

MyPrograms (assembly `GUIPrograms.dll`) is a MediaPortal window plugin that
launches applications, emulators and games from inside MediaPortal. It keeps an
application database (`ProgramDatabaseV4.db3`), supports views, favourites,
per-application settings and pre/post launch commands.

This repository is an **unofficial MediaPortal 1.39 port** of MyPrograms 1.0.1.0
(original: MediaPortal 1 plug-ins SVN, `trunk/plugins/MyPrograms`).

## Version and package

| Item | Value |
|---|---|
| Version | **1.0.4.0** (upstream assembly 1.0.1.0) |
| Package | `dist/MyPrograms-1.0.4.0-MP139.mpe1` - 4 payload files, 105.1 KB |
| Plugin | `%Plugins%\Windows\GUIPrograms.dll` - AnyCPU, 351.232 B, .NET Framework 4.7.2 |
| Config | `%Config%\FileDetailContents.xml`, `%Config%\ProgramSettingProfiles.xml`, `%Base%\defaults\ProgramViews.xml` |
| Skins | none - the maintained MediaPortal 1.39 skins own the MyPrograms layouts; the package installs only the plugin, config and defaults |

## Skin ownership

Since 1.0.4.0 the package ships no `%Skin%` files. The maintained MediaPortal 1.39
skins own the MyPrograms layouts (`myprograms.xml`, `DialogFileInfo.xml`); the
layouts follow the 1.39 base class contract (`Common.GUIPlugins.WindowPluginBase`:
facade control 50, layout menubutton 2, sortbutton 3, views menubutton 5; the
plugin binds refresh button 4 and the screenshot image 6). 1.0.3.0 still bundled
generated per-skin copies of the aMPed layout under `Skins/`; they were removed
together with the `%Skin%` manifest entries.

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

<!-- final-verification-screenshots -->
## Screenshots

Curated fullscreen screenshots from the MediaPortal 1.39 end-to-end verification (MyPrograms, x64, 1920x1080, seeded test data):

| Skin | View | Screenshot |
| --- | --- | --- |
| Apollo | Interaction state | ![MyPrograms - Apollo - Interaction state](docs/screenshots/x64-Apollo-interact-02.png) |
| Apollo | Main window | ![MyPrograms - Apollo - Main window](docs/screenshots/x64-Apollo-main-01.png) |
| Ares | Interaction state | ![MyPrograms - Ares - Interaction state](docs/screenshots/x64-Ares-interact-02.png) |
| Ares | Main window | ![MyPrograms - Ares - Main window](docs/screenshots/x64-Ares-main-01.png) |
