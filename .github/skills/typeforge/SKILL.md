---
name: typeforge
description: >-
  Regeln für die Arbeit am Projekt ATK.TypeForge: Code-Generator, der aus
  C#-Typen per Reflection TypeScript, PHP, Python und Rust erzeugt. Anwenden bei
  ATK.TypeForge, TypeForge, Generator, IGenerator, SeparatedFiles, OneFile,
  ILanguageRenderer, ITypeNameResolver, Renderer, Command Processor,
  AddCommandProcessor, WebCommandProcessor, T4-Template, .tt, t4,
  BuildFiLeType, BuildFile, GeneratorType, TypeDependencyResolver, Zielsprache,
  neue Sprache, neues Framework, Angular, React, PHP, Python, Rust im
  TypeForge-Kontext.
---

# ATK.TypeForge

Diese Skill beschreibt das Projekt selbst: Aufbau, Pipeline, Erweiterungspunkte und die Stolpersteine, die beim Arbeiten im Repository auftreten.

## Wann aktivieren

- Der Nutzer sagt „ATK.TypeForge", „TypeForge", „Generator", „Renderer", „Command Processor", „Zielsprache", „neue Sprache", „neues Framework", „T4-Template".
- Eine Datei unter `src/ATK.TypeForge/` oder `src/ATK.TypeForge.Tests/` wird geändert.
- Ein neues Zielsprachen-Feature, ein neuer Command-Processor-Framework oder ein neues Template entsteht.
- Ein Test in `ATK.TypeForge.Tests` oder `ATK.TypeForge.Sample` schlägt fehl.

## Was das Projekt ist

`ATK.TypeForge` ist eine .NET-10-Bibliothek (NuGet), die C#-Typen per Reflection liest und daraus Typdateien für vier Zielsprachen erzeugt: TypeScript, PHP, Python und Rust. Der C#-Code bleibt die einzige Quelle; die erzeugten Dateien werden nicht von Hand gepflegt.

| Projekt | Rolle |
|---|---|
| `src/ATK.TypeForge` | Bibliothek: Generator, Renderer, Templates, Tools |
| `src/ATK.TypeForge.Tests` | Unit-Tests mit xUnit |
| `src/ATK.TypeForge.Sample` | Beispiel-Contracts und Generierungstests je Sprache |

## Aufbau der Bibliothek

| Ordner | Inhalt |
|---|---|
| `Generator.cs` | Einstiegspunkt mit `TypeScript`, `Php`, `Python`, `Rust` (jeweils `IGenerator`) |
| `Generators/` | `SeparatedFilesGenerator`, `OneFileGenerator`, `CommandProcessorSelector`, `BuildedSeparatedFiles`, `BuildedZipFile` |
| `Models/` | `GeneratorType`, `GeneratorMember`, `BuildFile`, `BuildFiLeType`, `FileMetadata`, `FileMetadataType`, `CommandProcessorFile`, `CommandProcessorOptions`, `CommandProcessorFramework` |
| `Rendering/` | `ILanguageRenderer`, `ITypeNameResolver`, je Sprache ein Renderer und ein TypeNameResolver, `RustNaming`, `RustMemberResolver` |
| `Templates/` | T4-Templates je Sprache: `SeparatedFiles/` und `CommandProcessor/<Framework>/` |
| `Tools/` | `TypeFileGenerator`, `TypeDependencyResolver`, `TypeNameResolver`, `MetadataHelper`, `DocumentationTools`, `GeneratorTypes/` |

## Pipeline

1. `Generator.<Sprache>` liefert einen `IGenerator`.
2. `OneFile()` oder `SeparatedFiles()` liefert den Generator.
3. `SetInterfaceFilter`, `SetReturnTypeOfCommands`, `SetRequestCommandInterfaceNameForGeneratedCommands`, `AddRangeOfCommandTypesToGenerate`, `AddRangeOfExtraTypesToGenerate` konfigurieren die Auswahl.
4. `AddCommandProcessor().<Framework>()` ergänzt optional den Command Processor (nur `SeparatedFiles`).
5. `GenerateMetadata()` erzeugt `GeneratorType[]` (Reflection + `TypeDependencyResolver`).
6. `Generate([typeof(ICommand<>), typeof(IRequestCommand)])` rendert die Dateien als `FileMetadata`.
7. `Build("output")` erzeugt `BuildedSeparatedFiles` mit `BuildFile`-Liste; `Save(clearDestinationFolder)` schreibt, `ToZip()` packt.

`OneFile` endet bei `GenerateString()` mit `TransformedText`, `Save(directory, fileName)` oder `ToZip(fileName)`.

## Renderer-Vertrag

`ILanguageRenderer` kapselt alles Sprachspezifische. Wichtige Mitglieder:

- `FileExtension`, `FileEncoding`, `FolderExportFileName`, `IndexFileName`
- `GeneratesFolderExportForRootFolder`, `RequiresFolderExportForIntermediateFolders` (Rust: `false`/`true`)
- `GetFileName(typeName)` (Rust: snake_case)
- `RenderFileHeader`, `RenderWarning`, `RenderNamespace`, `RenderNamespacePath`
- `RenderCommandInterface`, `RenderEnum`, `RenderCommand`, `RenderClass`, `RenderInterface`, `RenderImports`
- `RenderFolderExport`, `RenderIndex`
- `SupportsCommandProcessor`, `RenderCommandProcessor(options, requestCommandInterfaceName)`

Die Default-Implementierungen im Interface sind Absicht: neue Renderer müssen nur überschreiben, was sie brauchen.

## Neue Zielsprache ergänzen

1. `Rendering/<Sprache>Renderer.cs` und `<Sprache>TypeNameResolver.cs` anlegen.
2. `Generators/<Sprache>/<Sprache>Generator.cs` anlegen (`OneFile()`/`SeparatedFiles()` mit dem Renderer).
3. `Generator.cs` um die Eigenschaft erweitern.
4. Templates unter `Templates/<Sprache>/SeparatedFiles/` anlegen und mit `t4` vorverarbeiten.
5. Templates in `ATK.TypeForge.csproj` eintragen (siehe unten).
6. Tests in `ATK.TypeForge.Tests` (`<Sprache>GeneratorTests`, `<Sprache>TypeNameResolverTests`) und `ATK.TypeForge.Sample` (`<Sprache>GenerationTests`).
7. Doku: `docs/<sprache>.md` und `docs/<sprache>.de.md`, README-Tabellen, User Story, ADR, Glossar, Copilot-Vault.

## Neuen Command-Processor-Framework ergänzen

1. `CommandProcessorFramework` um den Wert erweitern.
2. `ICommandProcessorSelector` und `CommandProcessorSelector` um die Methode erweitern (`Angular()`, `React()`, `Php()`, `Python()`, `Rust()` als Muster).
3. `RenderCommandProcessor` im zuständigen Renderer um den Zweig erweitern; Dateien als `CommandProcessorFile` zurückgeben.
4. Templates unter `Templates/<Sprache>/CommandProcessor/<Framework>/` anlegen, `t4` laufen lassen, in `ATK.TypeForge.csproj` eintragen.
5. Tests in `CommandProcessorTests` und in den Sample-Generierungstests.
6. Doku: Abschnitt in `docs/<sprache>.md` und `.de.md`, User Story, ADR, Glossar-Eintrag `Command Processor`.

Regeln für Command Processoren:

- Der Name des Command-Interface folgt `SetRequestCommandInterfaceNameForGeneratedCommands`.
- Die Command-URL wird zur Laufzeit konfiguriert; der Generator entscheidet kein Environment.
- Die Dateien beginnen mit `Delivered by ATK.TypeForge. Changes are overwritten when the types are regenerated.`
- Der Name ist `WebCommandProcessor` (ADR-0009), nicht `CommandProcessor`.
- Fehlerklassen heißen einheitlich `WebCommandException` — außer in React, dort `Error` mit `status` und `body`.
- `CommandProcessorFile.TypeName` setzen, wenn der Dateiname nicht dem Typnamen entspricht (z. B. `web_command_processor.rs` → `WebCommandProcessor`).

## T4-Templates

Die `.tt`-Dateien werden mit `dotnet-t4` vorverarbeitet; die erzeugten `.cs`-Dateien sind eingecheckt und werden mitgepflegt.

```powershell
cd src\ATK.TypeForge\Templates\<Sprache>\<Ordner>
t4 <Name>.tt -c ATK.TypeForge.Templates.<Sprache>.<Ordner>.<Name> -o <Name>.cs
```

- Zu jedem Template gehört eine `<Name>Ext.cs` mit den Parametern (z. B. `RequestCommandInterfaceName`).
- In `ATK.TypeForge.csproj` stehen zwei Einträge je Template: `<None Update="...tt">` mit `LastGenOutput` und `Generator`, und `<Compile Update="...cs">` mit `DesignTime`, `AutoGen`, `DependentUpon`.
- Die `.csproj` nutzt CRLF; neue Einträge im gleichen Stil und mit gleichem Zeilenende einfügen.
- Template-Code nutzt `this.Write(...)`; `TransformText()` wird im Renderer mit `.Trim()` oder `.Trim() + "\n"` aufgerufen — Zeilenenden im Ergebnis prüfen.

## Stolpersteine

- **`BuildFiLeType`** ist historisch falsch geschrieben (großes L) und bleibt so; nicht „korrigieren".
- **Namenskollisionen:** `SeparatedFilesGeneratorWithRenderedTypes.PreventNameCollision` hängt `_1`, `_2` an; `Name` und `FileName` werden gemeinsam angepasst.
- **`RenderIndex` vs. `RenderFolderExport`:** Command-Processor-Dateien werden von `RenderIndex` exportiert und von `RenderFolderExport` ausgelassen.
- **Rust:** `GeneratesFolderExportForRootFolder = false`, `RequiresFolderExportForIntermediateFolders = true`, Dateinamen snake_case über `RustNaming.ToSnakeCase`, `TypeName` für den Export in `lib.rs`.
- **Python:** Paketpfade in Kleinschreibung, `__init__.py` als Ordner-Export und Index.
- **PHP:** `declare(strict_types=1);` im `RenderFileHeader`, `index.php` je Ordner, `autoload.php` als Index.
- **Zeilenenden:** Textdateien in LF (`.gitattributes`), `.csproj` in CRLF. Die Git-Warnung „LF will be replaced by CRLF" ist bei Textdateien normal.
- **Kein `Co-authored-by`-Trailer** in Commits; Commit und Push sind getrennte Freigaben (Skill `git`).
- **Doku-Regeln** stehen in der Skill `dokumentation-vault`; der Haupt-Vault ist `Documentation/ObsidianVault/`, nicht der Copilot-Vault.

## Tests und Prüfung

```powershell
dotnet build
dotnet test
```

- `ATK.TypeForge.Tests` prüft Generator, Renderer, TypeNameResolver, Command Processoren, ZIP-Export.
- `ATK.TypeForge.Sample` prüft die Generierung gegen die Beispiel-Contracts in `Contracts/Commands.cs` und `Contracts/Models.cs`.
- Erzeugte Dateien zusätzlich in der Zielsprache prüfen: `tsc --strict` (TypeScript), `php -l` (PHP), `python -m py_compile` (Python), `cargo check` und `cargo clippy --all-targets -- -D warnings` (Rust).
- Für Laufzeittests der Command Processoren die generierten Dateien in ein temporäres Projekt außerhalb des Repositories legen und danach löschen.

## Prüfliste

- [ ] `dotnet build` und `dotnet test` grün
- [ ] Neue Templates mit `t4` vorverarbeitet und in `ATK.TypeForge.csproj` eingetragen
- [ ] Tests für das neue Verhalten in `ATK.TypeForge.Tests` und ggf. `ATK.TypeForge.Sample`
- [ ] Erzeugte Dateien in der Zielsprache geprüft
- [ ] `docs/<sprache>.md` und `docs/<sprache>.de.md` ergänzt, README-Tabellen aktuell
- [ ] User Story, ADR, Glossar und Copilot-Vault gepflegt
- [ ] Keine Änderung an bestehenden ADRs (neues ADR mit nächster Nummer)
- [ ] Kein `Co-authored-by`-Trailer, kein `.obsidian/` im Commit
