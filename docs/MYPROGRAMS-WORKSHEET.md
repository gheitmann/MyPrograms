# MyPrograms 1.0.1.0 — Port-Worksheet (MediaPortal 1.39)

## Quelle

| | |
|---|---|
| Repo | MediaPortal-1-Plugins-SVN `trunk/plugins/MyPrograms` (lokaler Checkout `mp-sources/MyPrograms`) |
| Aufbau | `GUIPrograms\` (Plugin, 5.220 Zeilen), `Configuration\` (WinForms-Setup), `GUIPrograms.Base\` (XML-Daten + alte Skin-Dateien), `MPEI\myprograms-mpei.xmp2` |
| Abhaengigkeiten | alt: WindowPlugins.dll, Microsoft.DirectX.Direct3D, .NET 3.5 |

## Buildhuerden und Fixes

1. `WindowPlugins`-Referenz entfernt (in 1.39 nicht vorhanden) -> `Common.GUIPlugins.dll` (enthaelt `Common.GUIPlugins.WindowPluginBase` mit identischer API: `facadeLayout`, `handler`, `btnViews`, `SetView`, ...). `using WindowPlugins;` -> `using Common.GUIPlugins;`.
2. `error CS0115: OnShowViews()` - 1.39-Basisklasse ruft es nicht mehr auf (behandelt den Views-Button selbst per `SetView`) -> `override` entfernt.
3. `Microsoft.DirectX.Direct3D` -> `SharpDX.Direct3D9` + `SharpDX`-Referenzen; `using` getauscht. `Util.Picture.Load`/`RenderImage` gibt/gibt es in 1.39 mit SharpDX-`Texture` identisch.
4. `CS0012 ComObject nicht referenziert` -> SharpDX-Referenz ergaenzt.
5. `Device.PresentationParameters` gibt es in SharpDX nicht -> `GUIGraphicsContext.PresentationParameters` (statisches Feld in 1.39).
6. Laufzeit: `tagged as incompatible` -> `CompatibleVersion("1.39.0.0", "1.1.6.27644")`.
7. Laufzeit: `Aufrufziel hat einen Ausnahmefehler verursacht` bei SetupForm/GUIPrograms -> `ProgramViewHandler()` kopiert `%Base%\defaults\ProgramViews.xml` (File.Copy ausserhalb Try/Catch). Daten aus dem Paket muessen installiert sein (data\FileDetailContents.xml, ProgramSettingProfiles.xml, defaults\ProgramViews.xml).
8. `MpeIndex` NRE in `FileItem.get_ZipFileName` -> alte Skin-Gruppen (`%Skin%\default`, `defaultWide`) raus, alle `ValueType=File`-Wizard-Parameter (alte Skin-Grafiken) geleert, leere Gruppen raus, PDBs raus.

## Tests

| Lauf | Ergebnis |
|---|---|
| Build x64 / x86 | 0 Fehler (12/14 Warnungen), `GUIPrograms.dll` AnyCPU 356.352 B |
| x64 Client | `file version: 1.0.1.0`, `ProgramDatabase opened`, `End loading` 579,8 ms, keine Fehler |
| x86 Client | dito, 647,1 ms, keine Fehler |
| Paketinstall x64 | 8 Dateien geschrieben (DLL, 2 Config-XMLs, defaults\ProgramViews.xml), erneut geladen ohne Fehler, `data\database\ProgramDatabaseV4.db3` angelegt |

Hinweis: Fuer 1.39-Skins liegt kein `myprograms.xml` bei (Upstream nur default/defaultWide, die es in 1.39 nicht mehr gibt). Plugin laedt ohne, Fenster braucht Skin-XML.

## Paket

`tools/xmp2_to_template.py` (Version 1.0.1.999, MP-Dependency 1.4.0.0-1.999 WarnOnly, Skin-Gruppen + Bilder raus),
MpeIndex `installable=4`, `package.py` -> 4 Dateien, 108.690 B, SHA-256
`ab4e1048f286590dbf574b699a7da814fa295504e87f1b12b857dd9262cb40e7`.
