---
tags:
  - convert/to/TypeScript
  - testfall
  - status/geschlossen
  - stand/2026-12-18
stand: 2026-12-18
gehoert-zu: "[[Command-Processor - User Story]]"
---

> 📖 **Begriffe:** Alle Fachbegriffe sind im
> [[Glossar - Ubiquitous Language|Glossar – Ubiquitous Language]] erklärt.

## 1. Die User Story

Als Entwicklerin eines Angular-Frontends möchte ich mit den generierten [[Glossar - Ubiquitous Language#Command|Commands]] über einen fertigen [[Glossar - Ubiquitous Language#Command Processor|Command Processor]] mit dem Backend kommunizieren.

## 2. Worum geht es?

Die Testfälle prüfen die Akzeptanzkriterien der [[Command-Processor - User Story]] durch Ausführen der Tests und Sichtprüfung der erzeugten Dateien.

## 3. Testfälle

| Nr. | Schritt | Erwartung | Kriterium |
|---|---|---|---|
| TF-1 | `dotnet test` ausführen | Alle Tests sind grün. | AK-1 bis AK-16 |
| TF-2 | `CommandProcessorTests.AddCommandProcessor_Angular_AddsFilesToRootFolder` ausführen | Es entstehen `webCommandProcessor.ts`, `base.http.ts` und `config.ts` mit `BuildFiLeType.CommandProcessor` im Wurzelordner. | AK-2, AK-3, AK-4 |
| TF-3 | `CommandProcessorTests.AddCommandProcessor_UsesConfiguredInterfaceName` ausführen | `webCommandProcessor.ts` importiert `IMyCommand` aus `./IMyCommand` und nutzt `IMyCommand<T>` in `executeAsync`. | AK-6, AK-7 |
| TF-4 | `CommandProcessorTests.AddCommandProcessor_ConfigReadsCommandUrlAtRuntime` ausführen | `config.ts` enthält `AppSettings` mit `commandUrl`, `AppConfig` mit `load(url)` und `provideAppConfig(url)`; kein `environment`-Import. | AK-9, AK-10 |
| TF-5 | `CommandProcessorTests.AddCommandProcessor_OnPhp_ThrowsNotSupportedException` ausführen | Der Aufruf wirft `NotSupportedException`. | AK-14 |
| TF-6 | `CommandProcessorTests.AddCommandProcessor_OnPython_ThrowsNotSupportedException` ausführen | Der Aufruf wirft `NotSupportedException`. | AK-14 |
| TF-7 | `CommandProcessorTests.AddCommandProcessor_OnRust_ThrowsNotSupportedException` ausführen | Der Aufruf wirft `NotSupportedException`. | AK-14 |
| TF-8 | `TypeScriptGenerationTests.SeparatedFiles_WithAngularCommandProcessor_GeneratesFilesInRoot` ausführen | `webCommandProcessor.ts` enthält `WebCommandProcessor`, `execute`, `executeAsync` und die Importe; `base.http.ts` enthält `BaseHttp`; `config.ts` enthält `AppConfig`; die Wurzel-`index.ts` exportiert alle drei Dateien; die `api.ts` exportiert sie nicht. | AK-5, AK-6, AK-8, AK-9, AK-11, AK-12 |
| TF-9 | `TypeScriptGenerationTests.SeparatedFiles_WithoutCommandProcessor_GeneratesNoCommandProcessorFiles` ausführen | Ohne Aufruf entstehen keine Dateien des Command Processors. | AK-13 |
| TF-10 | Generierte Datei öffnen | Die Datei beginnt mit dem Hinweis `Delivered by ATK.TypeForge. Changes are overwritten when the types are regenerated.` | AK-15 |
| TF-11 | `webCommandProcessor.execute(command)` in einem Angular-Projekt ausführen | Der HTTP-POST enthält `JSON.stringify(command)` mit `$type` als erstem Feld. | AK-16 |
