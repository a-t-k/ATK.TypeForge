---
tags:
  - adr
  - adr/0013
  - stand/2026-12-18
stand: 2026-12-18
status: akzeptiert
---

> 📖 **Begriffe:** Alle Fachbegriffe sind im
> [[Glossar - Ubiquitous Language|Glossar – Ubiquitous Language]] erklärt.

## 1. Kontext

Der TypeScript-Generator liefert für Angular einen [[Glossar - Ubiquitous Language#Command Processor|Command Processor]]. React-Projekte brauchen denselben Dienst, aber ohne Dependency Injection, ohne RxJS und ohne Angular-Initializer. Die Command-URL muss auch dort zur Laufzeit konfigurierbar sein, und der HTTP-Client soll austauschbar sein, ohne die Generierung zu entscheiden.

## 2. Entscheidung

Der TypeScript-Generator liefert auf Wunsch einen React-Command-Processor im [[Glossar - Ubiquitous Language#Zielordner|Zielordner]] mit:

- Der Aufruf erfolgt über `AddCommandProcessor().React()` auf dem Generator im Modus [[Glossar - Ubiquitous Language#SeparatedFiles|SeparatedFiles]].
- Die Dateien `webCommandProcessor.ts`, `config.ts` und `useWebCommand.ts` liegen auf der Wurzelebene neben dem [[Glossar - Ubiquitous Language#Command-Interface|Command-Interface]] und der `api.ts`.
- Die Dateien entstehen als `BuildFile` mit `BuildFiLeType.CommandProcessor` und werden von der Wurzel-`index.ts` exportiert.
- Die Dateien liegen als T4-Templates unter `Templates/TypeScript/CommandProcessor/React/`.
- Der Name des Command-Interface in `webCommandProcessor.ts` und `useWebCommand.ts` folgt `SetRequestCommandInterfaceNameForGeneratedCommands`.
- `WebCommandProcessor` nutzt ohne Client `fetch` und nimmt optional einen `WebCommandHttpClient` im Konstruktor.
- Die Command-URL kommt zur Laufzeit aus `configureCommands(...)`, `loadCommandConfig(url)` oder dem `CommandProvider`-Context.
- Fehler sind `Error`-Instanzen mit `status` und `body`; das Interface `WebCommandError` erweitert `Error`. Es gibt keine eigene Exception-Klasse.
- `useWebCommand.ts` liefert `CommandProvider`, `useWebCommandProcessor()` und `useWebCommand()` mit `executeAsync`, `loading` und `error`.

## 3. Begründung

- React kennt keine Dependency Injection; eine Klasse mit optionalem Client und ein Context-Provider decken beide Fälle ab.
- `fetch` ist in jedem Browser vorhanden; ein optionaler Client erlaubt axios oder eigene Wrapper, ohne die Generierung zu ändern.
- Die Konfiguration über Modul-Singleton und Context erlaubt Laufzeit-Wechsel der Command-URL, ohne Environment-Dateien zu generieren.
- Ein `Error` mit `status` und `body` genügt in React; eine eigene Exception-Klasse wäre eine zusätzliche API-Fläche ohne Nutzen.
- Der Hook kapselt `loading` und `error` und passt zu funktionalen Komponenten.

## 4. Konsequenzen

- Die User Story `Command-Processor-React` liegt unter `Stories/Geschlossen/` und beschreibt das Verhalten in AK-1 bis AK-17.
- `CommandProcessorFramework` enthält den Wert `React`; `ICommandProcessorSelector` enthält `React()`.
- `TypeScriptRenderer.RenderCommandProcessor` liefert für `React` die drei Dateien.
- Das Glossar nennt die React-Dateien im Eintrag `Command Processor`.
- Offene Punkte: Auslieferung im Modus [[Glossar - Ubiquitous Language#OneFile|OneFile]], Prüfung mit `tsc --strict` in einem React-Projekt.

## 5. Alternativen

| Alternative | Warum nicht |
|---|---|
| Eigene Klasse `WebCommandException` | Zusätzliche API-Fläche; `Error` mit `status` und `body` genügt |
| Nur `fetch`, kein optionaler Client | Kein Weg, axios oder einen Wrapper zu nutzen |
| Nur Context, kein Modul-Singleton | Konfiguration außerhalb von React nicht möglich |
| Schalter in `.React(config)` für Client und Konfiguration | Entscheidung zur Generierungszeit statt zur Laufzeit |
| Eigene Datei `base.http.ts` wie bei Angular | React hat keine Basisklasse und keine Header-Klasse nötig |

## 6. Verweise

- [[ADR-0007 - Command Processor als Teil der Generierung]]
- [[ADR-0009 - WebCommandProcessor statt CommandProcessor]]
- [[Command-Processor-React - User Story]]
- [[Command-Processor - User Story]]
