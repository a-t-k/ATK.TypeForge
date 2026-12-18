---
tags:
  - convert/to/Rust
  - workflow
  - status/geschlossen
  - stand/2026-12-18
stand: 2026-12-18
gehoert-zu: "[[Rust-Generierung - User Story]]"
---

> 📖 **Begriffe:** Alle Fachbegriffe sind im
> [[Glossar - Ubiquitous Language|Glossar – Ubiquitous Language]] erklärt.

## 1. Die User Story

Als Entwicklerin eines Backends möchte ich Rust-Typen aus meinen C#-Typen erzeugen lassen, damit ein Rust-Dienst dieselbe Typstruktur wie das Backend verwendet.

## 2. Worum geht es?

Der Workflow zeigt den Weg von der Typauswahl bis zu den geschriebenen Rust-Dateien. Die Pipeline ist dieselbe wie bei TypeScript, PHP und Python; der Unterschied liegt im Renderer und im Typ-Mapping.

## 3. Ablauf

```mermaid
flowchart TD
    A[Generator erstellen] --> B[Zielsprache Rust wählen]
    B --> C[Modus wählen]
    C --> D[Command-Interface, Filter und Rückgabetyp setzen]
    D --> E[Command-Typen und weitere Typen übergeben]
    E --> F[Abhängigkeiten rekursiv auflösen]
    F --> G[Typ-Metadaten erzeugen und deduplizieren]
    G --> H{Modus}
    H -->|OneFile| I[Alle Typen in eine Rust-Datei rendern]
    H -->|SeparatedFiles| J[Je Typ eine Rust-Datei rendern]
    J --> K[Namenskollisionen mit Suffix auflösen]
    K --> L[mod.rs je Ordner und lib.rs im Zielordner erzeugen]
    I --> M[Dateien in den Zielordner schreiben]
    L --> M
```

## 4. JSON-Deserialisierung

```mermaid
flowchart TD
    A[Rust-Command] --> B[Feld type_name mit Typname]
    A --> C[to_json]
    C --> D[$type als erstes Feld]
    D --> E[serde_json]
    E --> F[C#-ModelBinder liest $type]
    F --> G[Command in C# deserialisiert]
```

## 5. Typauflösung

```mermaid
flowchart TD
    A[Typ] --> B{Nullable?}
    B -->|ja| C[Option mit Basistyp]
    B -->|nein| D{Einfacher Werttyp?}
    C --> D
    D -->|ja| E[Keine Abhängigkeit]
    D -->|nein| F{Sammlung?}
    F -->|ja| G[Elementtyp auflösen, Vec oder HashMap]
    F -->|nein| H{Generisch?}
    H -->|ja| I[Typargumente und Definition ergänzen]
    H -->|nein| J[Typ ergänzen]
    G --> K[Eigenschaften, Basisklasse und Interfaces auflösen]
    I --> K
    J --> K
    K --> L[Dubletten und ignorierte Typen entfernen]
```
