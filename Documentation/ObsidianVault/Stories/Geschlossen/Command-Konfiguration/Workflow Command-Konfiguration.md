---
tags:
  - convert/to/TypeScript
  - workflow
  - status/geschlossen
  - stand/2026-12-18
stand: 2026-12-18
gehoert-zu: "[[Command-Konfiguration - User Story]]"
---

> 📖 **Begriffe:** Alle Fachbegriffe sind im
> [[Glossar - Ubiquitous Language|Glossar – Ubiquitous Language]] erklärt.

## 1. Die User Story

Als Entwicklerin eines Angular-Frontends möchte ich die Command-URL zur Laufzeit konfigurieren, damit dasselbe Frontend gegen verschiedene Backends und Umgebungen laufen kann.

## 2. Worum geht es?

Der Workflow zeigt, wie die Konfiguration beim App-Start geladen wird und wie der Command Processor sie verwendet. Der Generator liefert nur den Mechanismus; die Datei und der Wert kommen vom Konsumenten.

## 3. Ablauf

```mermaid
flowchart TD
    A[app.config.ts] --> B[provideAppConfig mit URL]
    B --> C[provideAppInitializer]
    C --> D[AppConfig.load]
    D --> E[JSON-Datei laden]
    E --> F[AppConfig.set]
    F --> G[AppConfig.setting.commandUrl]
    G --> H[WebCommandProcessor.servicePath]
    H --> I[HTTP-POST mit Command]
```

## 4. Überschreiben zur Laufzeit

```mermaid
flowchart TD
    A[AppConfig.set] --> B[commandUrl überschreiben]
    B --> C[WebCommandProcessor liest neuen Wert]
    C --> D[HTTP-POST an neue URL]
```
