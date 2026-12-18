---
tags:
  - convert/to/Python
  - workflow
  - status/geschlossen
  - stand/2026-12-18
stand: 2026-12-18
gehoert-zu: "[[Command-Processor-Python - User Story]]"
---

> 📖 **Begriffe:** Alle Fachbegriffe sind im
> [[Glossar - Ubiquitous Language|Glossar – Ubiquitous Language]] erklärt.

## 1. Die User Story

Als Entwicklerin eines Python-Dienstes möchte ich mit den generierten [[Glossar - Ubiquitous Language#Command|Commands]] über einen fertigen [[Glossar - Ubiquitous Language#Command Processor|Command Processor]] mit dem C#-Backend kommunizieren.

## 2. Worum geht es?

Der Workflow zeigt, wie der Command Processor an die generierten Typen kommt und wie der Konsument ihn verwendet. Die Schritte bis zum Rendern der Typen sind dieselben wie bei der Python-Generierung; der Command Processor ist eine zusätzliche Datei im Wurzelordner.

## 3. Ablauf

```mermaid
flowchart TD
    A[Generator erstellen] --> B[Python und SeparatedFiles wählen]
    B --> C[Command-Interface, Filter und Rückgabetyp setzen]
    C --> D[Command-Typen übergeben]
    D --> E[AddCommandProcessor aufrufen]
    E --> F[Python wählen]
    F --> G[Typdateien rendern]
    G --> H[WebCommandProcessor.py ergänzen]
    H --> I[__init__.py um Export ergänzen]
    I --> J[Dateien in den Zielordner schreiben]
```

## 4. Ausführung

```mermaid
flowchart TD
    A[WebCommandProcessor mit command_url] --> B{Client gesetzt?}
    B -->|nein| C[urllib.request POST]
    B -->|ja| D[Client post]
    C --> E[Antwort und Status]
    D --> E
    E --> F{Status 200 bis 299?}
    F -->|ja| G[json.loads und Rückgabe]
    F -->|nein| H[WebCommandException mit Status und Body]
```

## 5. Dateien im Wurzelordner

```mermaid
flowchart TD
    A[Zielordner] --> B[ICommand.py]
    A --> C[__init__.py]
    A --> D[WebCommandProcessor.py]
    C --> E[from .WebCommandProcessor import WebCommandProcessor]
```
