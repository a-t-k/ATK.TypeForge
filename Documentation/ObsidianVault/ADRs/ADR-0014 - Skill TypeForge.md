---
tags:
  - adr
  - adr/0014
  - stand/2026-12-18
stand: 2026-12-18
status: akzeptiert
---

> 📖 **Begriffe:** Alle Fachbegriffe sind im
> [[Glossar - Ubiquitous Language|Glossar – Ubiquitous Language]] erklärt.

## 1. Kontext

Die vorhandenen Skills unter `.github/skills/` beschreiben allgemeine Regeln für Git, .NET, TypeScript, PHP, Python, Rust, Angular und die Vaults. Was das Projekt selbst ausmacht — Pipeline, Renderer-Vertrag, T4-Vorverarbeitung, Erweiterung um eine Zielsprache oder ein Command-Processor-Framework, Stolpersteine wie `BuildFiLeType` — stand bisher nur verstreut in Code, README und Vault. Eine KI, die im Repository arbeitet, musste sich das jedes Mal neu erschließen.

## 2. Entscheidung

Das Projektwissen liegt als Agent Skill unter `.github/skills/typeforge/SKILL.md`. Sie beschreibt:

- Was das Projekt ist und wie die drei Projekte zusammenspielen.
- Den Aufbau der Bibliothek und die Pipeline von `Generator` bis `BuildedSeparatedFiles`.
- Den Renderer-Vertrag `ILanguageRenderer`.
- Die Schritte zum Ergänzen einer Zielsprache und eines Command-Processor-Frameworks.
- Die T4-Vorverarbeitung mit `t4` und die Einträge in `ATK.TypeForge.csproj`.
- Stolpersteine: `BuildFiLeType`, Namenskollisionen, `RenderIndex` gegen `RenderFolderExport`, Rust- und Python-Besonderheiten, Zeilenenden, Commit-Regeln.
- Tests und Prüfung je Zielsprache sowie eine Prüfliste.

## 3. Begründung

- Die KI lädt die Skill bei Arbeiten am Generator und kennt Aufbau und Erweiterungspunkte ohne erneutes Lesen des Codes.
- Die Regeln liegen bei der Version und gelten für alle, die am Repository arbeiten.
- Die Skill verweist auf die vorhandenen Skills `git`, `dotnet`, `dokumentation-vault` und die Sprach-Skills, statt sie zu wiederholen.
- Die Prüfliste macht die Einhaltung nachvollziehbar.

## 4. Konsequenzen

- Die Skill wird bei Änderungen an Pipeline, Renderer-Vertrag oder Erweiterungspunkten mitgepflegt.
- Die Liste der Skills in [[ADR-0004 - Agent Skills im Repository]] wird nicht nachträglich geändert; die neue Skill steht hier.
- Die Skill ist für Menschen und KI lesbar; sie ersetzt keine User Story.

## 5. Alternativen

| Alternative | Warum nicht |
|---|---|
| Keine Projekt-Skill | Aufbau und Stolpersteine müssten jedes Mal neu aus dem Code gelesen werden |
| Projektwissen in der README | Zu lang, wird nicht automatisch geladen |
| Projektwissen im Copilot-Vault | Nur für die KI, nicht versioniert mit den Regeln am Code |

## 6. Verweise

- [[ADR-0004 - Agent Skills im Repository]]
- [[ADR-0008 - Skill Angular]]
- [[TypeScript-Generierung - User Story]]
- [[Command-Processor - User Story]]
