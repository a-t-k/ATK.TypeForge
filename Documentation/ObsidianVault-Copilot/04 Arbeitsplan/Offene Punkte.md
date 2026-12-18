---
tags:
  - copilot
  - arbeitsplan
  - stand/2026-12-18
stand: 2026-12-18
---

## Priorisiert

### P1 — Korrektheit

- [x] OneFile: `Interface` mit rendern (`OneFileGeneratorWithMetaData.GenerateString`, Filter `Class or Interface`) — erledigt 2026-12-17
- [x] Importpfade nach Kollision: kollisionsbereinigten Dateinamen verwenden (`SeparatedFilesGeneratorWithMetaData`, `PreventNameCollision` vor dem Rendern oder Namensauflösung über `FileMetadata`) — erledigt 2026-12-17
- [x] `ClassGeneratorType.GetInterfaceNames`: Typparameter statt `Resolve(type)` einsetzen — erledigt 2026-12-17
- [x] `TypeDependencyResolver`: `null` in `ignoreTypes` abfangen oder Pflicht-Setter validieren — erledigt 2026-12-17

### P2 — Typ-Mapping

- [x] `object[]` → `any[]` — erledigt 2026-12-17
- [x] `Dictionary<K,V>` → `{ [key: K]: V }` oder Doku anpassen — erledigt 2026-12-17
- [x] `DateOnly`, `TimeSpan`, `DateTimeOffset` → `string` — erledigt 2026-12-17
- [x] `Aggregate` ohne Seed durch `string.Join` ersetzen — erledigt 2026-12-17

### P3 — Aufräumen

- [x] Dreifach kopierten `GetTypeScriptFieldTypeName` entfernen — erledigt 2026-12-17
- [x] Ungenutzte Pakete aus `ATK.TypeForge.csproj` entfernen — erledigt 2026-12-17
- [x] Toten Code entfernen (`RootFolder`, `BuildFilePath`, `ReturnTypeName`, `GeneratedCode`, `Classes`, `GenerationTime`, `Version`) — erledigt 2026-12-17
- [x] Statischen Zustand durch Instanzzustand ersetzen — erledigt 2026-12-17
- [x] CS8618-Warnungen in Tests beheben — erledigt 2026-12-17

### P4 — Doku

- [x] Haupt-Vault: `ObsidianVault-Copilot` in Skill erwähnt, aber nicht vorhanden — jetzt angelegt
- [x] Offene Punkte der User Story aktualisieren (DateOnly, Dictionary, Record/Struct, SetReturnTypeOfCommands, Methodennamen) — erledigt 2026-12-17
- [x] Structs und Records wie Klassen behandeln — erledigt 2026-12-17
- [x] README: `GenerateTypeScript()`/`Build()` an tatsächliche API anpassen — erledigt 2026-12-17

### P5 — Mehrsprachigkeit

- [x] Sprachneutrale Pipeline von TypeScript-Renderer trennen (siehe `01 Projekt-Wissen/Mehrsprachigkeit.md`) — erledigt 2026-12-17
- [x] `TypeNameResolver` als Strategie pro Sprache — erledigt 2026-12-17
- [x] `TypeScriptImportDependency` → `ImportDependency` — erledigt 2026-12-17
- [x] `BuildFiLeType` neutral benennen (`GeneratedSource`, `FolderExportFile`, `IndexFile`) — erledigt 2026-12-17
- [x] `Generator` um weitere Sprachmethoden erweiterbar machen — erledigt 2026-12-17
- [x] Zweite Zielsprache als Machbarkeitsnachweis umsetzen — PHP umgesetzt 2026-12-18 (User Story `PHP-Generierung`)

### P6 — PHP-Feinschliff

- [ ] OneFile mit mehreren Namensräumen (bracketed namespaces oder Suffix)
- [ ] `use`-Alias bei Namenskollision
- [ ] PHP-Templates in `ATK.TypeForge.csproj` sind eingetragen; `t4`-Aufruf dokumentiert

### P7 — Python-Umsetzung

- [x] User Story `Python-Generierung` mit Workflow und Testfällen angelegt — erledigt 2026-12-18
- [x] Glossar um Python-Bezüge ergänzt — erledigt 2026-12-18
- [x] `PythonTypeNameResolver` anlegen — erledigt 2026-12-18
- [x] Python-T4-Templates unter `Templates/Python/SeparatedFiles/**` anlegen und mit `t4` umwandeln — erledigt 2026-12-18
- [x] `PythonRenderer` implementieren — erledigt 2026-12-18
- [x] `PythonGenerator` implementieren und `Generator.Python` ergänzen — erledigt 2026-12-18
- [x] Tests (`PythonTypeNameResolverTests`, `PythonGeneratorTests`, `PythonGenerationTests`) — erledigt 2026-12-18
- [x] Generierte Dateien mit `python -m py_compile` und Import prüfen — erledigt 2026-12-18
- [x] README.md und README.de.md um Python ergänzen — erledigt 2026-12-18
- [x] Fortschritt in `03 Aktueller Stand/Python-Umsetzung.md` festhalten — erledigt 2026-12-18

### P8 — Rust-Umsetzung

- [x] User Story `Rust-Generierung` mit Workflow und Testfällen angelegt — erledigt 2026-12-18
- [x] Glossar um Rust-Bezüge ergänzt — erledigt 2026-12-18
- [x] `RustTypeNameResolver` anlegen (`i8` bis `u64`, `f32`/`f64`, `String`, `bool`, `serde_json::Value`, `Vec<T>`, `HashMap<K, V>`, `Option<T>`) — erledigt 2026-12-18
- [x] Rust-T4-Templates unter `Templates/Rust/SeparatedFiles/**` anlegen und mit `t4` umwandeln — erledigt 2026-12-18
- [x] `RustRenderer` implementieren (`.rs`, `mod.rs` je Ordner, `lib.rs` im Zielordner, `use crate::...`, `///`-Kommentare) — erledigt 2026-12-18
- [x] `RustGenerator` implementieren und `Generator.Rust` ergänzen — erledigt 2026-12-18
- [x] Tests (`RustTypeNameResolverTests`, `RustGeneratorTests`, `RustGenerationTests`) — erledigt 2026-12-18
- [ ] Generierte Dateien mit `cargo check` prüfen (Rust-Toolchain lokal nicht installiert)
- [x] README.md und README.de.md um Rust ergänzen — erledigt 2026-12-18
- [x] Fortschritt in `03 Aktueller Stand/Rust-Umsetzung.md` festhalten — erledigt 2026-12-18

### P9 — Command Processor

- [x] User Story `Command-Processor` mit Workflow und Testfällen angelegt — erledigt 2026-12-18
- [x] `AddCommandProcessor().Angular()` auf dem TypeScript-Generator — erledigt 2026-12-18
- [x] T4-Templates unter `Templates/TypeScript/CommandProcessor/Angular/` — erledigt 2026-12-18
- [x] Tests (`CommandProcessorTests`, `TypeScriptGenerationTests`) — erledigt 2026-12-18
- [x] ADR-0007 und Glossar-Eintrag `Command Processor` — erledigt 2026-12-18
- [x] README.md und README.de.md um den Abschnitt `Command Processor` ergänzt — erledigt 2026-12-18
- [x] User Story `Command-Konfiguration` mit Workflow und Testfällen angelegt — erledigt 2026-12-18
- [x] Skill `angular` unter `.github/skills/angular/SKILL.md` angelegt — erledigt 2026-12-18
- [x] ADR-0008 `Skill Angular` angelegt — erledigt 2026-12-18
- [x] README.md und README.de.md um Angular-Einrichtung und Komponenten-Beispiel ergänzt — erledigt 2026-12-18
- [x] Command Processor für PHP (`AddCommandProcessor().Php()`, `WebCommandProcessor.php`, `WebCommandException.php`, ext-curl und optionaler PSR-18-Client) — erledigt 2026-12-18
- [x] User Story `Command-Processor-PHP` mit Workflow und Testfällen angelegt — erledigt 2026-12-18
- [x] ADR-0010 `Command Processor für PHP` angelegt — erledigt 2026-12-18
- [x] Command Processor für Python (`AddCommandProcessor().Python()`, `WebCommandProcessor.py`, urllib und optionaler Client, `execute_async`) — erledigt 2026-12-18
- [x] User Story `Command-Processor-Python` mit Workflow und Testfällen angelegt — erledigt 2026-12-18
- [x] ADR-0011 `Command Processor für Python` angelegt — erledigt 2026-12-18
- [x] Command Processor für Rust (`AddCommandProcessor().Rust()`, `web_command_processor.rs`, `WebCommandProcessor`, `WebCommandException`, reqwest blocking und async) — erledigt 2026-12-18
- [x] User Story `Command-Processor-Rust` mit Workflow und Testfällen angelegt — erledigt 2026-12-18
- [x] ADR-0012 `Command Processor für Rust` angelegt — erledigt 2026-12-18
- [x] Command Processor für React (`AddCommandProcessor().React()`, `webCommandProcessor.ts`, `config.ts`, `useWebCommand.ts`) — erledigt 2026-12-18
- [ ] Weitere Frameworks (Vue, Svelte)
- [ ] Command Processor im Modus OneFile
- [ ] Prüfung der erzeugten Dateien mit `tsc --strict` in einem Angular-Projekt
