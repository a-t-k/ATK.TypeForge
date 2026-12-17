---
tags:
  - copilot
  - projekt-wissen
  - architektur
stand: 2026-12-17
---

## Überblick

`ATK.TypeForge` ist eine .NET-10-Bibliothek, die C#-Typen per Reflection ausliest und daraus TypeScript-Code erzeugt. Zwei Modi: `SeparatedFiles` (eine Datei je Typ plus `api.ts` je Ordner und `index.ts`) und `OneFile` (alles in einer Datei).

## Aufbau

- `Generator` → `TypeScriptGenerator` → `OneFile()` oder `SeparatedFiles()`
- `SeparatedFilesGenerator` / `OneFileGenerator`: Konfiguration, `GenerateMetadata()`
- `*WithMetaData`: rendert über T4-Templates (`Templates/SeparatedFiles/**/*.tt`, zur Buildzeit in `.cs` umgewandelt)
- `SeparatedFilesGeneratorWithRenderedTypes`: `PreventNameCollision()`, `CreateApiContent()`, `CreateIndexContent()`, `Build()`
- `BuildedSeparatedFiles.Save()`: schreibt Dateien, optional Ordner leeren
- `Tools/TypeDependencyResolver`: rekursive Abhängigkeitsauflösung (Properties, Basisklasse, Interfaces; Methoden/Fields standardmäßig aus)
- `Tools/TypeNameResolver`: C#-Typ → TypeScript-Name
- `Tools/MetadataHelper`, `Tools/GeneratorTypes/*`: `GeneratorType`-Metadaten
- `Tools/DocumentationTools`: XML-Doku aus der Assembly-XML

## Wichtige Fakten

- Ziel-Framework `net10.0`, Version `01.01.09`, `GeneratePackageOnBuild=True`
- Tests: xUnit, 25 Tests, alle grün (Stand 2026-12-17)
- `CommandInterface.Settings.RequestCommandInterfaceName` ist statisch und global
- `TypeDependencyResolver` ignoriert Werttypen, `Guid`, `DateTime`, `Nullable`, Sammlungen; `DateOnly` und `Dictionary` sind nicht behandelt
- `GeneratorTypeKind`: `Interface`, `Enum`, `Class`, `CommandClass`
- `OneFileGeneratorWithMetaData.GenerateString()` rendert nur `Enum`, `CommandClass`, `Class` — `Interface` fehlt
- `SeparatedFilesGeneratorWithMetaData.Generate()` rendert `Class` und `Interface`
- Importpfade in `SeparatedFilesGeneratorWithMetaData` nutzen `GetFileNameFromType(d.Type)` (Typname) statt des kollisionsbereinigten Dateinamens
- `ClassGeneratorType.GetInterfaceNames` setzt bei generischen Interfaces `TypeNameResolver.Resolve(type)` (den Typ selbst) statt des Typparameters ein
- `GetTypeScriptFieldTypeName` ist dreifach kopiert in `CommandTypeScriptGeneratorExt`, `ComplexTypesScriptGeneratorExt`, `EnumTypeScriptGeneratorExt` und wird nirgends aufgerufen
- `Microsoft.CodeAnalysis*` und `System.CodeDom` werden im Code nicht verwendet
- `CodeGenerationWarning.Settings.GenerationTime` und `Version` werden im Template nicht verwendet
- `TypeFileGeneratorOptions.RootFolder`, `TypeFileGenerator.BuildFilePath`, `GeneratorType.ReturnTypeName`, `GeneratorType.GeneratedCode`, `Classes(...)` sind ungenutzt
- `TypeDependencyResolver` wirft `NullReferenceException`, wenn `SetReturnTypeOfCommands`/`SetInterfaceFilter` nicht gesetzt sind (null in `ignoreTypes`)
- `TypeNameResolver.Resolve(typeof(bool[]))` liefert `boolean[]`, aber `object[]` liefert `any` statt `any[]`; `Dictionary<string,int>` liefert `string[]`
- `DateOnly`, `TimeSpan`, `DateTimeOffset` werden nicht auf `string` abgebildet
- `TypeNameResolver.Resolve` und `GetTypeScriptFieldTypeName` nutzen `.Aggregate(...)` ohne Seed — bei leerer Sequenz Exception
- `SeparatedFilesGeneratorWithMetaData.Generate()` erzeugt für `ICommand` und `IRequestCommand` Dateien im Test-Namespace, wenn sie als ignored types übergeben werden
