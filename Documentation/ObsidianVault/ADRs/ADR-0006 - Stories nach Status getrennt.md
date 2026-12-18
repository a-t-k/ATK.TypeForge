---
tags:
  - adr
  - adr/0006
  - stand/2026-12-18
stand: 2026-12-18
status: akzeptiert
---

> 📖 **Begriffe:** Alle Fachbegriffe sind im
> [[Glossar - Ubiquitous Language|Glossar – Ubiquitous Language]] erklärt.

## 1. Kontext

Alle User Stories lagen direkt unter `Stories/`. Mit wachsender Zahl war nicht auf einen Blick sichtbar, welche Stories umgesetzt und welche noch offen sind.

## 2. Entscheidung

`Stories/` wird in zwei Ordner geteilt:

- `Stories/Offen/` für geplante, noch nicht umgesetzte Stories.
- `Stories/Geschlossen/` für umgesetzte Stories.

Jede Story liegt mit ihrem Ordner in einem der beiden. Jedes Dokument einer Story trägt im Frontmatter den Tag `status/offen` oder `status/geschlossen`. Nach der Umsetzung wird der Ordner nach `Stories/Geschlossen/` verschoben und der Tag auf `status/geschlossen` umgestellt. `Stories/User Stories.md` führt die beiden Gruppen als Abschnitte `### Offen` und `### Geschlossen`.

## 3. Begründung

- Der Ordner zeigt den Status ohne Öffnen der Datei.
- Der Tag erlaubt Filtern und Suchen in Obsidian.
- Das Verschieben mit `git mv` erhält die Historie der Dateien.

## 4. Konsequenzen

- Die vier umgesetzten Stories `TypeScript-Generierung`, `PHP-Generierung`, `Python-Generierung` und `ZIP-Export` liegen unter `Stories/Geschlossen/` und tragen `status/geschlossen`.
- Neue Stories entstehen unter `Stories/Offen/` und tragen `status/offen`.
- Der Skill `dokumentation-vault` enthält die Ordner- und Tag-Regel.

## 5. Alternativen

| Alternative | Warum nicht |
|---|---|
| Nur Tag, kein Ordner | Der Status ist im Dateibaum nicht sichtbar |
| Status im Dateinamen | Umbenennen bei jedem Statuswechsel, unruhige Namen |
| Ein Archiv-Ordner je Jahr | Zusätzliche Gliederung, die für den Status nichts bringt |

## 6. Verweise

- [[ADR-0003 - Dokumentation im Obsidian-Vault]]
- [[User Stories]]
