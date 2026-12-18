---
tags:
  - adr
  - adr/0007
  - stand/2026-12-18
stand: 2026-12-18
status: akzeptiert
---

> 📖 **Begriffe:** Alle Fachbegriffe sind im
> [[Glossar - Ubiquitous Language|Glossar – Ubiquitous Language]] erklärt.

## 1. Kontext

Die generierten [[Glossar - Ubiquitous Language#Command|Commands]] müssen im Frontend ausgeführt werden. In jedem Angular-Projekt entsteht dafür bislang derselbe Dienst: ein HTTP-POST an die Command-URL mit `JSON.stringify(command)`, dazu ein Basis-Dienst für Header und Fehlerbehandlung und eine Konfiguration für die Command-URL. Diese Dateien werden von Hand gepflegt und weichen zwischen Projekten ab.

## 2. Entscheidung

Der TypeScript-Generator liefert auf Wunsch einen frameworkspezifischen [[Glossar - Ubiquitous Language#Command Processor|Command Processor]] im [[Glossar - Ubiquitous Language#Zielordner|Zielordner]] mit:

- Der Aufruf erfolgt über `AddCommandProcessor().Angular()` auf dem Generator im Modus [[Glossar - Ubiquitous Language#SeparatedFiles|SeparatedFiles]].
- Die Dateien `commandProcessor.ts`, `base.http.ts` und `config.ts` liegen auf der Wurzelebene neben dem [[Glossar - Ubiquitous Language#Command-Interface|Command-Interface]] und der `api.ts`.
- Die Dateien entstehen als `BuildFile` mit `BuildFiLeType.CommandProcessor` und werden von der Wurzel-`index.ts` exportiert.
- Die Dateien liegen als T4-Templates unter `Templates/TypeScript/CommandProcessor/Angular/`.
- Der Name des Command-Interface in `commandProcessor.ts` folgt `SetRequestCommandInterfaceNameForGeneratedCommands`.
- Die Command-URL wird zur Laufzeit aus einer Konfiguration gelesen, die der Konsument in Angular festlegt; der Generator entscheidet kein Environment. `provideAppConfig(url)` lädt die JSON-Datei beim App-Start, Standard-URL ist `assets/config.json`.
- Renderer ohne Command-Processor-Unterstützung werfen bei `AddCommandProcessor()` eine `NotSupportedException`.

## 3. Begründung

- Der Command Processor gehört zum generierten Typmodell: er nutzt die generierten Commands und das Command-Interface und muss sich mit ihnen ändern.
- Die Wurzelebene ist der Ort, an dem der Konsument die Typen importiert; so genügt ein Import aus dem Wurzelordner.
- T4-Templates halten die Dateien versioniert und anpassbar; der Konsument kann sie lesen und bei Bedarf ersetzen.
- Die Auslieferung ist optional, damit bestehende Projekte unverändert bleiben.
- Die `NotSupportedException` macht sichtbar, dass der Command Processor nur für TypeScript gedacht ist.

## 4. Konsequenzen

- Die User Story `Command-Processor` liegt unter `Stories/Geschlossen/` und beschreibt das Verhalten in AK-1 bis AK-16.
- Das Glossar enthält den Eintrag `Command Processor`.
- `BuildFiLeType` enthält den Wert `CommandProcessor`; `FileMetadataType` enthält den Wert `CommandProcessor`.
- `ILanguageRenderer` enthält `SupportsCommandProcessor` und `RenderCommandProcessor`.
- Offene Punkte: weitere Frameworks (React, Vue, Svelte), Auslieferung im Modus [[Glossar - Ubiquitous Language#OneFile|OneFile]], Prüfung mit `tsc --strict` in einem Angular-Projekt.

## 5. Alternativen

| Alternative | Warum nicht |
|---|---|
| Command Processor als NuGet-Paket oder npm-Paket | Zusätzliche Verteilung; der Konsument müsste Versionen abstimmen |
| Command Processor im Modus [[Glossar - Ubiquitous Language#OneFile|OneFile]] | Keine Ordnerstruktur; das Command-Interface liegt in derselben Datei |
| Command Processor für alle Sprachen | Für PHP, Python und Rust gibt es keinen Bedarf; die Ausführung übernimmt dort der jeweilige Dienst |
| Dateien als eingebettete Ressource | Nicht lesbar und nicht anpassbar für den Konsumenten |

## 6. Verweise

- [[ADR-0002 - Mehrsprachigkeit durch Renderer]]
- [[Command-Processor - User Story]]
- [[TypeScript-Generierung - User Story]]
