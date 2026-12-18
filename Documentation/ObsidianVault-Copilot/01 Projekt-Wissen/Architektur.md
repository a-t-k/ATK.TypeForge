---
tags:
  - copilot
  - projekt-wissen
  - architektur
stand: 2026-12-18
---

## Überblick

`ATK.TypeForge` ist eine .NET-10-Bibliothek, die C#-Typen per Reflection ausliest und daraus TypeScript-, PHP-, Python- oder Rust-Code erzeugt. Zwei Modi: `SeparatedFiles` (eine Datei je Typ plus `api.ts`/`index.php`/`__init__.py`/`mod.rs` je Ordner und `index.ts`/`autoload.php`/`__init__.py`/`lib.rs`) und `OneFile` (alles in einer Datei). Die Pipeline ist sprachneutral, die Ausgabe steuert ein `ILanguageRenderer`.

## Aufbau

- `Generator` → `IGenerator` (`TypeScriptGenerator`, `PhpGenerator`, `PythonGenerator`, `RustGenerator`) → `OneFile()` oder `SeparatedFiles()`
- `OneFileGenerator` / `SeparatedFilesGenerator`: Konfiguration, `GenerateMetadata()`
- `*WithMetaData`: rendert über `ILanguageRenderer` (T4-Templates unter `Templates/TypeScript/SeparatedFiles/**/*.tt`, `Templates/Php/SeparatedFiles/**/*.tt`, `Templates/Python/SeparatedFiles/**/*.tt` und `Templates/Rust/SeparatedFiles/**/*.tt`, zur Buildzeit in `.cs` umgewandelt)
- `SeparatedFilesGeneratorWithRenderedTypes`: `PreventNameCollision()`, `Build()`; Folder-Export und Index kommen aus dem Renderer
- `BuildedSeparatedFiles.Save()`: schreibt Dateien mit der Kodierung des Renderers, optional Ordner leeren; `ToZip()` liefert ein `BuildedZipFile`
- `BuildedZipFile`: ZIP-Export im Speicher (`EntryNames`, `ToArray()`, `Save(pfad)`, `Save(stream)`); Einträge mit relativen Pfaden und `/` als Trennzeichen
- `Rendering/ILanguageRenderer`, `Rendering/TypeScriptRenderer`, `Rendering/PhpRenderer`, `Rendering/PythonRenderer`, `Rendering/RustRenderer`: sprachspezifische Ausgabe
- `Generators/CommandProcessorSelector`: `AddCommandProcessor().Angular()` auf dem TypeScript-Generator liefert `webCommandProcessor.ts`, `base.http.ts` und `config.ts` im Wurzelordner als `BuildFiLeType.CommandProcessor`; die Command-URL liest `AppConfig` zur Laufzeit aus einer Konfiguration des Konsumenten (`provideAppConfig(url)`, Standard `assets/config.json`). `AddCommandProcessor().React()` auf dem TypeScript-Generator liefert `webCommandProcessor.ts`, `config.ts` und `useWebCommand.ts` im Wurzelordner als `BuildFiLeType.CommandProcessor`; `WebCommandProcessor` nutzt ohne Client `fetch` und optional einen `WebCommandHttpClient`, die Command-URL kommt aus `configureCommands`, `loadCommandConfig` oder dem `CommandProvider`-Context, Fehler sind `Error` mit `status` und `body`. `AddCommandProcessor().Php()` auf dem PHP-Generator liefert `WebCommandProcessor.php` und `WebCommandException.php`; der Konstruktor nimmt die Command-URL und optional einen PSR-18-Client mit PSR-17-Factories, ohne Client nutzt `execute` `ext-curl`. `AddCommandProcessor().Python()` auf dem Python-Generator liefert `WebCommandProcessor.py`; der Konstruktor nimmt die Command-URL und optional einen HTTP-Client, ohne Client nutzt `execute` `urllib.request`, `execute_async` braucht einen asynchronen Client. `AddCommandProcessor().Rust()` auf dem Rust-Generator liefert `web_command_processor.rs` mit `WebCommandProcessor` und `WebCommandException`; `execute` und `execute_async` nutzen `reqwest` und geben `Result<T, WebCommandException>` zurück
- `Rendering/ITypeNameResolver`, `Rendering/TypeScriptTypeNameResolver`, `Rendering/PhpTypeNameResolver`, `Rendering/PythonTypeNameResolver`, `Rendering/RustTypeNameResolver`: Typ-Mapping-Strategie
- `Tools/TypeDependencyResolver`: rekursive Abhängigkeitsauflösung (Properties, Basisklasse, Interfaces; Methoden/Fields standardmäßig aus)
- `Tools/TypeNameResolver`: C#-Typ → TypeScript-Name (von `TypeScriptTypeNameResolver` genutzt)
- `Tools/MetadataHelper`, `Tools/GeneratorTypes/*`: `GeneratorType`-Metadaten, erhalten den `ITypeNameResolver`
- `Tools/DocumentationTools`: XML-Doku aus der Assembly-XML

## Wichtige Fakten

- Ziel-Framework `net10.0`, Version `01.01.09`, `GeneratePackageOnBuild=True`
- Tests: xUnit, 102 Tests in `ATK.TypeForge.Tests`, 32 Tests in `ATK.TypeForge.Sample`, alle grün (Stand 2026-12-18)
- `CommandInterface.RequestCommandInterfaceName` ist Instanzzustand; Generatoren halten ihren eigenen Namen
- `TypeDependencyResolver` ignoriert Werttypen, `Guid`, `DateTime`, `DateOnly`, `TimeSpan`, `DateTimeOffset`, `Nullable`, Sammlungen und `System.*`-Typen; Structs werden wie Klassen behandelt
- `GeneratorTypeKind`: `Interface`, `Enum`, `Class`, `CommandClass`
- `OneFileGeneratorWithMetaData.GenerateString()` rendert `Enum`, `CommandClass`, `Class` und `Interface`
- `SeparatedFilesGeneratorWithMetaData.Generate()` rendert `Class` und `Interface`
- Importpfade nutzen die kollisionsbereinigten Dateinamen aus `FileMetadata`
- `ClassGeneratorType.GetInterfaceNames` nutzt den `ITypeNameResolver` für generische Interfaces
- `TypeNameResolver.Resolve` bildet `object[]` → `any[]`, `Dictionary<K,V>` → `{ [key: K]: V }`, `DateOnly`/`TimeSpan`/`DateTimeOffset` → `string` ab
- `BuildFiLeType`: `GeneratedSource`, `FolderExportFile`, `IndexFile`
- `ImportDependency`: `Name`, `Path`, `Namespace`, `CurrentNamespace`, `ModuleName`, `IsSameNamespace`
- `ILanguageRenderer.RenderNamespacePath` bildet den Namensraum auf den Ordnerpfad ab; `RenderIndex` erhält zusätzlich die Dateien im Wurzelordner
- `ATK.TypeForge.Sample` ist ein Testprojekt, das die generierten TypeScript-, PHP-, Python- und Rust-Dateien prüft; die TypeScript-Ausgabe wurde mit `tsc --strict` geprüft, die PHP-Ausgabe mit `php -l` und einem Laufzeit-Smoke-Test unter PHP 8.4.29, die Python-Ausgabe mit `python -m py_compile`, Import und `json.dumps(command.to_dict())` unter Python 3.12.10; die Rust-Ausgabe ist noch nicht mit `cargo check` geprüft, weil lokal keine Rust-Toolchain installiert ist
- PHP-Zielversion ist 8.4 oder neuer (Property Hooks in Interfaces); PHP-Dateien werden ohne BOM geschrieben
- Python-Zielversion ist 3.10 oder neuer (`dataclass(slots=True, kw_only=True)`, `T | None`); Python-Dateien werden ohne BOM geschrieben
- `PhpRenderer.RenderFolderExport` sortiert `require_once` topologisch (Basisklasse und Interfaces zuerst)
- `PythonRenderer.RenderFolderExport` und `RenderIndex` erzeugen relative Importe; bei gleichem Namen für Folder-Export und Index (`__init__`) wird im Wurzelordner nur der Index geschrieben
- Rust-Zielversion ist Edition 2021 oder neuer; der Konsument braucht `serde` (Feature `derive`), `serde_json` und `serde_repr`; Rust-Dateien werden ohne BOM geschrieben
- `RustRenderer` setzt `GeneratesFolderExportForRootFolder = false` und `RequiresFolderExportForIntermediateFolders = true`; `ILanguageRenderer` hat dafür Default-Member, damit TypeScript, PHP und Python unverändert bleiben
- `RustRenderer.GetFileName` und `RenderNamespacePath` nutzen `RustNaming.ToSnakeCase`; `RustMemberResolver` sammelt Eigenschaften inklusive Basisklassen für das Übernehmen der Vererbung
- `SeparatedFilesGeneratorWithRenderedTypes` erzeugt `mod.rs` auch für Zwischenordner ohne eigene Typen und `pub mod` für Unterordner; `BuildedSeparatedFiles.Save` legt die Ordner je Build-Datei an
- `BuildFiLeType.CommandProcessor` und `FileMetadataType.CommandProcessor` kennzeichnen die Dateien des Command Processors; `TypeScriptRenderer.RenderIndex` exportiert sie, `RenderFolderExport` lässt sie aus
- `ILanguageRenderer.SupportsCommandProcessor` und `RenderCommandProcessor` liefern die Dateien; `CommandProcessorFile.TypeName` setzt den exportierten Typnamen bei snake_case-Dateinamen (`web_command_processor.rs` → `WebCommandProcessor`)
- `OneFileGeneratorWithMetaData` überspringt das generische Command-Interface-Duplikat
- `IOneFileGeneratorWithMetaData.ToZip(dateiname)` und `BuildedSeparatedFiles.ToZip()` liefern ein `BuildedZipFile`