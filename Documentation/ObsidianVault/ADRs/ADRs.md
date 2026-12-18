---
tags:
  - adr
  - übersicht
  - stand/2026-12-18
stand: 2026-12-18
---

## Übersicht

| Nr. | Titel | Status |
|---|---|---|
| [[ADR-0001 - C# und .NET als Plattform]] | C# und .NET als Plattform | akzeptiert |
| [[ADR-0002 - Mehrsprachigkeit durch Renderer]] | Mehrsprachigkeit durch Renderer | akzeptiert |
| [[ADR-0003 - Dokumentation im Obsidian-Vault]] | Dokumentation im Obsidian-Vault | akzeptiert |
| [[ADR-0004 - Agent Skills im Repository]] | Agent Skills im Repository | akzeptiert |
| [[ADR-0005 - Vierte Zielsprache Rust]] | Vierte Zielsprache Rust | akzeptiert |
| [[ADR-0006 - Stories nach Status getrennt]] | Stories nach Status getrennt | akzeptiert |
| [[ADR-0007 - Command Processor als Teil der Generierung]] | Command Processor als Teil der Generierung | akzeptiert |
| [[ADR-0008 - Skill Angular]] | Skill Angular | akzeptiert |
| [[ADR-0009 - WebCommandProcessor statt CommandProcessor]] | WebCommandProcessor statt CommandProcessor | akzeptiert |
| [[ADR-0010 - Command Processor für PHP]] | Command Processor für PHP | akzeptiert |
| [[ADR-0011 - Command Processor für Python]] | Command Processor für Python | akzeptiert |
| [[ADR-0012 - Command Processor für Rust]] | Command Processor für Rust | akzeptiert |
| [[ADR-0013 - Command Processor für React]] | Command Processor für React | akzeptiert |
| [[ADR-0014 - Skill TypeForge]] | Skill TypeForge | akzeptiert |

## Regeln

- ADRs sind fortlaufend nummeriert (`ADR-0001`, `ADR-0002`, …).
- Ein ADR wird nicht geändert, sondern durch ein neues ADR abgelöst; das alte erhält den Status `abgelöst durch [[ADR-XXXX - Titel]]`.
- Neue Entscheidungen kommen als neues ADR mit der nächsten Nummer dazu; bestehende ADRs werden nicht nachträglich erweitert. So bleibt sichtbar, wann welche Entscheidung dazugekommen ist.
- Jedes ADR hat die Abschnitte Kontext, Entscheidung, Begründung, Konsequenzen, Alternativen und Verweise.
- Der Status steht im Frontmatter: `vorgeschlagen`, `akzeptiert`, `abgelöst` oder `verworfen`.
