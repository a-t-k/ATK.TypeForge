---
tags:
  - convert/to/TypeScript
  - testfall
  - status/geschlossen
  - stand/2026-12-17
stand: 2026-12-17
gehoert-zu: "[[TypeScript-Generierung - User Story]]"
---

> 📖 **Begriffe:** Alle Fachbegriffe sind im
> [[Glossar - Ubiquitous Language|Glossar – Ubiquitous Language]] erklärt.

## 1. Die User Story

Als Entwicklerin eines Backends möchte ich TypeScript-Typen aus meinen C#-Typen erzeugen lassen, damit das Frontend immer dieselbe Typstruktur wie das Backend verwendet.

## 2. Worum geht es?

Die Testfälle prüfen die Akzeptanzkriterien der [[TypeScript-Generierung - User Story]] durch Ausführen der Tests und Sichtprüfung der erzeugten Dateien.

## 3. Testfälle

| Nr. | Schritt | Erwartung | Kriterium |
|---|---|---|---|
| TF-1 | `dotnet test` ausführen | Alle Tests sind grün; derzeit schlägt `SomeSameClassNamesWithDifferentNamespaces.Generation__Works` fehl (erwartet 9 Dateien). | AK-1 bis AK-25 |
| TF-2 | `OneFileGeneratorTests.GenerateWithOneFileGeneratorWorks` ausführen | Der erzeugte Text enthält `export enum UserRoles`, `export class ChangeUserRoleRequestCommand implements ICommand<boolean>`, `export interface ICommand<T>{ _?: T}`, `users: PaginationResponse<User>;` und den Dokumentationstext des Commands. | AK-5, AK-6, AK-14, AK-15, AK-18, AK-19 |
| TF-3 | `SeparatedFilesGeneratorTests.GenerateWithSeparatedFilesGeneratorWorks` ausführen | Es entstehen 11 Dateien, davon 2 `api.ts` und 1 `index.ts`. | AK-20, AK-21 |
| TF-4 | `SeparatedFilesGeneratorTests.GenerateWithSeparatedFilesGeneratorWorksAndGenerateCollisionFreeNames` ausführen | Es entsteht 1 `index.ts` und eine `api.ts` mit dem Alias `UserRoles_4`. | AK-21, AK-23 |
| TF-5 | `TypeNameResolverTests` ausführen | Generische Typen, Arrays und Typparameter werden wie erwartet benannt. | AK-12, AK-13, AK-14 |
| TF-6 | `TypeDependencyResolverTests` ausführen | Abhängigkeiten werden rekursiv gefunden, Nullable und einfache Typen nicht. | AK-9, AK-10, AK-11 |
| TF-7 | `InheritanceTests.Generate_Works` ausführen | Basisklasse und Mitglieder werden korrekt erkannt. | AK-16, AK-17 |
| TF-8 | `ClassGeneratorTypeTests.Generate_Command_Works` ausführen | Die Eigenschaft `StrukturelementenOrder` hat den Typ `OrderedItem<number>[]`. | AK-12, AK-13, AK-14 |
| TF-9 | `GeneratorTypeTests` ausführen | Der Rückgabetyp des Commands wird aus dem Command-Interface gelesen. | AK-6 |
| TF-10 | Generierte Datei öffnen | Die Datei beginnt mit `Auto-generated from C# code`. | AK-25 |
| TF-11 | `BuildedSeparatedFiles.Save(clearDestinationFolder: true)` aufrufen | Der Zielordner ist vor dem Schreiben leer. | AK-24 |
