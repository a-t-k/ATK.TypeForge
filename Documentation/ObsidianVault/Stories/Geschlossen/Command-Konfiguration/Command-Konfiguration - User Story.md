---
tags:
  - convert/to/TypeScript
  - user-story
  - status/geschlossen
  - stand/2026-12-18
stand: 2026-12-18
gehoert-zu: "[[User Stories]]"
workflow: "[[Workflow Command-Konfiguration]]"
---

> 📖 **Begriffe:** Alle Fachbegriffe sind im
> [[Glossar - Ubiquitous Language|Glossar – Ubiquitous Language]] erklärt.

## 1. Die User Story

Als Entwicklerin eines Angular-Frontends möchte ich die Command-URL zur Laufzeit konfigurieren, damit dasselbe Frontend gegen verschiedene Backends und Umgebungen laufen kann, ohne neu gebaut zu werden.

## 2. Worum geht es?

Der [[Glossar - Ubiquitous Language#Command Processor|Command Processor]] sendet die generierten [[Glossar - Ubiquitous Language#Command|Commands]] an eine Command-URL. Diese URL darf nicht im Generator festgelegt sein: Entwicklung, Test und Produktion laufen gegen verschiedene Backends, und ein Build soll für alle Umgebungen gleich bleiben.

Die Konfiguration kommt deshalb zur Laufzeit aus einer JSON-Datei, die der Konsument in Angular bereitstellt. Der Generator liefert nur den Mechanismus: `AppConfig` mit `AppSettings`, `set()`, `load(url)` und `provideAppConfig(url)`. Welche Datei geladen wird und welcher Wert darin steht, entscheidet der Konsument in seiner Angular-Konfiguration.

Der Generator entscheidet kein Environment und importiert keine `environment.ts`. Die Konfiguration wird beim App-Start über `provideAppInitializer` geladen, bevor die erste Komponente den Command Processor verwendet.

## 3. Ablauf

1. Der Aufrufer erzeugt die Typen mit `AddCommandProcessor().Angular()`.
2. Der Konsument providet `provideAppConfig(url)` in `app.config.ts`.
3. Beim App-Start lädt `AppConfig.load(url)` die JSON-Datei und setzt `commandUrl`.
4. Der Command Processor liest `this.config.setting.commandUrl` und sendet die Commands dorthin.
5. Der Konsument kann den Wert zur Laufzeit mit `AppConfig.set({ commandUrl: '...' })` überschreiben.

## 4. Akzeptanzkriterien

| Nr. | Kriterium |
|---|---|
| AK-1 | `config.ts` enthält das Interface `AppSettings` mit der Eigenschaft `commandUrl: string`. |
| AK-2 | `config.ts` enthält die Klasse `AppConfig` mit `providedIn: 'root'`, `setting`, `set(settings)` und `load(url)`. |
| AK-3 | `AppConfig.load(url)` lädt die JSON-Datei mit `fetch(url, { cache: 'no-store' })` und wirft bei einer Fehlerantwort einen Fehler mit Status. |
| AK-4 | `config.ts` exportiert `provideAppConfig(url)`; ohne Angabe lautet die URL `assets/config.json`. |
| AK-5 | `provideAppConfig(url)` nutzt `provideAppInitializer` und lädt die Konfiguration beim App-Start. |
| AK-6 | `config.ts` enthält keinen Import von `environment` und keinen Verweis auf `environments/environment`. |
| AK-7 | Der Generator entscheidet kein Environment; `AddCommandProcessor().Angular()` hat keinen Parameter für einen Umgebungspfad. |
| AK-8 | Der Command Processor liest die URL über `this.config.setting.commandUrl`. |
| AK-9 | Die Konfigurationsdatei enthält `{ "commandUrl": "..." }`. |
| AK-10 | Der Konsument kann den Wert zur Laufzeit mit `AppConfig.set({ commandUrl: '...' })` überschreiben. |
| AK-11 | Die Konfiguration wird beim App-Start geladen, bevor die erste Komponente den Command Processor verwendet. |

## 5. Nicht-Ziele

- Keine Erzeugung der Konfigurationsdatei; der Konsument legt sie an.
- Keine Erzeugung von `app.config.ts` oder `angular.json`.
- Keine Entscheidung über Environments im Generator.
- Keine Unterstützung für andere Frameworks als Angular.

## 6. Offene Punkte

- Ob die Konfiguration auch aus einem anderen Format als JSON gelesen werden soll, steht aus.
- Eine Prüfung mit `tsc --strict` in einem Angular-Projekt steht aus.
