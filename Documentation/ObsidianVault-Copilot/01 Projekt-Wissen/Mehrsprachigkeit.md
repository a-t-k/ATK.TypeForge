---
tags:
  - copilot
  - projekt-wissen
  - architektur
stand: 2026-12-17
---

## Ziel

`ATK.TypeForge` soll aus C#-Typen in mehrere Zielsprachen generieren. Aktuell ist nur TypeScript umgesetzt. Der Name ist bereits sprachneutral gewählt.

## Umsetzung (Stand 2026-12-17)

Die Pipeline ist sprachneutral, die Ausgabe steuert ein Renderer:

- `Generator.TypeScript` liefert einen `IGenerator` (`Generators/TypeScript/TypeScriptGenerator.cs`).
- `IGenerator` stellt `OneFile()` und `SeparatedFiles()` bereit und gibt die sprachneutralen Schnittstellen `IOneFileGenerator` / `ISeparatedFilesGenerator` zurück.
- `ILanguageRenderer` (`Rendering/ILanguageRenderer.cs`) kapselt alles Sprachspezifische: Dateiendung, Dateinamen für Folder-Export und Index, Typ-Mapping und das Rendern von Warnung, Command-Interface, Enum, Command, Klasse, Interface, Imports, Folder-Export und Index.
- `TypeScriptRenderer` (`Rendering/TypeScriptRenderer.cs`) implementiert `ILanguageRenderer` mit den T4-Templates unter `Templates/TypeScript/SeparatedFiles/**`.
- `ITypeNameResolver` (`Rendering/ITypeNameResolver.cs`) ist die Strategie für das Typ-Mapping; `TypeScriptTypeNameResolver` delegiert an `Tools/TypeNameResolver`.
- `MetadataHelper` und `ClassGeneratorType`/`InterfaceGeneratorType` erhalten den `ITypeNameResolver` als Parameter und sind damit sprachneutral.
- `Models/ImportDependency` ersetzt `TypeScriptImportDependency`.
- `BuildFiLeType` ist neutral: `GeneratedSource`, `FolderExportFile`, `IndexFile`.

## Was noch sprachspezifisch ist

- `Templates/TypeScript/**` — T4-Templates mit `export interface`, `export enum`, `export class`, `import { X } from '...'`, `extends`, `implements`
- `Tools/TypeNameResolver` — Mapping C# → TS (`number`, `string`, `boolean`, `any`, `T[]`, `{ [key: K]: V }`)
- `Rendering/TypeScriptRenderer`, `Rendering/TypeScriptTypeNameResolver`
- `Generators/TypeScript/TypeScriptGenerator`

## Was sprachneutral ist

- `Generators/OneFileGenerator`, `Generators/SeparatedFilesGenerator` und die `*WithMetaData`/`*WithRenderedTypes`-Klassen
- `Tools/TypeDependencyResolver`
- `Tools/MetadataHelper`, `Tools/GeneratorTypes/*` (`GeneratorType`, `GeneratorMember`)
- `Tools/DocumentationTools`
- `Tools/TypeFileGenerator` (Namespace-Pfad, relativer Pfad)
- `Models/BuildFile`, `FileMetadata`, `BuildedSeparatedFiles`, `ImportDependency`

## Nächste Schritte

1. Zweite Zielsprache als Machbarkeitsnachweis umsetzen (z. B. C# oder Java): `ILanguageRenderer` implementieren, Templates unter `Templates/<Sprache>/...` ablegen, `IGenerator` implementieren, in `Generator` als Property ergänzen.
2. Tests: gemeinsame Pipeline-Tests plus sprachspezifische Renderer-Tests.

## Offene Fragen

- Welche Sprachen zuerst? (Vorschlag: TypeScript bleibt Referenz, dann C#/Java/Kotlin)
- Soll `TypeNameResolver` öffentlich bleiben (Breaking Change)?
