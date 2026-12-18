---
tags:
  - adr
  - adr/0009
  - stand/2026-12-18
stand: 2026-12-18
status: akzeptiert
---

> 📖 **Begriffe:** Alle Fachbegriffe sind im
> [[Glossar - Ubiquitous Language|Glossar – Ubiquitous Language]] erklärt.

## 1. Kontext

Der [[Glossar - Ubiquitous Language#Command Processor|Command Processor]] für Angular heißt in der Ausgabe `CommandProcessor` und liegt in `commandProcessor.ts`. Der Name sagt nicht, wofür der Dienst gedacht ist: er führt Commands über HTTP aus, also Web-Requests. Andere Ausführungswege (lokal, in-process, über einen Message-Broker) sind denkbar und brauchen eigene Prozessoren.

## 2. Entscheidung

Der Angular-Command-Processor heißt `WebCommandProcessor` und liegt in `webCommandProcessor.ts`.

- Die T4-Templates heißen `WebCommandProcessor.tt` und `WebCommandProcessorExt.cs`; die generierte Klasse heißt `WebCommandProcessor`.
- `TypeScriptRenderer.RenderCommandProcessor` liefert die Datei `webCommandProcessor.ts`.
- Die Wurzel-`index.ts` exportiert `webCommandProcessor`.
- Die API des Generators bleibt unverändert: `AddCommandProcessor().Angular()`.
- Die Typen `CommandProcessorOptions`, `CommandProcessorFramework`, `CommandProcessorFile`, `BuildFiLeType.CommandProcessor` und `FileMetadataType.CommandProcessor` behalten ihre Namen, weil sie den Oberbegriff beschreiben.

## 3. Begründung

- Der Name macht sichtbar, dass der Dienst Web-Requests ausführt; weitere Prozessoren können daneben treten.
- Die API des Generators bleibt stabil; nur die Ausgabe ändert sich.
- Die Oberbegriffe in der Bibliothek bleiben neutral und decken auch andere Ausführungswege ab.

## 4. Konsequenzen

- Die Nennung von `commandProcessor.ts` und `CommandProcessor` in [[ADR-0007 - Command Processor als Teil der Generierung]] ist durch dieses ADR abgelöst; das ADR selbst bleibt unverändert.
- Die User Story `Command-Processor`, ihre Testfälle und der Workflow nennen `webCommandProcessor.ts` und `WebCommandProcessor`.
- Das Glossar, die READMEs und die Copilot-Dokumentation nennen `webCommandProcessor.ts` und `WebCommandProcessor`.
- Bestehende Angular-Projekte, die `CommandProcessor` importieren, müssen auf `WebCommandProcessor` umgestellt werden.

## 5. Alternativen

| Alternative | Warum nicht |
|---|---|
| `CommandProcessor` behalten | Der Name sagt nicht, dass der Dienst Web-Requests ausführt |
| Zusätzlich einen Alias `CommandProcessor` exportieren | Zwei Namen für denselben Dienst verwirren |
| Auch die Bibliothekstypen umbenennen | Die Oberbegriffe decken mehrere Ausführungswege ab |

## 6. Verweise

- [[ADR-0007 - Command Processor als Teil der Generierung]]
- [[Command-Processor - User Story]]
- [[Command-Konfiguration - User Story]]
