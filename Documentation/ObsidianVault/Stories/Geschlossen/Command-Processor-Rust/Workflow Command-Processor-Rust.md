---
tags:
  - convert/to/Rust
  - workflow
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

Der Workflow zeigt, wie der Command Processor an die generierten Typen kommt und wie der Konsument ihn verwendet. Die Schritte bis zum Rendern der Typen sind dieselben wie bei der Rust-Generierung; der Command Processor ist eine zusätzliche Datei im Wurzelordner.

## 3. Ablauf

```mermaid
flowchart TD
    A[Generator erstellen] --> B[Rust und SeparatedFiles wählen]
    B --> C[Command-Interface, Filter und Rückgabetyp setzen]
    C --> D[Command-Typen übergeben]
    D --> E[AddCommandProcessor aufrufen]
    E --> F[Rust wählen]
    F --> G[Typdateien rendern]
    G --> H[web_command_processor.rs ergänzen]
    H --> I[lib.rs um pub mod und pub use ergänzen]
    I --> J[Dateien in den Zielordner schreiben]
```

## 4. Ausführung

```mermaid
flowchart TD
    A[WebCommandProcessor::new mit command_url] --> B{execute oder execute_async}
    B -->|execute| C[reqwest blocking POST]
    B -->|execute_async| D[reqwest async POST mit tokio]
    C --> E[Status und Text]
    D --> E
    E --> F{Status 200 bis 299?}
    F -->|ja| G[serde_json::from_str und Ok]
    F -->|nein| H[Err WebCommandException::Status]
```

## 5. Dateien im Wurzelordner

```mermaid
flowchart TD
    A[Zielordner] --> B[i_command.rs]
    A --> C[lib.rs]
    A --> D[web_command_processor.rs]
    C --> E[pub mod web_command_processor]
    C --> F[pub use web_command_processor::WebCommandProcessor]
```
