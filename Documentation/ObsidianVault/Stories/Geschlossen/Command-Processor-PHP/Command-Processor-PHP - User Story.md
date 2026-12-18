---
tags:
  - convert/to/PHP
  - user-story
  - status/geschlossen
  - stand/2026-12-18
stand: 2026-12-18
gehoert-zu: "[[User Stories]]"
workflow: "[[Workflow Command-Processor-PHP]]"
---

> 📖 **Begriffe:** Alle Fachbegriffe sind im
> [[Glossar - Ubiquitous Language|Glossar – Ubiquitous Language]] erklärt.

## 1. Die User Story

Als Entwicklerin eines PHP-Backends möchte ich mit den generierten [[Glossar - Ubiquitous Language#Command|Commands]] über einen fertigen [[Glossar - Ubiquitous Language#Command Processor|Command Processor]] mit dem C#-Backend kommunizieren, damit ich den HTTP-Aufruf und die JSON-Serialisierung nicht in jedem Projekt neu schreiben muss.

## 2. Worum geht es?

Die Bibliothek `ATK.TypeForge` erzeugt PHP-Typen aus C#-Typen. Damit ein PHP-Projekt die Commands auch ausführen kann, liefert der Generator auf Wunsch einen Command Processor im [[Glossar - Ubiquitous Language#Zielordner|Zielordner]] mit. Die Dateien liegen auf der Wurzelebene neben dem [[Glossar - Ubiquitous Language#Command-Interface|Command-Interface]] und werden von der `index.php` per `require_once` geladen.

Der Command Processor sendet die Commands per HTTP-POST an die Command-URL. Er nutzt die generierten Commands unverändert: `json_encode($command)` enthält `$type` als erstes Feld, sodass der C#-ModelBinder das Command wieder deserialisieren kann.

Als HTTP-Client dient standardmäßig `ext-curl`; damit braucht der Konsument keine Composer-Abhängigkeit. Optional nimmt der Konstruktor einen PSR-18-Client zusammen mit einer PSR-17-Request- und Stream-Factory entgegen, zum Beispiel Guzzle oder den Symfony HttpClient.

Die Command-URL kommt als Konstruktor-Parameter. Wie sie zur Laufzeit aus Umgebungsvariablen oder der Framework-Konfiguration gelesen wird, entscheidet der Konsument.

## 3. Ablauf

1. Der Aufrufer erstellt den Generator und wählt `Php` und `SeparatedFiles`.
2. Der Aufrufer setzt Command-Interface, Filter-Interface und Rückgabetyp und übergibt die Command-Typen.
3. Der Aufrufer ruft `AddCommandProcessor().Php()` auf.
4. Der Generator erzeugt die Typdateien wie gewohnt und ergänzt `WebCommandProcessor.php` und `WebCommandException.php` im Wurzelordner.
5. Die `index.php` im Wurzelordner lädt die Dateien per `require_once`.
6. Der Konsument erzeugt `new WebCommandProcessor($commandUrl)` und ruft `execute($command)` auf.

## 4. Akzeptanzkriterien

| Nr. | Kriterium |
|---|---|
| AK-1 | Der Aufruf erfolgt über `AddCommandProcessor().Php()` auf dem Generator im Modus [[Glossar - Ubiquitous Language#SeparatedFiles|SeparatedFiles]]. |
| AK-2 | `AddCommandProcessor().Php()` liefert die Dateien `WebCommandProcessor.php` und `WebCommandException.php` im [[Glossar - Ubiquitous Language#Zielordner|Zielordner]] auf der Wurzelebene. |
| AK-3 | Die Dateien des Command Processors entstehen als `BuildFile` mit `BuildFiLeType.CommandProcessor`. |
| AK-4 | `WebCommandProcessor.php` enthält die Klasse `WebCommandProcessor` mit `execute($command)`. |
| AK-5 | Der Konstruktor nimmt die Command-URL als ersten Parameter und optional einen PSR-18-Client sowie PSR-17-Request- und Stream-Factory. |
| AK-6 | Ohne PSR-18-Client nutzt `execute` `ext-curl` mit `CURLOPT_POST`, `CURLOPT_POSTFIELDS` und `Content-Type: application/json`. |
| AK-7 | Mit PSR-18-Client nutzt `execute` `sendRequest` mit einem POST-Request und `Content-Type: application/json`. |
| AK-8 | `execute` sendet `json_encode($command)` mit `$type` als erstem Feld. |
| AK-9 | `execute` liefert die dekodierte Antwort; bei Status außerhalb 200 bis 299 wirft er `WebCommandException` mit Status und Antwortkörper. |
| AK-10 | `WebCommandException` erbt von `\RuntimeException` und bietet `getStatus()` und `getResponseBody()`. |
| AK-11 | Der Name des Command-Interface in `WebCommandProcessor.php` folgt `SetRequestCommandInterfaceNameForGeneratedCommands`. |
| AK-12 | Die `index.php` im Wurzelordner lädt `WebCommandProcessor.php` und `WebCommandException.php` per `require_once`. |
| AK-13 | Ohne Aufruf von `AddCommandProcessor()` entstehen keine Dateien des Command Processors. |
| AK-14 | Die Dateien des Command Processors beginnen mit `<?php`, `declare(strict_types=1);` und dem Hinweis `Delivered by ATK.TypeForge. Changes are overwritten when the types are regenerated.` |
| AK-15 | Der Command Processor braucht keine Composer-Abhängigkeit; PSR-18 und PSR-17 sind optional. |

## 5. Nicht-Ziele

- Keine Erzeugung einer Konfigurationsdatei; die Command-URL kommt als Konstruktor-Parameter.
- Keine Erzeugung von `composer.json` oder Autoload-Konfiguration.
- Keine Bindung an Guzzle oder den Symfony HttpClient.
- Keine asynchronen Aufrufe; PHP kennt kein `async`/`await`.
- Keine Auslieferung im Modus [[Glossar - Ubiquitous Language#OneFile|OneFile]].
- Keine Command Processor für Python oder Rust.

## 6. Offene Punkte

- Ob `init()` mit Reflection angeboten werden soll, steht aus; der Konsument setzt die öffentlichen Eigenschaften direkt.
- Eine Prüfung mit PHPStan oder Psalm auf höchstem Level steht aus.
- Weitere Frameworks (Symfony, Laravel) mit eigener Konfigurationsanbindung stehen aus.
