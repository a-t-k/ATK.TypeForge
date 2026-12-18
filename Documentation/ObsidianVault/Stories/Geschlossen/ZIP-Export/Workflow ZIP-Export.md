---
tags:
  - convert/to/ZIP
  - workflow
  - status/geschlossen
  - stand/2026-12-18
stand: 2026-12-18
gehoert-zu: "[[ZIP-Export - User Story]]"
---

> 📖 **Begriffe:** Alle Fachbegriffe sind im
> [[Glossar - Ubiquitous Language|Glossar – Ubiquitous Language]] erklärt.

## 1. Die User Story

Als Entwicklerin eines Backends möchte ich die generierten Typdateien als ZIP-Datei erhalten, damit ich sie ohne Zwischenschritt über das Dateisystem weitergeben kann.

## 2. Worum geht es?

Der Workflow zeigt den Weg von der Typauswahl bis zur ZIP-Datei. Die Schritte bis zum Rendern sind dieselben wie bei der normalen Generierung; der ZIP-Export ist ein zusätzlicher Ausgabeweg.

## 3. Ablauf

```mermaid
flowchart TD
    A[Generator erstellen] --> B[Zielsprache und Modus wählen]
    B --> C[Command-Interface, Filter und Rückgabetyp setzen]
    C --> D[Command-Typen und weitere Typen übergeben]
    D --> E[Abhängigkeiten rekursiv auflösen]
    E --> F[Typ-Metadaten erzeugen und deduplizieren]
    F --> G{Modus}
    G -->|OneFile| H[GenerateString]
    G -->|SeparatedFiles| I[Generate und Build]
    H --> J[ToZip mit Dateiname]
    I --> K[ToZip]
    J --> L[BuildedZipFile]
    K --> L
    L --> M{Verwendung}
    M -->|ToArray| N[Byte-Array]
    M -->|Save Stream| O[Stream]
    M -->|Save Pfad| P[ZIP-Datei]
```

## 4. Einträge im ZIP

```mermaid
flowchart TD
    A[BuildFile] --> B[Pfad relativ zum Zielordner]
    B --> C[Trennzeichen / statt Backslash]
    C --> D[Eintrag im ZIP]
    D --> E[Inhalt mit Kodierung des Renderers]
```
