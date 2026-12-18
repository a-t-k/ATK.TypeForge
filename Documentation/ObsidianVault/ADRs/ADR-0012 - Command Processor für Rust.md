---
tags:
  - adr
  - adr/0012
  - stand/2026-12-18
stand: 2026-12-18
status: akzeptiert
---

> 📖 **Begriffe:** Alle Fachbegriffe sind im
> [[Glossar - Ubiquitous Language|Glossar – Ubiquitous Language]] erklärt.

## 1. Kontext

Der [[Glossar - Ubiquitous Language#Command Processor|Command Processor]] wird für Angular, PHP und Python ausgeliefert. Rust-Dienste brauchen denselben Dienst: die generierten [[Glossar - Ubiquitous Language#Command|Commands]] per HTTP-POST an die Command-URL senden und die Antwort dekodieren. Rust bringt keinen HTTP-Client in der Standardbibliothek mit, kennt keine Exceptions und hat kein `null`. Das [[Glossar - Ubiquitous Language#Command-Interface|Command-Interface]] ist ein leeres Trait `pub trait ICommand<T> {}`.

## 2. Entscheidung

Der Rust-Generator liefert auf Wunsch einen Command Processor im [[Glossar - Ubiquitous Language#Zielordner|Zielordner]] mit:

- Der Aufruf erfolgt über `AddCommandProcessor().Rust()` auf dem Generator im Modus [[Glossar - Ubiquitous Language#SeparatedFiles|SeparatedFiles]].
- Die Datei `web_command_processor.rs` liegt auf der Wurzelebene neben dem Command-Interface.
- Die Datei entsteht als `BuildFile` mit `BuildFiLeType.CommandProcessor`; die `lib.rs` exportiert `WebCommandProcessor` mit `pub mod web_command_processor;` und `pub use web_command_processor::WebCommandProcessor;`.
- Die Datei liegt als T4-Template unter `Templates/Rust/CommandProcessor/Rust/`.
- Der Name des Command-Interface in `web_command_processor.rs` folgt `SetRequestCommandInterfaceNameForGeneratedCommands`.
- Der Konstruktor `new(command_url)` nimmt die Command-URL als Parameter.
- `execute` nutzt `reqwest::blocking::Client`, `execute_async` nutzt `reqwest::Client` mit tokio; beide geben `Result<T, WebCommandException>` zurück.
- `WebCommandException` ist ein Enum mit `Http(String)`, `Status(u16, String)` und `Json(String)` und implementiert `Display` und `std::error::Error`.
- Die Commands bleiben unverändert; `execute` verlangt `C: ICommand<T> + Serialize` und `T: DeserializeOwned`, `serde_json::to_string(command)` enthält `$type` als erstes Feld.

## 3. Begründung

- `reqwest` ist der verbreitetste HTTP-Client in Rust und deckt blocking und async ab.
- `Result` und ein eigener Fehlertyp mit `Display` und `std::error::Error` sind der übliche Weg in Rust; Exceptions gibt es nicht.
- Das Command-Interface bleibt leer, damit die Commands nicht geändert werden müssen; `Serialize` und `DeserializeOwned` reichen für das Senden und Empfangen.
- `$type` bleibt durch die Feldreihenfolge vorn, ohne dass der Prozessor das JSON von Hand baut.
- Die Command-URL kommt als Konstruktor-Parameter, weil Rust keinen DI-Container in der Sprache hat.

## 4. Konsequenzen

- Die User Story `Command-Processor-Rust` liegt unter `Stories/Geschlossen/` und beschreibt das Verhalten in AK-1 bis AK-15.
- `CommandProcessorFramework` enthält den Wert `Rust`; `ICommandProcessorSelector` enthält `Rust()`.
- `RustRenderer` implementiert `SupportsCommandProcessor` und `RenderCommandProcessor`.
- `CommandProcessorFile` enthält `TypeName`, damit die `lib.rs` bei snake_case-Dateinamen den Typnamen `WebCommandProcessor` exportiert.
- Das Glossar nennt die Rust-Datei im Eintrag `Command Processor`.
- Geprüft mit Rust 1.100.1: `cargo check` und `cargo clippy --all-targets -- -D warnings` sind grün. Integrationstests decken `execute`, `execute_async`, Statusfehler und das Panikverhalten von `execute` im tokio-Runtime ab. Ein eigenes Trait `WebCommand` mit `to_json()` wurde prototypisch geprüft und verworfen, weil es die Commands und das Command-Interface ändert.

## 5. Alternativen

| Alternative | Warum nicht |
|---|---|
| `ureq` fest einbauen | Kein async; `reqwest` deckt beides ab |
| `hyper` fest einbauen | Zu low-level für einen mitgelieferten Prozessor |
| Eigenes Trait `WebCommand` mit `to_json()` | Ändert die Commands und das Command-Interface |
| `execute` ohne tokio-Hinweis | `reqwest::blocking` panikt in einem tokio-Runtime |

## 6. Verweise

- [[ADR-0007 - Command Processor als Teil der Generierung]]
- [[ADR-0009 - WebCommandProcessor statt CommandProcessor]]
- [[ADR-0010 - Command Processor für PHP]]
- [[ADR-0011 - Command Processor für Python]]
- [[Command-Processor-Rust - User Story]]
- [[Rust-Generierung - User Story]]
