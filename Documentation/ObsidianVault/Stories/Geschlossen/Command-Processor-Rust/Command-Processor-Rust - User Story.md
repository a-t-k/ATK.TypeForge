---
tags:
  - convert/to/Rust
  - user-story
  - status/geschlossen
  - stand/2026-12-18
stand: 2026-12-18
gehoert-zu: "[[User Stories]]"
workflow: "[[Workflow Command-Processor-Rust]]"
---

> 📖 **Begriffe:** Alle Fachbegriffe sind im
> [[Glossar - Ubiquitous Language|Glossar – Ubiquitous Language]] erklärt.

## 1. Die User Story

Als Entwicklerin eines Rust-Dienstes möchte ich mit den generierten [[Glossar - Ubiquitous Language#Command|Commands]] über einen fertigen [[Glossar - Ubiquitous Language#Command Processor|Command Processor]] mit dem C#-Backend kommunizieren, damit ich den HTTP-Aufruf und die JSON-Serialisierung nicht in jedem Projekt neu schreiben muss.

## 2. Worum geht es?

Die Bibliothek `ATK.TypeForge` erzeugt Rust-Typen aus C#-Typen. Damit ein Rust-Dienst die Commands auch ausführen kann, liefert der Generator auf Wunsch einen Command Processor im [[Glossar - Ubiquitous Language#Zielordner|Zielordner]] mit. Die Datei liegt auf der Wurzelebene neben dem [[Glossar - Ubiquitous Language#Command-Interface|Command-Interface]] und wird von der `lib.rs` exportiert.

Der Command Processor sendet die Commands per HTTP-POST an die Command-URL. Er nutzt die generierten Commands unverändert: `serde_json::to_string(command)` enthält `$type` als erstes Feld, sodass der C#-ModelBinder das Command wieder deserialisieren kann.

Rust kennt keine Exceptions. `execute` und `execute_async` geben deshalb `Result<T, WebCommandException>` zurück. `WebCommandException` ist ein Enum mit `Http`, `Status` und `Json` und implementiert `Display` und `std::error::Error`.

Als HTTP-Client dient `reqwest`: `execute` nutzt die blocking-Variante, `execute_async` die asynchrone Variante mit tokio. Der Konsument braucht die Crates `reqwest` (Features `blocking` und `json`), `serde` (Feature `derive`), `serde_json` und für `execute_async` `tokio`.

Die Command-URL kommt als Konstruktor-Parameter. Wie sie zur Laufzeit aus Umgebungsvariablen oder der Konfiguration gelesen wird, entscheidet der Konsument.

## 3. Ablauf

1. Der Aufrufer erstellt den Generator und wählt `Rust` und `SeparatedFiles`.
2. Der Aufrufer setzt Command-Interface, Filter-Interface und Rückgabetyp und übergibt die Command-Typen.
3. Der Aufrufer ruft `AddCommandProcessor().Rust()` auf.
4. Der Generator erzeugt die Typdateien wie gewohnt und ergänzt `web_command_processor.rs` im Wurzelordner.
5. Die `lib.rs` exportiert `WebCommandProcessor` mit `pub mod web_command_processor;` und `pub use web_command_processor::WebCommandProcessor;`.
6. Der Konsument erzeugt `WebCommandProcessor::new(command_url)` und ruft `execute(&command)` oder `execute_async(&command).await` auf.

## 4. Akzeptanzkriterien

| Nr. | Kriterium |
|---|---|
| AK-1 | Der Aufruf erfolgt über `AddCommandProcessor().Rust()` auf dem Generator im Modus [[Glossar - Ubiquitous Language#SeparatedFiles|SeparatedFiles]]. |
| AK-2 | `AddCommandProcessor().Rust()` liefert die Datei `web_command_processor.rs` im [[Glossar - Ubiquitous Language#Zielordner|Zielordner]] auf der Wurzelebene. |
| AK-3 | Die Datei entsteht als `BuildFile` mit `BuildFiLeType.CommandProcessor`. |
| AK-4 | `web_command_processor.rs` enthält die Struktur `WebCommandProcessor` mit `new`, `command_url`, `execute` und `execute_async`. |
| AK-5 | Der Konstruktor `new(command_url)` nimmt die Command-URL als Parameter. |
| AK-6 | `execute` nutzt `reqwest::blocking::Client` und gibt `Result<T, WebCommandException>` zurück. |
| AK-7 | `execute_async` nutzt `reqwest::Client` und gibt `Result<T, WebCommandException>` zurück. |
| AK-8 | `execute` und `execute_async` senden `serde_json::to_string(command)` mit `$type` als erstem Feld. |
| AK-9 | `execute` und `execute_async` liefern die dekodierte Antwort; bei Status außerhalb 200 bis 299 geben sie `WebCommandException::Status` mit Status und Antwortkörper zurück. |
| AK-10 | `WebCommandException` ist ein Enum mit `Http(String)`, `Status(u16, String)` und `Json(String)` und implementiert `Display` und `std::error::Error`. |
| AK-11 | Der Name des Command-Interface in `web_command_processor.rs` folgt `SetRequestCommandInterfaceNameForGeneratedCommands`. |
| AK-12 | Die `lib.rs` exportiert `WebCommandProcessor` mit `pub mod web_command_processor;` und `pub use web_command_processor::WebCommandProcessor;`. |
| AK-13 | Ohne Aufruf von `AddCommandProcessor()` entstehen keine Dateien des Command Processors. |
| AK-14 | Die Datei beginnt mit dem Warnhinweis `// Auto-generated from C# code` und den `use`-Anweisungen. |
| AK-15 | Der Command Processor braucht keine Änderung an den generierten Commands; `$type` bleibt durch die Feldreihenfolge vorn. |

## 5. Nicht-Ziele

- Keine Erzeugung einer Konfigurationsdatei; die Command-URL kommt als Konstruktor-Parameter.
- Keine Erzeugung von `Cargo.toml` oder `Cargo.lock`.
- Keine Bindung an einen anderen HTTP-Client als `reqwest`.
- Keine Auslieferung im Modus [[Glossar - Ubiquitous Language#OneFile|OneFile]].
- Keine Änderung am Command-Interface `pub trait ICommand<T> {}`.

## 6. Offene Punkte

- `execute` darf nicht in einem tokio-Runtime aufgerufen werden; `reqwest::blocking` panikt dort. Der Aufrufer nutzt in einem async-Kontext `execute_async`.
