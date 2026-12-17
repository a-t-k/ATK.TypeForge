---
tags:
  - copilot
  - projekt-wissen
  - architektur
stand: 2026-12-17
---

## Überblick

`ATK.TypeForge` ist eine .NET-10-Bibliothek, die C#-Typen per Reflection ausliest und daraus TypeScript-Code erzeugt. Zwei Modi: `SeparatedFiles` (eine Datei je Typ plus `api.ts` je Ordner und `index.ts`) und `OneFile` (alles in einer Datei). Die Pipeline ist sprachneutral, die Ausgabe steuert ein `ILanguageRenderer`.

## Aufbau

- `Generator` → `IGenerator` (`TypeScriptGenerator`) → `OneFile()` oder `SeparatedFiles()`
- `OneFileGenerator` / `SeparatedFilesGenerator`: Konfiguration, `GenerateMetadata()`
- `*WithMetaData`: rendert über `ILanguageRenderer` (TypeScript: T4-Templates unter `Templates/TypeScript/SeparatedFiles/**/*.tt`, zur Buildzeit in `.cs` umgewandelt)
- `SeparatedFilesGeneratorWithRenderedTypes`: `PreventNameCollision()`, `Build()`; Folder-Export und Index kommen aus dem Renderer
- `BuildedSeparatedFiles.Save()`: schreibt Dateien, optional Ordner leeren
- `Rendering/ILanguageRenderer`, `Rendering/TypeScriptRenderer`: sprachspezifische Ausgabe
- `Rendering/ITypeNameResolver`, `Rendering/TypeScriptTypeNameResolver`: Typ-Mapping-Strategie
- `Tools/TypeDependencyResolver`: rekursive Abhängigkeitsauflösung (Properties, Basisklasse, Interfaces; Methoden/Fields standardmäßig aus)
- `Tools/TypeNameResolver`: C#-Typ → TypeScript-Name (von `TypeScriptTypeNameResolver` genutzt)
- `Tools/MetadataHelper`, `Tools/GeneratorTypes/*`: `GeneratorType`-Metadaten, erhalten den `ITypeNameResolver`
- `Tools/DocumentationTools`: XML-Doku aus der Assembly-XML

## Wichtige Fakten

- Ziel-Framework `net10.0`, Version `01.01.09`, `GeneratePackageOnBuild=True`
- Tests: xUnit, 42 Tests in `ATK.TypeForge.Tests`, 6 Tests in `ATK.TypeForge.Sample`, alle grün (Stand 2026-12-17)
- `CommandInterface.RequestCommandInterfaceName` ist Instanzzustand; Generatoren halten ihren eigenen Namen
- `TypeDependencyResolver` ignoriert Werttypen, `Guid`, `DateTime`, `DateOnly`, `TimeSpan`, `DateTimeOffset`, `Nullable`, Sammlungen und `System.*`-Typen; Structs werden wie Klassen behandelt
- `GeneratorTypeKind`: `Interface`, `Enum`, `Class`, `CommandClass`
- `OneFileGeneratorWithMetaData.GenerateString()` rendert `Enum`, `CommandClass`, `Class` und `Interface`
- `SeparatedFilesGeneratorWithMetaData.Generate()` rendert `Class` und `Interface`
- Importpfade nutzen die kollisionsbereinigten Dateinamen aus `FileMetadata`
- `ClassGeneratorType.GetInterfaceNames` nutzt den `ITypeNameResolver` für generische Interfaces
- `TypeNameResolver.Resolve` bildet `object[]` → `any[]`, `Dictionary<K,V>` → `{ [key: K]: V }`, `DateOnly`/`TimeSpan`/`DateTimeOffset` → `string` ab
- `BuildFiLeType`: `GeneratedSource`, `FolderExportFile`, `IndexFile`
- `ImportDependency`: `Name`, `Path`
- `ATK.TypeForge.Sample` ist ein Testprojekt, das die generierten TypeScript-Dateien prüft; die Ausgabe wurde mit `tsc --strict` geprüft