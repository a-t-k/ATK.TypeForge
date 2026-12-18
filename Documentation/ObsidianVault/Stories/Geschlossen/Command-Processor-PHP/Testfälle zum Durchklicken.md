---
tags:
  - convert/to/PHP
  - testfall
  - status/geschlossen
  - stand/2026-12-18
stand: 2026-12-18
gehoert-zu: "[[Command-Processor-PHP - User Story]]"
---

> 📖 **Begriffe:** Alle Fachbegriffe sind im
> [[Glossar - Ubiquitous Language|Glossar – Ubiquitous Language]] erklärt.

## 1. Die User Story

Als Entwicklerin eines PHP-Backends möchte ich mit den generierten [[Glossar - Ubiquitous Language#Command|Commands]] über einen fertigen [[Glossar - Ubiquitous Language#Command Processor|Command Processor]] mit dem C#-Backend kommunizieren.

## 2. Worum geht es?

Die Testfälle prüfen die Akzeptanzkriterien der [[Command-Processor-PHP - User Story]] durch Ausführen der Tests und Sichtprüfung der erzeugten Dateien.

## 3. Testfälle

| Nr. | Schritt | Erwartung | Kriterium |
|---|---|---|---|
| TF-1 | `dotnet test` ausführen | Alle Tests sind grün. | AK-1 bis AK-15 |
| TF-2 | `CommandProcessorTests.AddCommandProcessor_Php_AddsFilesToRootFolder` ausführen | Es entstehen `WebCommandProcessor.php` und `WebCommandException.php` mit `BuildFiLeType.CommandProcessor` im Wurzelordner. | AK-1, AK-2, AK-3 |
| TF-3 | `CommandProcessorTests.AddCommandProcessor_Php_UsesConfiguredInterfaceName` ausführen | `WebCommandProcessor.php` enthält `execute(IMyCommand $command)` und `@param IMyCommand<TResult> $command`. | AK-4, AK-11 |
| TF-4 | `CommandProcessorTests.AddCommandProcessor_Php_UsesCurlByDefaultAndPsr18Optionally` ausführen | `WebCommandProcessor.php` enthält `curl_init`, `CURLOPT_POSTFIELDS`, den optionalen PSR-18-Client im Konstruktor und `sendRequest`. | AK-5, AK-6, AK-7 |
| TF-5 | `CommandProcessorTests.AddCommandProcessor_Php_IndexRequiresCommandProcessorFiles` ausführen | Die `index.php` im Wurzelordner lädt `WebCommandProcessor.php` und `WebCommandException.php` per `require_once`. | AK-12 |
| TF-6 | `PhpGenerationTests.SeparatedFiles_WithPhpCommandProcessor_GeneratesFilesInRoot` ausführen | `WebCommandProcessor.php` enthält `execute`, `curl_init` und `executeWithPsr18`; `WebCommandException.php` erbt von `\RuntimeException`; die `index.php` lädt beide. | AK-4, AK-6, AK-7, AK-9, AK-10, AK-12 |
| TF-7 | `PhpGenerationTests.SeparatedFiles_WithoutCommandProcessor_GeneratesNoCommandProcessorFiles` ausführen | Ohne Aufruf entstehen keine Dateien des Command Processors. | AK-13 |
| TF-8 | Generierte Datei öffnen | Die Datei beginnt mit `<?php`, `declare(strict_types=1);` und dem Hinweis `Delivered by ATK.TypeForge. Changes are overwritten when the types are regenerated.` | AK-14 |
| TF-9 | `php -l` auf alle generierten Dateien ausführen | Keine Syntaxfehler. | AK-4, AK-10 |
| TF-10 | `WebCommandProcessor` gegen einen lokalen PHP-Server ausführen | Der Request-Body enthält `$type` als erstes Feld, danach die Eigenschaften; die Antwort wird dekodiert zurückgegeben. | AK-8, AK-9 |
| TF-11 | `WebCommandProcessor` gegen eine URL mit Status 404 ausführen | `WebCommandException` wird geworfen und enthält Status und Antwortkörper. | AK-9, AK-10 |
