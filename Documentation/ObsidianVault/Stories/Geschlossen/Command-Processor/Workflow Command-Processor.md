---
tags:
  - convert/to/TypeScript
  - workflow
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

Der Workflow zeigt, wie der Command Processor an die generierten Typen kommt und wie der Konsument ihn verwendet. Die Schritte bis zum Rendern der Typen sind dieselben wie bei der TypeScript-Generierung; der Command Processor ist eine zusätzliche Dateigruppe im Wurzelordner.

## 3. Ablauf

```mermaid
flowchart TD
    A[Generator erstellen] --> B[TypeScript und SeparatedFiles wählen]
    B --> C[Command-Interface, Filter und Rückgabetyp setzen]
    C --> D[Command-Typen übergeben]
    D --> E[AddCommandProcessor aufrufen]
    E --> F[Framework wählen: Angular]
    F --> G[Typdateien rendern]
    G --> H[Dateien des Command Processors im Wurzelordner ergänzen]
    H --> I[Wurzel-index.ts um Exporte ergänzen]
    I --> J[Dateien in den Zielordner schreiben]
```

## 4. Verwendung im Angular-Projekt

```mermaid
flowchart TD
    A[app.config.ts] --> B[AppConfig providen]
    A --> C[BaseHttp providen]
    A --> D[WebCommandProcessor providen]
    A --> E[Window providen]
    B --> F[Laufzeit-Konfiguration mit commandUrl]
    D --> G[execute oder executeAsync]
    G --> H[HTTP-POST mit JSON.stringify]
    H --> I[$type als erstes Feld]
    I --> J[C#-ModelBinder deserialisiert das Command]
```

## 5. Dateien im Wurzelordner

```mermaid
flowchart TD
    A[Zielordner] --> B[ICommand.ts]
    A --> C[api.ts]
    A --> D[index.ts]
    A --> E[webCommandProcessor.ts]
    A --> F[base.http.ts]
    A --> G[config.ts]
    D --> H[exportiert api, webCommandProcessor, base.http, config]
```
