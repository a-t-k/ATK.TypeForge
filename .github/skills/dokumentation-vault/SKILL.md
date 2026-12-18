---
name: dokumentation-vault
description: >-
  Regeln für die Dokumentation in den Obsidian-Vaults des Repositories: Haupt-Vault
  (Documentation/ObsidianVault) als einzige Wahrheit, Copilot-Arbeitsvault
  (Documentation/ObsidianVault-Copilot), Glossar-Regeln, User Stories, Akzeptanzkriterien,
  Workflows, Testfälle, Bugs, ADRs, Frontmatter, Wikilinks, Sprachregel
  und Zeilenumbrüche. Anwenden bei Doku, Dokumentation,
  Vault, Obsidian, User Story, Akzeptanzkriterium, Glossar, Workflow, Testfall, Bug-Datei,
  ADR, Architekturentscheidung, Wikilink, Frontmatter, Notiz und beim Schreiben oder Ändern von Markdown im Vault.
---

# Dokumentation in den Vaults

Diese Skill fasst die Regeln für die tägliche Arbeit zusammen.

## Wann aktivieren

- Der Nutzer sagt „Doku", „Dokumentation", „Vault", „Obsidian", „User Story", „Akzeptanzkriterium", „Glossar", „Workflow", „Testfall", „Bug-Datei", „ADR", „Architekturentscheidung".
- Eine Markdown-Datei unter `Documentation/` wird angelegt oder geändert.

## Die zwei Vaults

| Vault | Pfad | Rolle |
|---|---|---|
| **Haupt-Vault** | `Documentation/ObsidianVault/` | Arbeitsort und **einzige Wahrheit** — User Stories, Workflows, Testfälle, Glossar, Bugs, ADRs |
| **Copilot-Vault** | `Documentation/ObsidianVault-Copilot/` | Arbeitsgedächtnis der KI, chronologisch nach `<JJJJ>/<MM - Monat>/` |

- **Bei Widerspruch gilt der Haupt-Vault.** Der Copilot-Vault ist nur eine Kopie.
- **Jira ist die Kopie für die Abwicklung**, nicht die Quelle. Änderungen entstehen immer im Vault.
- **Copilot-Vault:** `00 Startpunkt für Copilot.md`, `01 Projekt-Wissen/` (zeitlos), `02 Arbeitsprotokoll/` (Entscheidungen, erledigt), `03 Aktueller Stand/` (zuerst lesen), `04 Arbeitsplan/` (geplant, noch nicht umgesetzt). Nach der Umsetzung vom Arbeitsplan ins Arbeitsprotokoll verschieben.

## Zeilenumbrüche und Sprache

- **Ein Absatz = eine Zeile.** Keine künstlichen Umbrüche nach 80/100 Zeichen, nicht mitten im Satz.
- Strukturelemente bleiben eigene Zeilen: Überschriften, Tabellen, Code-Fences, Trennlinien, Listenpunkte, Blockquotes.
- **Callout-Kopfzeilen** (`> [!important] Titel`) stehen allein auf ihrer Zeile.
- **Sprache:** Deutsch, kurze Sätze, neutral (kein „man", kein „ich" außer bei persönlichen Berichten).
- **Fachbegriffe:** Betrieb (nicht „Mandant"), Verbund (nicht „Holding"), Benutzerkonto (nicht „User").
- **Keine Entwicklernamen** in Dokumenten. **Keine Zeiterfassung** im Dokument — nur auf ausdrückliche Anforderung.
- **Keine H1-Überschrift** — der Dateiname ist in Obsidian der Titel. Das Dokument beginnt mit `## 1. …` oder direktem Text.

## Frontmatter

```yaml
---
tags:
  - gbo/registrierung
  - user-story
  - stand/2026-10-26
stand: 2026-10-26
gehoert-zu: "[[Converter - User Story]]"
workflow: "[[Workflow Convert to TypeScript]]"
---
```

- Metadaten stehen im YAML-Frontmatter, nicht als Textzeilen im Dokument.
- Tags hierarchisch (`convert/to/TypeScript`, `stand/2026-10-22`).
- **Genau ein** ein Dokument = ein Ticket.
- `stand` nur ändern, wenn sich der Inhalt ändert.

## Glossar

- Das Glossar (`Glossar - Ubiquitous Language.md`) ist die **einzige Definitionsstelle**.
- **Erster Auftritt** eines Begriffs wird verlinkt: `[[Glossar - Ubiquitous Language#Class|Class]]`. Weitere Auftritte im selben Dokument nicht erneut verlinken.
- Linktext = **genau die Überschrift** des Eintrags. Keine Klammern in Glossar-Überschriften.
- Kein Link auf Begriffe, die nicht im Glossar stehen.
- Neuer Begriff: prüfen, ob nur eine Schreibweise (→ unter „Aliase" ergänzen), sonst Eintrag anlegen (Kurz, Details, Abgrenzung, Im Code), im Begriffsindex ergänzen, in der Story verlinken, `stand` aktualisieren.
- **Keine Definitionen, Begriffstabellen oder Erklärblöcke in der Story** — nur Verhalten beschreiben und verlinken.

## User Stories

Die Stories liegen in zwei Ordnern unter `Stories/`:

| Ordner | Inhalt | Tag im Frontmatter |
|---|---|---|
| `Stories/Offen/` | geplante, noch nicht umgesetzte Stories | `status/offen` |
| `Stories/Geschlossen/` | umgesetzte Stories | `status/geschlossen` |

- Der Tag `status/offen` oder `status/geschlossen` steht in jedem Dokument des Story-Ordners (Story, Workflow, Testfälle).
- Nach der Umsetzung wird der Story-Ordner nach `Stories/Geschlossen/` verschoben und der Tag auf `status/geschlossen` umgestellt.
- `Stories/User Stories.md` führt die beiden Gruppen als Abschnitte `### Offen` und `### Geschlossen`.

Pro Thema ein Ordner mit mindestens:

| Datei | Inhalt |
|---|---|
| `<Thema> - User Story.md` | User Story, Ablauf, Akzeptanzkriterien, Nicht-Ziele, offene Punkte |
| `Workflow <Thema>.md` | Ablauf als Mermaid-Diagramm |
| `Testfälle zum Durchklicken.md` | Kriterien als Klick-Anleitung für die Abnahme |

- **Reihenfolge:** Abschnitt 1 ist `## 1. Die User Story`, Abschnitt 2 `## 2. Worum geht es?` — auch in Teildokumenten.
- **Glossar-Verweisbox** nach dem Frontmatter in jedem Dokument des Story-Ordners:
  ```
  > 📖 **Begriffe:** Alle Fachbegriffe sind im
  > [[Glossar - Ubiquitous Language|Glossar – Ubiquitous Language]] erklärt.
  ```
- **Akzeptanzkriterien:** fortlaufend `AK-1`, `AK-2`, …; Tabelle mit genau zwei Spalten `Nr.` und `Kriterium` — **keine** Spalte „Erfüllt".
- **Wörtliche Texte direkt in den AKs** (`… Text: „…"`), kein eigener Abschnitt „Die Texte im Wortlaut".
- **Keine Meta-Sätze** über die AKs („Die Texte stehen in …").
- **AK stehen nur im zuständigen Dokument.** Bei mehrteiligen Stories (z. B. Assistent mit `Schritte/`) liegen die AK ausschließlich im Teildokument; die übergeordnete Story beschreibt Ablauf und Nicht-Ziele und verlinkt die Teile.
- **Keine Querschnitts-Datei** für übergreifende AK — einem vorhandenen Teildokument zuordnen.
- **Nicht-Ziele** ausdrücklich aufführen. **Offene Punkte** am Ende sammeln.
- **Workflow** immer als eigenes Dokument mit Mermaid-Diagrammen.
- Neue Story: Begriffe sammeln → Glossar prüfen/ergänzen → Story schreiben → Workflow und Testfälle anlegen → in `Stories/User Stories.md` eintragen → Ordner unter `Stories/Offen/` ablegen.

## ADRs

- **Ablage:** `Documentation/ObsidianVault/ADRs/` — eine Datei je Entscheidung, fortlaufend nummeriert: `ADR-0001 - <Titel>.md`.
- **Übersicht:** `ADRs/ADRs.md` listet alle ADRs mit Nummer, Titel und Status.
- **Abschnitte:** Kontext, Entscheidung, Begründung, Konsequenzen, Alternativen, Verweise.
- **Status im Frontmatter:** `vorgeschlagen`, `akzeptiert`, `abgelöst` oder `verworfen`.
- **Ein ADR wird nicht geändert**, sondern durch ein neues ADR abgelöst; das alte erhält den Status `abgelöst durch [[ADR-XXXX - Titel]]`.
- **ADRs sind inkrementell:** Neue Entscheidungen kommen als neues ADR mit der nächsten Nummer dazu. Bestehende ADRs werden nicht nachträglich erweitert oder umgeschrieben, damit sichtbar bleibt, wann welche Entscheidung dazugekommen ist.
- **Glossar-Verweisbox** nach dem Frontmatter, wie in den Story-Dokumenten.
- **Keine H1-Überschrift**, Abschnitte mit `## 1. Kontext` beginnen.
- Neues ADR: Nummer fortschreiben, in `ADRs/ADRs.md` eintragen, im Glossar unter `ADR` verlinken.

## Bugs

- **Ablage:** `Management/Bugs/` — ein Unterordner je Bug, direkt unter `Management/Bugs/`.
- **Datei:** `<Kurztitel>.md`. Vorlage: `Management/Bugs/_Vorlage - Bug.md`.


### Bug-Vorlage anlegen, wenn sie fehlt

Vor dem Schreiben einer Bug-Datei prüfen, ob `Documentation/2025/GBO 2026/Management/Bugs/_Vorlage - Bug.md` existiert. **Fehlt sie, wird sie zuerst mit genau diesem Inhalt angelegt** — danach die Bug-Datei daraus ableiten.

```markdown
---
tags:
  - gbo
  - bug
  - vorlage
  - stand/2026-11-25
stand: 2026-11-25
bereich: bereich
---

> 📖 **Begriffe:** Alle Fachbegriffe sind im
> [[Glossar - Ubiquitous Language|Glossar – Ubiquitous Language]] erklärt.

## 1. Das Problem

Was sieht der Benutzer? Ein Absatz, ohne Fachwissen verständlich.

## 2. Ist-Zustand

Wie lässt sich der Fehler auslösen, an welcher Stelle, mit welchem Ergebnis?

| Route / Ort | Beobachtung |
|---|---|
| `/beispiel` | … |

## 3. Erwartetes Verhalten

Woran ist die Behebung erkennbar? Beobachtbar formulieren, nicht technisch.

---

> [!info] Ab hier nur im Vault
> Die Abschnitte 1 bis 3 gehen nach Jira. Alles ab Abschnitt 4 bleibt im Vault und wird beim
> Anlegen des Tickets abgeschnitten.

## 4. Ursache

Technische Ursache, soweit bekannt. Wenn unbekannt: „noch nicht ermittelt".

## 5. Umsetzungsvorschlag

Vorschlag zur Behebung — kein Zwang, die Umsetzung darf abweichen.

## 6. Abgrenzung

- Was **nicht** zu diesem Bug gehört.
- Was bewusst offen bleibt.

## 7. Betroffene Dateien

- `…`

## 8. Notizen

- Screenshots: in den Bugordner unter Screenshots
- Offene Fragen: …
```

- Die Vorlage ist **kein** Bug.
- Beim Anlegen der Vorlage den Ordner `Management/Bugs/` prüfen und bei Bedarf anlegen.
- Die Vorlage nur anlegen, wenn sie fehlt — eine vorhandene Vorlage nicht überschreiben.

## Prüfliste

- [ ] Ein Absatz pro Zeile, keine Umbrüche mitten im Satz
- [ ] Callout-Kopfzeilen stehen allein
- [ ] Keine H1-Überschrift
- [ ] Frontmatter gepflegt (`tags`, `stand`, `bereich`)
- [ ] Story-Ordner liegt unter `Stories/Offen/` oder `Stories/Geschlossen/` und trägt den passenden Tag `status/offen` oder `status/geschlossen`
- [ ] Glossar-Verweisbox in Story, Workflow, Testfällen und Schritt-Dokumenten
- [ ] Begriffe beim ersten Auftritt verlinkt, Linktext = Überschrift
- [ ] AK fortlaufend nummeriert, zwei Spalten, keine Spalte „Erfüllt"
- [ ] Wörtliche Texte direkt in den AKs, keine Meta-Sätze
- [ ] AK nur im zuständigen Dokument
- [ ] Abschnitt 1 = User Story, Abschnitt 2 = Worum geht es?
- [ ] Workflow-Diagramm und Testfälle vorhanden und verlinkt
- [ ] Fachbegriffe: Betrieb, Verbund, Benutzerkonto
- [ ] Keine Entwicklernamen, keine Zeiterfassung
- [ ] Jira-Ticket ohne Wiki-Links und ohne Vault-Verweis
- [ ] Bug-Vorlage `_Vorlage - Bug.md` vorhanden — fehlt sie, wurde sie zuerst angelegt
- [ ] ADR fortlaufend nummeriert, in `ADRs/ADRs.md` eingetragen, Status im Frontmatter
- [ ] Bestehende ADRs nicht geändert; neue Entscheidung als neues ADR mit nächster Nummer
