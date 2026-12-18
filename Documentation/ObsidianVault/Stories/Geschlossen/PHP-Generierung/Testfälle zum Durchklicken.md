---
tags:
  - convert/to/PHP
  - testfall
  - status/geschlossen
  - stand/2026-12-18
stand: 2026-12-18
gehoert-zu: "[[PHP-Generierung - User Story]]"
---

> 📖 **Begriffe:** Alle Fachbegriffe sind im
> [[Glossar - Ubiquitous Language|Glossar – Ubiquitous Language]] erklärt.

## 1. Die User Story

Als Entwicklerin eines Backends möchte ich PHP-Typen aus meinen C#-Typen erzeugen lassen, damit ein PHP-Frontend oder ein PHP-Dienst dieselbe Typstruktur wie das Backend verwendet.

## 2. Worum geht es?

Die Testfälle prüfen die Akzeptanzkriterien der [[PHP-Generierung - User Story]] durch Ausführen der Tests und Sichtprüfung der erzeugten Dateien.

## 3. Testfälle

| Nr. | Schritt | Erwartung | Kriterium |
|---|---|---|---|
| TF-1 | `dotnet test` ausführen | Alle Tests sind grün. | AK-1 bis AK-26 |
| TF-2 | `PhpGeneratorTests.GenerateWithOneFileGeneratorWorks` ausführen | Der erzeugte Text enthält `<?php`, `declare(strict_types=1);`, `interface ICommand`, `enum UserRole: int`, `class ChangeUserRoleRequestCommand implements ICommand, \JsonSerializable`, den PHPDoc `@implements ICommand<bool>`, die Eigenschaft `$type` mit dem Typnamen für die JSON-Deserialisierung, `jsonSerialize()` und den PHPDoc des Commands. | AK-5, AK-6, AK-8, AK-16, AK-19, AK-20, AK-27, AK-28 |
| TF-3 | `PhpGeneratorTests.GenerateWithSeparatedFilesGeneratorWorks` ausführen | Es entstehen Dateien mit der Endung `.php`, je Ordner eine `index.php` und im Zielordner eine `autoload.php`. | AK-21, AK-22 |
| TF-4 | `PhpGeneratorTests.GenerateWithSeparatedFilesGeneratorWorksAndGenerateCollisionFreeNames` ausführen | Bei Namenskollision entsteht `UserRoles_1.php`, und die `index.php` exportiert den Typ unter dem ursprünglichen Namen. | AK-24 |
| TF-5 | `PhpTypeNameResolverTests` ausführen | Zahlen werden zu `int` oder `float`, `bool` zu `bool`, `object` zu `mixed`, `List<T>` zu `array` mit `@var T[]`, `Dictionary<K,V>` zu `array` mit `@var array<K, V>`. | AK-12, AK-13, AK-14 |
| TF-6 | `TypeDependencyResolverTests` ausführen | Abhängigkeiten werden rekursiv gefunden, Nullable und einfache Typen nicht. | AK-9, AK-10, AK-11 |
| TF-7 | Generierte Datei öffnen | Die Datei beginnt mit `<?php`, danach `declare(strict_types=1);` und dem Hinweis `Auto-generated from C# code`. | AK-8, AK-26 |
| TF-8 | Generierte Datei mit `php -l` prüfen | Keine Syntaxfehler. | AK-8, AK-17 |
| TF-10 | `php -r "require 'autoload.php';"` ausführen | Alle Typen werden geladen, ohne dass PHP einen unbekannten Typ meldet. | AK-22 |
| TF-11 | `json_encode($command)` in PHP ausführen | Das JSON enthält `$type` als erstes Feld mit dem Typnamen für die C#-Deserialisierung, danach die übrigen Eigenschaften. | AK-27, AK-28, AK-29 |
| TF-9 | `BuildedSeparatedFiles.Save(clearDestinationFolder: true)` aufrufen | Der Zielordner ist vor dem Schreiben leer. | AK-25 |
