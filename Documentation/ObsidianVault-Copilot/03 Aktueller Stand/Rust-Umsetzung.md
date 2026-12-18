---
tags:
  - copilot
  - aktueller-stand
  - rust
stand: 2026-12-18
---

## Ziel

Vierte Zielsprache Rust umsetzen (User Story `Rust-Generierung`). Fortschritt hier festhalten, damit die Arbeit nach einem Neustart an der richtigen Stelle weitergeht.

## Stand

- [x] User Story `Rust-Generierung` angelegt (Story, Workflow, Testfälle) und in `Stories/User Stories.md` unter `### Offen` eingetragen
- [x] Glossar um Rust-Bezüge ergänzt (`Folder-Export`, `Command`, `Command-Interface`, `DTO`, `Enum`, `Generischer Typ`, `Generator`, `Interface`, `Namenskollision`, `Nullable`, `OneFile`, `SeparatedFiles`, `T4-Template`)
- [x] `RustTypeNameResolver` anlegen (`Rendering/RustTypeNameResolver.cs`) — erledigt 2026-12-18
- [x] Rust-T4-Templates unter `Templates/Rust/SeparatedFiles/**` anlegen und mit `t4` in `.cs` umwandeln — erledigt 2026-12-18
- [x] `RustRenderer` implementieren (`Rendering/RustRenderer.cs`) — erledigt 2026-12-18
- [x] `RustGenerator` implementieren (`Generators/Rust/RustGenerator.cs`) und `Generator.Rust` ergänzen — erledigt 2026-12-18
- [x] `ATK.TypeForge.csproj`: Rust-Templates eintragen, Titel/Beschreibung auf TypeScript, PHP, Python und Rust erweitern — erledigt 2026-12-18
- [x] Tests: `RustTypeNameResolverTests`, `RustGeneratorTests` — grün — erledigt 2026-12-18
- [x] Testprojekt `ATK.TypeForge.Sample`: `RustGenerationTests` — grün — erledigt 2026-12-18
- [ ] Generierte Rust-Dateien mit `cargo check` prüfen
- [x] Doku: README.md und README.de.md um Rust-Abschnitt, Komponenten, Voraussetzungen und Projektstruktur ergänzen — erledigt 2026-12-18
- [x] Copilot-Vault: Architektur, Mehrsprachigkeit, Arbeitsprotokoll, Offene Punkte aktualisieren — erledigt 2026-12-18

## Offene Punkte

- `decimal` hat in Rust keinen eigenen Typ; die Abbildung auf `f64` verliert Präzision. Eine Abbildung auf `rust_decimal::Decimal` oder `String` steht aus.
- `DateTime`, `DateTimeOffset` und `DateOnly` werden als `String` abgebildet; eine Abbildung auf `chrono`-Typen steht aus.
- Interfaces als Traits mit Getter-Methoden erfordern einen `impl`-Block je Struktur; ob Marker-Traits genügen, steht aus.
- Im Modus OneFile können Typen aus verschiedenen Namensräumen denselben Namen haben; eine Lösung (Suffix oder Import-Alias) steht aus.
- Bei Namenskollision wird nur die Datei umbenannt, nicht der Strukturname; Import-Aliase sind noch nicht umgesetzt.
- `cargo check` steht aus, weil lokal keine Rust-Toolchain installiert ist.

## Umsetzung

- `Rendering/RustNaming.cs` — `ToSnakeCase` für Dateinamen, Modulpfade und Feldnamen.
- `Rendering/RustTypeNameResolver.cs` — Typ-Mapping inklusive `Option<T>`, `Vec<T>`, `HashMap<K, V>` und Generika.
- `Rendering/RustMemberResolver.cs` — sammelt Eigenschaften inklusive Basisklassen für das Übernehmen der Vererbung.
- `Rendering/RustRenderer.cs` — Dateiendung `.rs`, `mod.rs` je Ordner, `lib.rs` im Zielordner, `use crate::...`, `///`-Kommentare.
- `Generators/Rust/RustGenerator.cs` — `OneFile()` und `SeparatedFiles()`.
- `ILanguageRenderer` um Default-Member erweitert (`GeneratesFolderExportForRootFolder`, `RequiresFolderExportForIntermediateFolders`, `GetFileName`, `RenderFolderExport(files, subFolderPaths)`), damit TypeScript, PHP und Python unverändert bleiben.
- `SeparatedFilesGeneratorWithRenderedTypes` erzeugt Zwischenordner-`mod.rs` und `pub mod` für Unterordner; `BuildedSeparatedFiles.Save` legt die Ordner je Build-Datei an.
- Warnhinweis-Template enthält `use std::collections::HashMap;`, `use serde::{Deserialize, Serialize};` und `use serde_repr::{Deserialize_repr, Serialize_repr};`.

## Werkzeuge

- Rust mit Edition 2021 oder neuer für `cargo check` und die Smoke-Tests (lokal nicht installiert)
- T4-Vorverarbeitung: `t4 <datei.tt> -c <Namespace.Klasse> -o <datei.cs>`

## Entscheidungen

- Rust-Zielversion: Edition 2021 oder neuer.
- Der Konsument braucht `serde` mit `derive`, `serde_json` und `serde_repr`; der Generator erzeugt keine `Cargo.toml`.
- Klassen, Structs und Records als `pub struct` mit `#[derive(Debug, Clone, Serialize, Deserialize)]` und `#[serde(rename_all = "camelCase")]`.
- Interfaces als `pub trait` mit Getter-Methoden; jede Struktur erhält einen `impl`-Block.
- Vererbung wird durch Übernahme der Basisklasseneigenschaften abgebildet, weil Rust keine Struktur-Vererbung kennt.
- Command-Interface als `pub trait ICommand<T> {}`; der Rückgabetyp steht im Kommentar `// implements ICommand<bool>`.
- Command-Eigenschaften als `Option<T>`.
- Enums als `#[repr(i32)] pub enum X` mit `#[derive(Debug, Clone, Copy, PartialEq, Eq, Serialize_repr, Deserialize_repr)]`.
- Jede Datei beginnt mit dem Warnhinweis `// Auto-generated from C# code` und den `use`-Anweisungen.
- C#-Namensraum wird in snake_case als Modulpfad abgebildet, zum Beispiel `atk/typeforge/sample/contracts`.
- Jeder Ordner erhält eine `mod.rs` mit `pub use` und `pub mod`, der Zielordner eine `lib.rs` als Index.
- Jeder Command enthält `#[serde(rename = "$type")] pub type_name: String` und `to_json()` mit `$type` als erstem Feld.
