---
tags:
  - convert/to/Rust
  - testfall
  - status/geschlossen
  - stand/2026-12-18
stand: 2026-12-18
gehoert-zu: "[[Command-Processor-Rust - User Story]]"
---

> 📖 **Begriffe:** Alle Fachbegriffe sind im
> [[Glossar - Ubiquitous Language|Glossar – Ubiquitous Language]] erklärt.

## 1. Die User Story

Als Entwicklerin eines Rust-Dienstes möchte ich mit den generierten [[Glossar - Ubiquitous Language#Command|Commands]] über einen fertigen [[Glossar - Ubiquitous Language#Command Processor|Command Processor]] mit dem C#-Backend kommunizieren.

## 2. Worum geht es?

Die Testfälle prüfen die Akzeptanzkriterien der [[Command-Processor-Rust - User Story]] durch Ausführen der Tests und Sichtprüfung der erzeugten Dateien.

## 3. Testfälle

| Nr. | Schritt | Erwartung | Kriterium |
|---|---|---|---|
| TF-1 | `dotnet test` ausführen | Alle Tests sind grün. | AK-1 bis AK-15 |
| TF-2 | `CommandProcessorTests.AddCommandProcessor_Rust_AddsFileToRootFolder` ausführen | Es entsteht `web_command_processor.rs` mit `BuildFiLeType.CommandProcessor` im Wurzelordner. | AK-1, AK-2, AK-3 |
| TF-3 | `CommandProcessorTests.AddCommandProcessor_Rust_UsesConfiguredInterfaceName` ausführen | `web_command_processor.rs` importiert `IMyCommand` aus `crate::i_my_command` und nutzt `IMyCommand<T>` in `execute`. | AK-4, AK-11 |
| TF-4 | `CommandProcessorTests.AddCommandProcessor_Rust_UsesReqwestAndResult` ausführen | `web_command_processor.rs` enthält `WebCommandException`, `execute`, `execute_async`, `reqwest::blocking::Client::new()`, `reqwest::Client::new()` und `serde_json::to_string(command)`. | AK-6, AK-7, AK-8, AK-10 |
| TF-5 | `CommandProcessorTests.AddCommandProcessor_Rust_IndexExportsCommandProcessorType` ausführen | Die `lib.rs` enthält `pub mod web_command_processor;` und `pub use web_command_processor::WebCommandProcessor;`. | AK-12 |
| TF-6 | `RustGenerationTests.SeparatedFiles_WithRustCommandProcessor_GeneratesFileInRoot` ausführen | `web_command_processor.rs` enthält `WebCommandProcessor`, `WebCommandException`, `execute`, `execute_async` und den Import des Command-Interface; die `lib.rs` exportiert den Typ. | AK-4, AK-6, AK-7, AK-9, AK-10, AK-12 |
| TF-7 | `RustGenerationTests.SeparatedFiles_WithoutCommandProcessor_GeneratesNoCommandProcessorFiles` ausführen | Ohne Aufruf entstehen keine Dateien des Command Processors. | AK-13 |
| TF-8 | Generierte Datei öffnen | Die Datei beginnt mit dem Warnhinweis `// Auto-generated from C# code` und den `use`-Anweisungen. | AK-14 |
| TF-9 | `cargo check` in einem Projekt mit `reqwest`, `serde`, `serde_json` und `tokio` ausführen | Keine Fehler und keine Warnungen. | AK-4, AK-6, AK-7, AK-10 |
| TF-10 | `WebCommandProcessor::new(url).execute(&command)` gegen einen lokalen HTTP-Server ausführen | Der Request-Body enthält `$type` als erstes Feld, danach die Eigenschaften; die Antwort wird als `Ok` zurückgegeben. | AK-8, AK-9 |
| TF-11 | `WebCommandProcessor::new(url).execute(&command)` gegen eine URL mit Status 404 ausführen | `Err(WebCommandException::Status(404, body))` wird zurückgegeben. | AK-9, AK-10 |
| TF-12 | `WebCommandProcessor::new(url).execute_async(&command).await` in einem tokio-Runtime ausführen | Der Request-Body enthält `$type` als erstes Feld; die Antwort wird als `Ok` zurückgegeben. | AK-7, AK-8, AK-9 |
