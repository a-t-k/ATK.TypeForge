---
name: python
description: >-
  Regeln für Python-Arbeit: virtuelle Umgebung, pyproject.toml, ruff, mypy,
  pytest, dataclasses, Protocol, IntEnum, TypeVar, relative Importe und
  Paketstruktur mit __init__.py. Anwenden bei Python, pyproject.toml, ruff,
  mypy, pytest, dataclass, Protocol, IntEnum, TypeVar, __init__.py,
  relativer Import, Paket, Modul, py_compile und Python-Fehler.
---

# Python

Diese Skill fasst die Regeln für die tägliche Python-Arbeit zusammen.

## Wann aktivieren

- Der Nutzer sagt „Python", „pyproject.toml", „ruff", „mypy", „pytest", „dataclass", „Protocol", „IntEnum", „TypeVar", „__init__.py", „Paket", „Modul".
- Eine `.py`-Datei, `pyproject.toml`, `ruff.toml` oder `mypy.ini` wird angelegt oder geändert.
- Ein Build, Typecheck, Test oder Lint mit Python läuft oder schlägt fehl.

## Grundregeln

- **Python-Version zuerst prüfen:** `python --version` und die Anforderung in `pyproject.toml` (`requires-python`). Ziel ist Python 3.10 oder neuer, sofern das Projekt nichts anderes verlangt.
- **Erst Baseline, dann ändern.** Vor jeder Änderung `python -m py_compile`, `ruff check`, `mypy` und `pytest` laufen lassen und das Ergebnis festhalten.
- **Keine Abkürzungen, die Prüfungen schwächen:** kein `# type: ignore` ohne Begründung, kein `Any` als Standardtyp, kein Absenken der mypy-Strenge, kein `except Exception: pass`.
- **Laufzeitverhalten nicht ändern**, nur um Typen zu befriedigen. Echte Bugs klein und korrekt beheben, benennen und testen.
- **Ergebnisdateien und Laufzeitverhalten prüfen**, nicht nur dem Agentenbericht vertrauen.

## Projekt einrichten

- Virtuelle Umgebung anlegen: `python -m venv .venv` und aktivieren.
- `pyproject.toml` mit `requires-python`, `dependencies` und Werkzeugen anlegen.
- Paketstruktur mit `__init__.py` je Ordner; Namespace-Pakete nur, wenn bewusst gewählt.
- Abhängigkeiten mit `pip install` oder `uv add` ergänzen, nicht von Hand in `pyproject.toml` schreiben.
- `pyproject.toml` versionieren; Lockfile nur, wenn das Projekt eines nutzt.

## Typen

- **Jede Datei beginnt mit `from __future__ import annotations`**, wenn Vorwärtsreferenzen oder `T | None` genutzt werden.
- Parameter, Rückgabewerte und Attribute immer typisieren. Kein `Any`, wenn ein konkreter Typ möglich ist.
- `None` für Methoden ohne Rückgabe, `Never` für Methoden, die immer werfen oder beenden.
- Nullable Typen mit `T | None`; Union-Typen nur, wenn wirklich mehrere Typen erlaubt sind.
- Generische Typen mit `TypeVar` und `Generic[T]` oder `Protocol[T]`; Typparameter in der Schreibweise `list[T]`, `dict[K, V]`.
- `@dataclass(slots=True, kw_only=True)` für Datenklassen; `kw_only=True` vermeidet Konflikte, wenn ein Feld mit Standardwert vor einem Pflichtfeld steht.
- `Protocol` für Schnittstellen, `IntEnum` für feste Wertemengen.
- `field(default_factory=list)` für veränderliche Standardwerte; niemals `= []` oder `= {}` als Standardwert.

## Fehler durch Modellierung beheben

Bevorzugt in dieser Reihenfolge:

1. Präzise Typen: Union-Typen, `Literal`, `Enum`, `Protocol`, `TypeVar`.
2. An Grenzen eingrenzen: `isinstance`, `match`, `int(...)`, `str(...)` für Eingaben von außen.
3. Nullable mit echten Prüfungen und `is None` behandeln.
4. Generische Beziehungen über `TypeVar` erhalten, nicht zu `Any` kollabieren.
5. `assert()` nur für Invarianten, die im Testlauf geprüft werden; nicht als Ersatz für echte Prüfungen.

## Qualitätssicherung

- **ruff** für Lint und Formatierung, Konfiguration in `pyproject.toml` unter `[tool.ruff]`.
- **mypy** mit `strict = true` für neue Projekte, Konfiguration unter `[tool.mypy]`.
- **pytest** für Tests, Konfiguration unter `[tool.pytest.ini_options]`.
- Vor dem Abschluss `python -m py_compile`, `ruff check`, `mypy` und `pytest` laufen lassen.

## Relative Importe

- Innerhalb eines Pakets relative Importe nutzen: `from .User import User`.
- Die Punktanzahl ergibt sich aus der Zahl der gemeinsamen Namensraumsegmente: `from .X import X` im selben Paket, `from ..other.X import X` im Nachbarpaket, `from .....ICommand import ICommand` aus einem tiefen Paket in den Wurzelordner.
- Jede Datei ist ein eigenes Modul; auch Typen aus demselben Namensraum müssen importiert werden.

## Pitfalls

- `from __future__ import annotations` fehlt → Vorwärtsreferenzen und `T | None` schlagen fehl.
- `= []` oder `= {}` als Standardwert → alle Instanzen teilen sich dasselbe Objekt; `field(default_factory=...)` nutzen.
- Pflichtfeld nach Feld mit Standardwert → `TypeError: non-default argument follows default argument`; `kw_only=True` nutzen.
- `Protocol` ohne `Protocol` in der Basisliste eines erbenden Interfaces → MRO-Fehler oder kein Protocol.
- `Protocol[T]` ohne `Generic[T]` oder `Protocol[T]` als Basis → `TypeError` beim Subskriptieren.
- Relativer Import mit zu wenigen Punkten → `ImportError: attempted relative import beyond top-level package`.
- `__init__.py` fehlt → Ordner wird nicht als Paket erkannt.
- `Any` oder `# type: ignore` ohne Begründung → mypy kann nichts prüfen.
- `except Exception: pass` → Fehler verschwinden still.

## Prüfliste

- [ ] `python --version` und `requires-python` geprüft
- [ ] Baseline (`py_compile`, ruff, mypy, pytest) vor der Änderung festgehalten
- [ ] `from __future__ import annotations` in jeder geänderten Datei
- [ ] Alle Parameter, Rückgabewerte und Attribute typisiert
- [ ] Keine Prüfungen geschwächt (`Any`, `# type: ignore`, `except Exception: pass`)
- [ ] Laufzeitverhalten unverändert; echte Bugs benannt und getestet
- [ ] `py_compile`, ruff, mypy und pytest grün
- [ ] Ergebnisdateien und Laufzeitverhalten geprüft, nicht nur Agentenbericht
