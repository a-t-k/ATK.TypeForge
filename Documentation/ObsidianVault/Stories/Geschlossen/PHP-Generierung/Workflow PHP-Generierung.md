---
tags:
  - convert/to/PHP
  - workflow
  - status/geschlossen
  - stand/2026-12-18
stand: 2026-12-18
gehoert-zu: "[[PHP-Generierung - User Story]]"
---

> 📖 **Begriffe:** Alle Fachbegriffe sind im
> [[Glossar - Ubiquitous Language|Glossar – Ubiquitous Language]] erklärt.

## 1. Die User Story

Als Entwicklerin eines Backends möchte ich PHP-Typen aus meinen C#-Typen erzeugen lassen, damit ein PHP-Frontend oder ein PHP-Dienst dieselbe Typstruktur wie das Backend verwendet.

## 2. Worum geht es?

Der Workflow zeigt den Weg von der Typauswahl bis zu den geschriebenen PHP-Dateien. Die Pipeline ist dieselbe wie bei TypeScript; der Unterschied liegt im Renderer und im Typ-Mapping.

## 3. Ablauf

```mermaid
flowchart TD
    A[Generator erstellen] --> B[Zielsprache Php wählen]
    B --> C[Modus wählen]
    C --> D[Command-Interface, Filter und Rückgabetyp setzen]
    D --> E[Command-Typen und weitere Typen übergeben]
    E --> F[Abhängigkeiten rekursiv auflösen]
    F --> G[Typ-Metadaten erzeugen und deduplizieren]
    G --> H{Modus}
    H -->|OneFile| I[Alle Typen in eine PHP-Datei rendern]
    H -->|SeparatedFiles| J[Je Typ eine PHP-Datei rendern]
    J --> K[Namenskollisionen mit Suffix auflösen]
    K --> L[index.php je Ordner und autoload.php erzeugen]
    I --> M[Dateien in den Zielordner schreiben]
    L --> M
```

## 4. JSON-Deserialisierung

```mermaid
flowchart TD
    A[PHP-Command] --> B[Eigenschaft $type mit Typname]
    A --> C[jsonSerialize]
    C --> D[$type als erstes Feld]
    D --> E[json_encode]
    E --> F[C#-ModelBinder liest $type]
    F --> G[Command in C# deserialisiert]
```

## 5. Typauflösung

```mermaid
flowchart TD
    A[Typ] --> B{Nullable?}
    B -->|ja| C[Basistyp mit ?]
    B -->|nein| D{Einfacher Werttyp?}
    C --> D
    D -->|ja| E[Keine Abhängigkeit]
    D -->|nein| F{Sammlung?}
    F -->|ja| G[Elementtyp auflösen, array mit PHPDoc]
    F -->|nein| H{Generisch?}
    H -->|ja| I[Typargumente und Definition ergänzen]
    H -->|nein| J[Typ ergänzen]
    G --> K[Eigenschaften, Basisklasse und Interfaces auflösen]
    I --> K
    J --> K
    K --> L[Dubletten und ignorierte Typen entfernen]
```
