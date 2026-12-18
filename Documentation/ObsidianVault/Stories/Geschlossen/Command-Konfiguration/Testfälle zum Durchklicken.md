---
tags:
  - convert/to/TypeScript
  - testfall
  - status/geschlossen
  - stand/2026-12-18
stand: 2026-12-18
gehoert-zu: "[[Command-Konfiguration - User Story]]"
---

> 📖 **Begriffe:** Alle Fachbegriffe sind im
> [[Glossar - Ubiquitous Language|Glossar – Ubiquitous Language]] erklärt.

## 1. Die User Story

Als Entwicklerin eines Angular-Frontends möchte ich die Command-URL zur Laufzeit konfigurieren, damit dasselbe Frontend gegen verschiedene Backends und Umgebungen laufen kann.

## 2. Worum geht es?

Die Testfälle prüfen die Akzeptanzkriterien der [[Command-Konfiguration - User Story]] durch Ausführen der Tests und Sichtprüfung der erzeugten Dateien.

## 3. Testfälle

| Nr. | Schritt | Erwartung | Kriterium |
|---|---|---|---|
| TF-1 | `dotnet test` ausführen | Alle Tests sind grün. | AK-1 bis AK-11 |
| TF-2 | `CommandProcessorTests.AddCommandProcessor_ConfigReadsCommandUrlAtRuntime` ausführen | `config.ts` enthält `AppSettings` mit `commandUrl`, `AppConfig` mit `load(url)` und `provideAppConfig(url)`; kein `environment`-Import. | AK-1, AK-2, AK-4, AK-6 |
| TF-3 | `TypeScriptGenerationTests.SeparatedFiles_WithAngularCommandProcessor_GeneratesFilesInRoot` ausführen | `config.ts` enthält `AppSettings`, `commandUrl`, `AppConfig` und `provideAppConfig`; kein `environment`. | AK-1, AK-2, AK-4, AK-6 |
| TF-4 | Generierte `config.ts` öffnen | `load(url)` nutzt `fetch(url, { cache: 'no-store' })` und wirft bei einer Fehlerantwort einen Fehler mit Status. | AK-3 |
| TF-5 | Generierte `config.ts` öffnen | `provideAppConfig(url)` nutzt `provideAppInitializer`; ohne Angabe lautet die URL `assets/config.json`. | AK-4, AK-5 |
| TF-6 | Generierte `webCommandProcessor.ts` öffnen | Der Command Processor liest die URL über `this.config.setting.commandUrl`. | AK-8 |
| TF-7 | `assets/config.json` mit `{ "commandUrl": "http://localhost:5100/commands/" }` anlegen und App starten | Der Command Processor sendet an diese URL. | AK-9, AK-11 |
| TF-8 | `AppConfig.set({ commandUrl: '...' })` zur Laufzeit aufrufen | Der Command Processor sendet an die neue URL. | AK-10 |
