---
tags:
  - copilot
  - projekt-wissen
  - architektur
stand: 2026-12-17
---

## Ziel

`ATK.TypeForge` soll aus C#-Typen in mehrere Zielsprachen generieren. Umgesetzt sind TypeScript und PHP. Der Name ist sprachneutral gewählt.

## Umsetzung (Stand 2026-12-18)

Die Pipeline ist sprachneutral, die Ausgabe steuert ein Renderer:

- `Generator.TypeScript` liefert einen `IGenerator` (`Generators/TypeScript/TypeScriptGenerator.cs`), `Generator.Php` liefert einen `IGenerator` (`Generators/Php/PhpGenerator.cs`).
- `IGenerator` stellt `OneFile()` und `SeparatedFiles()` bereit und gibt die sprachneutralen Schnittstellen `IOneFileGenerator` / `ISeparatedFilesGenerator` zurück.
- `ILanguageRenderer` (`Rendering/ILanguageRenderer.cs`) kapselt alles Sprachspezifische: Dateiendung, Dateikodierung, Dateinamen für Folder-Export und Index, Typ-Mapping und das Rendern von Dateikopf, Warnung, Namensraum, Command-Interface, Enum, Command, Klasse, Interface, Imports, Folder-Export und Index.
- `TypeScriptRenderer` (`Rendering/TypeScriptRenderer.cs`) implementiert `ILanguageRenderer` mit den T4-Templates unter `Templates/TypeScript/SeparatedFiles/**`.
- `PhpRenderer` (`Rendering/PhpRenderer.cs`) implementiert `ILanguageRenderer` mit den T4-Templates unter `Templates/Php/SeparatedFiles/**`; Dateikopf `<?php` + `declare(strict_types=1);`, Namensraum mit Backslash, `use`-Importe, `require_once` im Folder-Export (topologisch sortiert) und in `autoload.php`, Dateien ohne BOM.
- `ITypeNameResolver` (`Rendering/ITypeNameResolver.cs`) ist die Strategie für das Typ-Mapping; `TypeScriptTypeNameResolver` delegiert an `Tools/TypeNameResolver`, `PhpTypeNameResolver` bildet auf PHP-Typen und PHPDoc-Typen ab (`Resolve` und `ResolveDocType`).
- `MetadataHelper` und `ClassGeneratorType`/`InterfaceGeneratorType` erhalten den `ITypeNameResolver` als Parameter und sind damit sprachneutral.
- `Models/ImportDependency` ersetzt `TypeScriptImportDependency` und enthält `Namespace` und `IsSameNamespace`.
- `BuildFiLeType` ist neutral: `GeneratedSource`, `FolderExportFile`, `IndexFile`.

## Was noch sprachspezifisch ist

- `Templates/TypeScript/**` — T4-Templates mit `export interface`, `export enum`, `export class`, `import { X } from '...'`, `extends`, `implements`
- `Templates/Php/**` — T4-Templates mit `interface`, `enum X: int`, `class`, `use`, `extends`, `implements`, PHPDoc
- `Tools/TypeNameResolver` — Mapping C# → TS (`number`, `string`, `boolean`, `any`, `T[]`, `{ [key: K]: V }`)
- `Rendering/TypeScriptRenderer`, `Rendering/TypeScriptTypeNameResolver`
- `Rendering/PhpRenderer`, `Rendering/PhpTypeNameResolver`
- `Generators/TypeScript/TypeScriptGenerator`, `Generators/Php/PhpGenerator`

## Was sprachneutral ist

- `Generators/OneFileGenerator`, `Generators/SeparatedFilesGenerator` und die `*WithMetaData`/`*WithRenderedTypes`-Klassen
- `Tools/TypeDependencyResolver`
- `Tools/MetadataHelper`, `Tools/GeneratorTypes/*` (`GeneratorType`, `GeneratorMember`)
- `Tools/DocumentationTools`
- `Tools/TypeFileGenerator` (Namespace-Pfad, relativer Pfad)
- `Models/BuildFile`, `FileMetadata`, `BuildedSeparatedFiles`, `ImportDependency`

## Nächste Schritte

1. Weitere Zielsprache ergänzen: `ILanguageRenderer` implementieren, Templates unter `Templates/<Sprache>/...` ablegen, `IGenerator` implementieren, in `Generator` als Property ergänzen.
2. Offene Punkte PHP: OneFile mit mehreren Namensräumen, `use`-Alias bei Namenskollision.

## Offene Fragen

- Welche Sprachen als nächste? (Vorschlag: C#/Java/Kotlin)
- Soll `TypeNameResolver` öffentlich bleiben (Breaking Change)?
