---
tags:
  - adr
  - adr/0010
  - stand/2026-12-18
stand: 2026-12-18
status: akzeptiert
---

> 📖 **Begriffe:** Alle Fachbegriffe sind im
> [[Glossar - Ubiquitous Language|Glossar – Ubiquitous Language]] erklärt.

## 1. Kontext

Der [[Glossar - Ubiquitous Language#Command Processor|Command Processor]] wird für Angular ausgeliefert. PHP-Projekte brauchen denselben Dienst: die generierten [[Glossar - Ubiquitous Language#Command|Commands]] per HTTP-POST an die Command-URL senden und die Antwort dekodieren. PHP bringt keinen HTTP-Client in der Sprache mit; `ext-curl` ist in fast jeder Installation vorhanden, PSR-18-Clients wie Guzzle oder der Symfony HttpClient sind verbreitet, aber nicht überall.

## 2. Entscheidung

Der PHP-Generator liefert auf Wunsch einen Command Processor im [[Glossar - Ubiquitous Language#Zielordner|Zielordner]] mit:

- Der Aufruf erfolgt über `AddCommandProcessor().Php()` auf dem Generator im Modus [[Glossar - Ubiquitous Language#SeparatedFiles|SeparatedFiles]].
- Die Dateien `WebCommandProcessor.php` und `WebCommandException.php` liegen auf der Wurzelebene neben dem [[Glossar - Ubiquitous Language#Command-Interface|Command-Interface]].
- Die Dateien entstehen als `BuildFile` mit `BuildFiLeType.CommandProcessor` und werden von der `index.php` per `require_once` geladen.
- Die Dateien liegen als T4-Templates unter `Templates/Php/CommandProcessor/Php/`.
- Der Name des Command-Interface in `WebCommandProcessor.php` folgt `SetRequestCommandInterfaceNameForGeneratedCommands`.
- Der Konstruktor nimmt die Command-URL als ersten Parameter und optional einen PSR-18-Client sowie PSR-17-Request- und Stream-Factory.
- Ohne PSR-18-Client nutzt `execute` `ext-curl`; damit braucht der Konsument keine Composer-Abhängigkeit.
- `WebCommandException` erbt von `\RuntimeException` und trägt Status und Antwortkörper.

## 3. Begründung

- `ext-curl` ist in fast jeder PHP-Installation vorhanden und braucht keine Composer-Abhängigkeit.
- Ein fester PSR-18-Client würde den Konsumenten auf Guzzle oder den Symfony HttpClient festlegen; der optionale Parameter lässt beides offen.
- Die Command-URL kommt als Konstruktor-Parameter, weil PHP keinen DI-Container in der Sprache hat; wie der Konsument sie liest, entscheidet er selbst.
- `WebCommandException` mit Status und Antwortkörper macht Fehler auswertbar, ohne die Antwort zu verlieren.
- Die Wurzelebene ist der Ort, an dem die `index.php` die Dateien per `require_once` lädt.

## 4. Konsequenzen

- Die User Story `Command-Processor-PHP` liegt unter `Stories/Geschlossen/` und beschreibt das Verhalten in AK-1 bis AK-15.
- `CommandProcessorFramework` enthält den Wert `Php`; `ICommandProcessorSelector` enthält `Php()`.
- `PhpRenderer` implementiert `SupportsCommandProcessor` und `RenderCommandProcessor`.
- Das Glossar nennt die PHP-Dateien im Eintrag `Command Processor`.
- Offene Punkte: `init()` mit Reflection, Prüfung mit PHPStan oder Psalm, Konfigurationsanbindung für Symfony und Laravel.

## 5. Alternativen

| Alternative | Warum nicht |
|---|---|
| Guzzle fest einbauen | Legt den Konsumenten auf eine Bibliothek fest |
| Nur PSR-18 ohne Fallback | Zusätzliche Composer-Abhängigkeit für jedes Projekt |
| `file_get_contents` mit Stream-Context | Status nur über `$http_response_header`, schlechte Fehlerbehandlung |
| Konfigurationsdatei wie in Angular | PHP hat keinen DI-Container in der Sprache; der Konsument liest die URL selbst |

## 6. Verweise

- [[ADR-0007 - Command Processor als Teil der Generierung]]
- [[ADR-0009 - WebCommandProcessor statt CommandProcessor]]
- [[Command-Processor-PHP - User Story]]
- [[PHP-Generierung - User Story]]
