---
tags:
  - adr
  - adr/0004
  - stand/2026-12-18
stand: 2026-12-18
status: akzeptiert
---

> 📖 **Begriffe:** Alle Fachbegriffe sind im
> [[Glossar - Ubiquitous Language|Glossar – Ubiquitous Language]] erklärt.

## 1. Kontext

Die Arbeit am Projekt wird von einer KI unterstützt. Die KI braucht Regeln für Git, .NET, TypeScript, PHP und die Dokumentation. Diese Regeln sollen versioniert, im Repository sichtbar und für die KI automatisch auffindbar sein.

## 2. Entscheidung

Die Regeln liegen als Agent Skills unter `.github/skills/<name>/SKILL.md`. Jede Skill hat ein Frontmatter mit `name` und `description` und beschreibt, wann sie aktiviert wird, welche Regeln gelten und eine Prüfliste.

Vorhandene Skills:

| Skill | Inhalt |
|---|---|
| `git` | Commit-Betreff, kein `Co-authored-by`-Trailer, Commit und Push getrennt, `git fetch` vor dem Push, Zeilenenden |
| `dotnet` | .NET/C#-Arbeit, dateibasierte Apps, P/Invoke, NuGet Trusted Publishing |
| `typescript` | TypeScript-Projekt, `strict`, Project References, Deklarationen |
| `php` | Composer, PSR-12/PSR-4, `strict_types`, PHPStan/Psalm, PHPUnit, Enums, readonly, Veröffentlichung |
| `dokumentation-vault` | Vaults, Glossar, User Stories, Akzeptanzkriterien, Workflows, Testfälle, Bugs, ADRs, Frontmatter |

## 3. Begründung

- Die Regeln liegen bei der Version und gelten für alle, die am Repository arbeiten.
- Die KI lädt die passende Skill bei Bedarf und bekommt die Regeln ohne Wiederholung im Chat.
- Die Skills sind kurz und prüfbar; die Prüfliste macht die Einhaltung nachvollziehbar.
- Neue Regeln werden als Skill ergänzt, nicht als verstreute Hinweise.

## 4. Konsequenzen

- Eine neue Skill braucht Frontmatter, Abschnitt „Wann aktivieren", Regeln und Prüfliste.
- Die Skills werden bei Regeländerungen zusammen mit dem Code gepflegt.
- Die Dokumentationsregeln stehen in der Skill `dokumentation-vault` und nicht in der User Story.
- Die Skills sind für Menschen und KI lesbar; sie ersetzen keine User Story.

## 5. Alternativen

| Alternative | Warum nicht |
|---|---|
| Regeln nur im Chat | Nicht versioniert, nicht für alle sichtbar |
| Regeln in einer README | Zu lang, wird nicht automatisch geladen |
| Regeln in der User Story | Vermischt Verhalten mit Arbeitsregeln |

## 6. Verweise

- [[ADR-0003 - Dokumentation im Obsidian-Vault]]
- [[TypeScript-Generierung - User Story]]
- [[PHP-Generierung - User Story]]
