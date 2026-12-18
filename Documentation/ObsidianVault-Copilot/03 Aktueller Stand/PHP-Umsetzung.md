---
tags:
  - copilot
  - aktueller-stand
  - php
stand: 2026-12-18
---

## Ziel

Zweite Zielsprache PHP umsetzen (User Story `PHP-Generierung`). Fortschritt hier festhalten, damit die Arbeit nach einem Neustart an der richtigen Stelle weitergeht.

## Stand

- [x] `PhpTypeNameResolver` angelegt (`Rendering/PhpTypeNameResolver.cs`)
- [x] PHP-T4-Templates unter `Templates/Php/SeparatedFiles/**` angelegt und mit `TextTransform.exe` in `.cs` umgewandelt
- [x] `GeneratorMember.PropertyDocTypeName`, `GeneratorMember.IsNullable`, `GeneratorType.BaseTypeDocName`, `ImportDependency.Namespace` ergänzt
- [x] `ILanguageRenderer.FileEncoding`, `RenderFileHeader()`, `RenderNamespace(GeneratorType)` ergänzt; `TypeScriptRenderer` implementiert sie neutral
- [x] `ITypeNameResolver.ResolveDocType` als Default-Methode ergänzt; `TypeScriptTypeNameResolver` delegiert
- [x] `ClassGeneratorType.GetMember` setzt `IsNullable` und `PropertyDocTypeName`; `GetInterfaceNames` nutzt `ResolveDocType`
- [x] Portable PHP 8.4.29 nach `%TEMP%\php84` geladen; `php -l` und Ausführung funktionieren
- [x] PHP 8.4 Property Hooks in Interfaces getestet (`public int $id { get; set; }`) — gültig
- [x] `ImportDependency.IsSameNamespace` ergänzt
- [x] `PhpRenderer` implementiert (`Rendering/PhpRenderer.cs`)
- [x] `PhpGenerator` implementiert (`Generators/Php/PhpGenerator.cs`) und `Generator.Php` ergänzt
- [x] `SeparatedFilesGeneratorWithMetaData`: `RenderFileHeader()`, `RenderNamespace()`, `ImportDependency.Namespace`/`IsSameNamespace` verwendet
- [x] `OneFileGeneratorWithMetaData`: `RenderFileHeader()` verwendet, `Save` mit `renderer.FileEncoding`
- [x] `BuildedSeparatedFiles`: `Encoding` von `renderer.FileEncoding` übernommen
- [x] `PhpImports.tt` regeneriert (mit `t4 <tt> -c <vollqualifizierter Klassenname> -o <out>`)
- [x] Build der Bibliothek: 0 Warnungen, 0 Fehler
- [x] Tests: `PhpTypeNameResolverTests` (7), `PhpGeneratorTests` (6) — grün
- [x] Testprojekt `ATK.TypeForge.Sample`: `PhpGenerationTests` (6) — grün
- [x] `PhpRenderer.RenderFolderExport` sortiert `require_once` topologisch (Basisklasse/Interfaces zuerst), damit PHP beim Laden keine unbekannten Typen sieht
- [x] `OneFileGeneratorWithMetaData` überspringt das generische Command-Interface-Duplikat (sonst `Cannot redeclare interface ICommand`)
- [x] Generierte PHP-Dateien mit `php -l` geprüft: 17 Dateien, 0 Fehler
- [x] Smoke-Test: `require_once autoload.php`, alle Sample-Typen instanziiert und Eigenschaften gesetzt — OK
- [x] Smoke-Test OneFile: `require_once all-in-one.php` — OK
- [x] `ATK.TypeForge.csproj`: PHP-Templates eingetragen, Titel/Beschreibung auf TypeScript und PHP erweitert
- [x] Doku: README.md und README.de.md, User Story (PHP 8.4, AK-17/20/22/23, offene Punkte), Testfall TF-10, Copilot-Vault (Architektur, Mehrsprachigkeit, Arbeitsprotokoll, Offene Punkte)
- [x] `PhpRenderer.RenderFolderExport` erkennt auch generische Basisklassen und Interfaces (`TryGetFile` mit Generic-Definition)
- [x] Gesamtlauf `dotnet test TypeForge.sln`: 55 + 12 Tests grün

## Offene Punkte

- `OneFile` mit mehreren Namensräumen: PHP kennt nur einen Namensraum je Datei; OneFile nutzt den globalen Namensraum. Bei Namenskollisionen über Namensräume hinweg entstehen doppelte Klassennamen. Lösung offen (bracketed namespaces oder Suffix).
- `SeparatedFiles`: Bei Namenskollision wird die Datei umbenannt (`UserRoles_1.php`), der Klassenname im Code bleibt gleich. Innerhalb eines Namensraums kann das nicht vorkommen; über Namensräume hinweg ist es wegen der Namensräume eindeutig. `use`-Importe mit Alias sind noch nicht umgesetzt.
- PHP 8.4 wird vorausgesetzt (Property Hooks in Interfaces). In der User Story und im README dokumentieren.

## Werkzeuge

- PHP 8.4.29 portabel: `%TEMP%\php84\php.exe` (nicht im Repository)
- T4-Vorverarbeitung: `t4 <datei.tt> -c <Namespace.Klasse> -o <datei.cs>` (das `t4`-Kommando funktioniert; `TextTransform.exe -PP` scheitert an den partiellen Klassen)

## Entscheidungen

- PHP-Zielversion: PHP 8.4 oder neuer, weil Interfaces typisierte Eigenschaften über Property Hooks deklarieren.
- PHP-Dateien ohne BOM (`new UTF8Encoding(false)`), damit `<?php` am Dateianfang steht.
- `use`-Importe nur für Typen aus anderen Namensräumen; gleicher Namensraum wird übersprungen.
- Command-Interface liegt im globalen Namensraum; Commands importieren es mit `use ICommand;`.
- OneFile nutzt keinen Namensraum (alle Typen global).
