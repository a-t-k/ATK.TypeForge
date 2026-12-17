---
name: git
description: >-
  Regeln für Git: Commit-Betreff (Doku:, Deploy:),
  kein Co-authored-by-Trailer, Commit und Push als getrennte Freigaben, git fetch vor dem
  Push, Umgang mit non-fast-forward, Zeilenenden LF, keine Secrets und kein
  Editor-Zustand im Commit. Anwenden bei commit, committen, Commit-Nachricht, push, pushen,
  Branch, Release, Tag, Merge, Rebase, git status, Git-Konflikt und bei jeder Änderung, die
  versioniert werden soll.
---

# Git im Repository

Diese Skill fasst die Regeln für die tägliche Arbeit zusammen.

## Wann aktivieren

- Der Nutzer sagt „committe", „Commit-Nachricht", „push", „Branch", „Release", „Tag", „Merge", „Rebase".
- Vor dem Abschluss einer Abarbeitung, wenn Änderungen im Working Tree liegen.
- Bei Git-Fehlern wie „non-fast-forward" oder Konflikten.

## Die harten Regeln

1. **Kein `Co-authored-by`-Trailer.** Neue Commits tragen ihn nicht — auch keinen für das Werkzeug.
2. **Commit und Push sind zwei getrennte Freigaben.** Ein „committe das" ist keine Freigabe für den Push. Am Ende steht ein Hinweis, dass der Push noch aussteht.
3. **Nicht pushen ohne ausdrückliche Aufforderung.** Ein Push auf `master` löst `continuous`, `nightly` und `beta` aus — also einen Deploy auf die Beta-Umgebung.
4. **Vor dem Push `git fetch`** und prüfen, ob `origin/master` weiter ist.
5. **Vor Änderungen `git status` prüfen**, damit keine fremden oder zurückgenommenen Änderungen überschrieben werden.
6. **Nicht committen:** `.obsidian/appearance.json`, `.obsidian/workspace.json` (Editor-Zustand), Klartext-Konfiguration mit echten Zugangsdaten, Trufflehog-Rohausgaben, persönliche Notizen.

## Commit-Betreff

| Fall | Form |
|---|---|
| Reine Dokumentation | `Doku: <Beschreibung>` |
| Pipeline, Skripte, Umgebung | `Deploy: <Beschreibung>` |
| Sonstiges | `<Bereich>: <Beschreibung>` |

- **Der Bereich** ist der fachliche Ort.
- Sprache: Deutsch. Umlaute in der Betreffzeile sind üblich, aber nicht zwingend.

## Branch-Modell (trunk-based)

- **`master`** — Entwicklung, hier landet alles. Einziger geschützter Branch.
- Kein `develop`, keine Feature- oder Hotfix-Branches.

## Bei „non-fast-forward"

```powershell
git stash push -- <fremde Datei>
git rebase origin/master
git push origin master
git stash pop
```

## Zeilenenden

- Textdateien liegen in **LF** (`.gitattributes`: `* text=auto eol=lf`). Ausnahme: `.cmd` und `.bat` — dort CRLF.
- Die Windows-Warnung „CRLF will be replaced by LF" ist bei Textdateien korrekt und kein Fehler.

## Prüfliste

- [ ] Auf dem richtigen Branch? (`master` für Entwicklung)
- [ ] Commit-Betreff folgt der Konvention (`Doku:`, `Deploy:`)
- [ ] Keine Secrets, Tokens oder Klartext-Konfiguration im Commit
- [ ] Kein Editor-Zustand (`.obsidian/`) im Commit
- [ ] Kein `Co-authored-by`-Trailer
- [ ] Vor dem Push `git fetch` gelaufen
- [ ] Push ausdrücklich freigegeben — nicht selbst ausgelöst
