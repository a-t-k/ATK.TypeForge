---
tags:
  - convert/to/TypeScript
  - testfall
  - status/geschlossen
  - stand/2026-12-18
stand: 2026-12-18
gehoert-zu: "[[Command-Processor-React - User Story]]"
---

> 📖 **Begriffe:** Alle Fachbegriffe sind im
> [[Glossar - Ubiquitous Language|Glossar – Ubiquitous Language]] erklärt.

## 1. Die User Story

Als Entwicklerin eines React-Frontends möchte ich mit den generierten [[Glossar - Ubiquitous Language#Command|Commands]] über einen fertigen [[Glossar - Ubiquitous Language#Command Processor|Command Processor]] mit dem Backend kommunizieren.

## 2. Worum geht es?

Die Testfälle prüfen die Akzeptanzkriterien der [[Command-Processor-React - User Story]] durch Ausführen der Tests und Sichtprüfung der erzeugten Dateien.

## 3. Testfälle

| Nr. | Schritt | Erwartung | Kriterium |
|---|---|---|---|
| TF-1 | `dotnet test` ausführen | Alle Tests sind grün. | AK-1 bis AK-17 |
| TF-2 | `CommandProcessorTests.AddCommandProcessor_React_AddsFilesToRootFolder` ausführen | Es entstehen `webCommandProcessor.ts`, `config.ts` und `useWebCommand.ts` mit `BuildFiLeType.CommandProcessor` im Wurzelordner; `base.http.ts` entsteht nicht. | AK-2, AK-3, AK-4 |
| TF-3 | `CommandProcessorTests.AddCommandProcessor_React_UsesConfiguredInterfaceName` ausführen | `webCommandProcessor.ts` und `useWebCommand.ts` importieren `IMyCommand` aus `./IMyCommand` und nutzen `IMyCommand<T>`. | AK-6, AK-7 |
| TF-4 | `CommandProcessorTests.AddCommandProcessor_React_ConfigSupportsModuleAndProvider` ausführen | `config.ts` enthält `CommandSettings`, `configureCommands`, `getCommandUrl` und `loadCommandConfig`; `useWebCommand.ts` enthält `CommandProvider`, `useWebCommandProcessor` und `useWebCommand`; kein `environment`-Import. | AK-11, AK-12 |
| TF-5 | `CommandProcessorTests.AddCommandProcessor_React_UsesFetchByDefaultAndOptionalClient` ausführen | `webCommandProcessor.ts` enthält `WebCommandHttpClient`, den optionalen Konstruktor-Parameter, `fetch` und `httpClient.post`; Fehler setzen `status` und `body`; keine `WebCommandException`. | AK-8, AK-9, AK-10 |
| TF-6 | `CommandProcessorTests.AddCommandProcessor_React_IndexExportsCommandProcessorFiles` ausführen | Die Wurzel-`index.ts` exportiert `webCommandProcessor`, `config` und `useWebCommand`. | AK-13 |
| TF-7 | `TypeScriptGenerationTests.SeparatedFiles_WithReactCommandProcessor_GeneratesFilesInRoot` ausführen | `webCommandProcessor.ts` enthält `WebCommandProcessor`, `execute`, `executeAsync` und die Importe; `config.ts` und `useWebCommand.ts` enthalten die erwarteten Funktionen; die `api.ts` exportiert sie nicht. | AK-5, AK-6, AK-11, AK-12, AK-14 |
| TF-8 | `TypeScriptGenerationTests.SeparatedFiles_WithoutCommandProcessor_GeneratesNoCommandProcessorFiles` ausführen | Ohne Aufruf entstehen keine Dateien des Command Processors. | AK-15 |
| TF-9 | Generierte Datei öffnen | Die Datei beginnt mit dem Hinweis `Delivered by ATK.TypeForge. Changes are overwritten when the types are regenerated.` | AK-16 |
| TF-10 | `webCommandProcessor.executeAsync(command)` in einem React-Projekt ausführen | Der HTTP-POST enthält `JSON.stringify(command)` mit `$type` als erstem Feld. | AK-17 |
