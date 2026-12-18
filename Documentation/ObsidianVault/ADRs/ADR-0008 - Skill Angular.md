---
tags:
  - adr
  - adr/0008
  - stand/2026-12-18
stand: 2026-12-18
status: akzeptiert
---

> 📖 **Begriffe:** Alle Fachbegriffe sind im
> [[Glossar - Ubiquitous Language|Glossar – Ubiquitous Language]] erklärt.

## 1. Kontext

Der [[Glossar - Ubiquitous Language#Command Processor|Command Processor]] wird für Angular ausgeliefert. Die Arbeit an Angular-Code braucht eigene Regeln: Standalone-Komponenten, Signals, `inject()`, `provideAppInitializer`, `HttpClient` und Interceptors, RxJS mit `takeUntilDestroyed`, Lazy Routes, Change Detection, Formulare und Tests. Im Repository gab es dafür keine Skill.

## 2. Entscheidung

Die Angular-Regeln liegen als Agent Skill unter `.github/skills/angular/SKILL.md`. Sie orientiert sich an den Angular-Skills von `jhannka/angular-skills` (`angular-best-practices`, `angular-component-structure`) und an den Angular-Regeln ab Version 20.

Die Skill enthält Grundregeln, Regeln zu Komponenten, Dependency Injection und Konfiguration, HTTP und Fehler, Formulare, Testen, Qualitätssicherung, Pitfalls und eine Prüfliste.

## 3. Begründung

- Die Regeln gelten für alle, die am Repository Angular-Code schreiben, und liegen bei der Version.
- Die KI lädt die Skill bei Angular-Arbeit und bekommt die Regeln ohne Wiederholung im Chat.
- Die Skill ist kurz und prüfbar; die Prüfliste macht die Einhaltung nachvollziehbar.
- Die Regeln decken die Punkte ab, die der Command Processor berührt: Laufzeit-Konfiguration über `provideAppInitializer`, HTTP über einen Dienst, Fehler mit `catchError`.

## 4. Konsequenzen

- Die Skill wird bei Regeländerungen zusammen mit dem Code gepflegt.
- Die Skill ist für Menschen und KI lesbar; sie ersetzt keine User Story.
- Die Liste der Skills in [[ADR-0004 - Agent Skills im Repository]] wird nicht nachträglich geändert; die neue Skill steht hier.

## 5. Alternativen

| Alternative | Warum nicht |
|---|---|
| Keine Angular-Skill | Die Regeln stünden verstreut im Chat und in der Story |
| Regeln in der User Story `Command-Processor` | Vermischt Verhalten mit Arbeitsregeln |
| Skill unverändert aus `jhannka/angular-skills` übernehmen | Die Vorlage ist auf Angular 13 und ein bestimmtes Projekt zugeschnitten |

## 6. Verweise

- [[ADR-0004 - Agent Skills im Repository]]
- [[Command-Processor - User Story]]
- [[Command-Konfiguration - User Story]]
