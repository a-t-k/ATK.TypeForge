---
tags:
  - adr
  - adr/0003
  - stand/2026-12-17
stand: 2026-12-17
status: akzeptiert
---

> 📖 **Begriffe:** Alle Fachbegriffe sind im
> [[Glossar - Ubiquitous Language|Glossar – Ubiquitous Language]] erklärt.

## 1. Kontext

Das Projekt braucht Dokumentation, die für Menschen lesbar ist und für die KI als Arbeitsgedächtnis dient. Die Dokumentation soll versioniert im Repository liegen, in Obsidian lesbar sein und Regeln für Begriffe, User Stories und Akzeptanzkriterien einhalten.

## 2. Entscheidung

Die Dokumentation liegt in zwei Obsidian-Vaults im Repository:

- **Haupt-Vault** `Documentation/ObsidianVault/` ist die einzige Wahrheit für Menschen: Glossar, User Stories, Workflows, Testfälle, Bugs und [[Glossar - Ubiquitous Language#ADR|ADR]].
- **Copilot-Vault** `Documentation/ObsidianVault-Copilot/` ist das Arbeitsgedächtnis der KI: Projekt-Wissen, Arbeitsprotokoll, aktueller Stand, Arbeitsplan.

Das Glossar `Glossar - Ubiquitous Language.md` ist die einzige Definitionsstelle. Begriffe werden beim ersten Auftritt verlinkt. Jede User Story hat einen Ordner mit Story, Workflow und Testfällen. Entscheidungen werden als ADR im Ordner `ADRs/` festgehalten.

## 3. Begründung

- Die Dokumentation liegt bei der Version und wird mit dem Code geprüft und versioniert.
- Obsidian liefert Wikilinks, Backlinks und Graph-Ansicht ohne zusätzliche Werkzeuge.
- Die Trennung in Haupt-Vault und Copilot-Vault hält die menschenlesbare Doku frei von Arbeitsnotizen.
- Ein Glossar als einzige Definitionsstelle verhindert widersprüchliche Erklärungen.
- ADRs halten fest, warum etwas so ist, und verhindern, dass Entscheidungen später neu diskutiert werden.

## 4. Konsequenzen

- Neue Begriffe werden zuerst im Glossar angelegt und dann verlinkt.
- Neue User Stories folgen der festen Reihenfolge: Story, Workflow, Testfälle, Eintrag in `Stories/User Stories.md`.
- ADRs sind fortlaufend nummeriert (`ADR-0001`, `ADR-0002`, …) und werden nicht geändert, sondern durch ein neues ADR abgelöst.
- Der Editor-Zustand `.obsidian/` wird nicht versioniert.
- Die Regeln stehen als Agent Skill im Repository (siehe [[ADR-0004 - Agent Skills im Repository]]).

## 5. Alternativen

| Alternative | Warum nicht |
|---|---|
| Dokumentation in einem Wiki außerhalb des Repositories | Getrennt vom Code, veraltet schneller, kein Review |
| Dokumentation nur in XML-Kommentaren | Keine User Stories, keine Entscheidungen, keine Begriffe |
| Ein einziger Vault für Mensch und KI | Arbeitsnotizen mischen sich mit der verbindlichen Doku |

## 6. Verweise

- [[ADR-0002 - Mehrsprachigkeit durch Renderer]]
- [[ADR-0004 - Agent Skills im Repository]]
