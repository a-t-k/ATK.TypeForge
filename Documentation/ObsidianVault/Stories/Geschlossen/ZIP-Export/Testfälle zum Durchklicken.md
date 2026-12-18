---
tags:
  - convert/to/ZIP
  - testfall
  - status/geschlossen
  - stand/2026-12-18
stand: 2026-12-18
gehoert-zu: "[[ZIP-Export - User Story]]"
---

> 📖 **Begriffe:** Alle Fachbegriffe sind im
> [[Glossar - Ubiquitous Language|Glossar – Ubiquitous Language]] erklärt.

## 1. Die User Story

Als Entwicklerin eines Backends möchte ich die generierten Typdateien als ZIP-Datei erhalten, damit ich sie ohne Zwischenschritt über das Dateisystem weitergeben kann.

## 2. Worum geht es?

Die Testfälle prüfen die Akzeptanzkriterien der [[ZIP-Export - User Story]] durch Ausführen der Tests und Sichtprüfung der erzeugten ZIP-Datei.

## 3. Testfälle

| Nr. | Schritt | Erwartung | Kriterium |
|---|---|---|---|
| TF-1 | `dotnet test` ausführen | Alle Tests sind grün. | AK-1 bis AK-11 |
| TF-2 | `ZipExportTests.SeparatedFiles_ToZip_ContainsAllFilesWithRelativePaths` ausführen | Die Einträge enthalten `ICommand.ts`, `index.ts`, `ATK/TypeForge/Tests/UserRoles.ts`, `ATK/TypeForge/Tests/api.ts` und `ATK/TypeForge/Tests/ChangeUserRoleRequestCommand.ts`; kein Eintrag beginnt mit `test/`. | AK-1, AK-3, AK-4 |
| TF-3 | `ZipExportTests.SeparatedFiles_ToZip_ContainsFileContent` ausführen | Der Eintrag `ATK/TypeForge/Tests/UserRoles.ts` enthält `export enum UserRoles`. | AK-5, AK-9 |
| TF-4 | `ZipExportTests.SeparatedFiles_ToZip_Save_WritesZipFile` ausführen | Die ZIP-Datei existiert und enthält `ICommand.ts` und `ATK/TypeForge/Tests/UserRoles.ts`. | AK-6 |
| TF-5 | `ZipExportTests.OneFile_ToZip_ContainsSingleFile` ausführen | Das ZIP enthält genau einen Eintrag `api-types.ts` mit dem generierten Text. | AK-2, AK-5, AK-9 |
| TF-6 | `ZipExportTests.OneFile_ToZip_Save_WritesZipFile` ausführen | Die ZIP-Datei existiert und enthält genau einen Eintrag `api-types.ts`. | AK-6 |
| TF-7 | `ZipExportTests.Php_SeparatedFiles_ToZip_ContainsPhpFiles` ausführen | Die Einträge enthalten `autoload.php`, `ICommand.php`, `ATK/TypeForge/Tests/index.php` und `ATK/TypeForge/Tests/UserRoles.php`. | AK-10 |
| TF-8 | ZIP-Datei mit einem Packprogramm öffnen | Die Ordnerstruktur entspricht den Namensräumen; die Dateien lassen sich direkt in einen Ordner entpacken. | AK-3 |
