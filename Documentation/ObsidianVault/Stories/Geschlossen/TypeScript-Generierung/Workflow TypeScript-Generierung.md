---
tags:
  - convert/to/TypeScript
  - workflow
  - status/geschlossen
  - stand/2026-12-17
stand: 2026-12-17
gehoert-zu: "[[TypeScript-Generierung - User Story]]"
---

> 📖 **Begriffe:** Alle Fachbegriffe sind im
> [[Glossar - Ubiquitous Language|Glossar – Ubiquitous Language]] erklärt.

## 1. Die User Story

Als Entwicklerin eines Backends möchte ich TypeScript-Typen aus meinen C#-Typen erzeugen lassen, damit das Frontend immer dieselbe Typstruktur wie das Backend verwendet.

## 2. Worum geht es?

Der Workflow zeigt den Weg von der Typauswahl bis zu den geschriebenen Dateien. Er gilt für beide [[Glossar - Ubiquitous Language#Generierungsmodus|Generierungsmodus]]; der Unterschied liegt nur im letzten Schritt.

## 3. Ablauf

```mermaid
flowchart TD
    A[Generator erstellen] --> B[Modus wählen]
    B --> C[Command-Interface, Filter und Rückgabetyp setzen]
    C --> D[Command-Typen und weitere Typen übergeben]
    D --> E[Abhängigkeiten rekursiv auflösen]
    E --> F[Typ-Metadaten erzeugen und deduplizieren]
    F --> G{Modus}
    G -->|OneFile| H[Alle Typen in eine Datei rendern]
    G -->|SeparatedFiles| I[Je Typ eine Datei rendern]
    I --> J[Namenskollisionen mit Suffix auflösen]
    J --> K[api.ts je Ordner und index.ts erzeugen]
    H --> L[Dateien in den Zielordner schreiben]
    K --> L
```

## 4. Typauflösung

```mermaid
flowchart TD
    A[Typ] --> B{Nullable?}
    B -->|ja| C[Basistyp verwenden]
    B -->|nein| D{Einfacher Werttyp?}
    C --> D
    D -->|ja| E[Keine Abhängigkeit]
    D -->|nein| F{Sammlung?}
    F -->|ja| G[Elementtyp auflösen]
    F -->|nein| H{Generisch?}
    H -->|ja| I[Typargumente und Definition ergänzen]
    H -->|nein| J[Typ ergänzen]
    G --> K[Eigenschaften, Basisklasse und Interfaces auflösen]
    I --> K
    J --> K
    K --> L[Dubletten und ignorierte Typen entfernen]
```
