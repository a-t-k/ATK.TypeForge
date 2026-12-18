---
tags:
  - copilot
  - aktueller-stand
  - python
stand: 2026-12-18
---

## Ziel

Dritte Zielsprache Python umsetzen (User Story `Python-Generierung`). Fortschritt hier festhalten, damit die Arbeit nach einem Neustart an der richtigen Stelle weitergeht.

## Stand

- [x] User Story `Python-Generierung` angelegt (Story, Workflow, Testfälle) und in `Stories/User Stories.md` eingetragen
- [x] Glossar um Python-Bezüge ergänzt (`Folder-Export`, `Command`, `Command-Interface`, `DTO`, `Enum`, `Generischer Typ`, `Generator`, `Interface`, `Namenskollision`, `Nullable`, `OneFile`, `SeparatedFiles`, `T4-Template`)
- [x] `PythonTypeNameResolver` anlegen (`Rendering/PythonTypeNameResolver.cs`)
- [x] Python-T4-Templates unter `Templates/Python/SeparatedFiles/**` anlegen und mit `t4` in `.cs` umwandeln
- [x] `PythonRenderer` implementieren (`Rendering/PythonRenderer.cs`)
- [x] `PythonGenerator` implementieren (`Generators/Python/PythonGenerator.cs`) und `Generator.Python` ergänzen
- [x] `ATK.TypeForge.csproj`: Python-Templates eintragen, Titel/Beschreibung auf TypeScript, PHP und Python erweitern
- [x] Tests: `PythonTypeNameResolverTests`, `PythonGeneratorTests` — grün
- [x] Testprojekt `ATK.TypeForge.Sample`: `PythonGenerationTests` — grün
- [x] Generierte Python-Dateien mit `python -m py_compile` prüfen
- [x] Smoke-Test: `import atk.typeforge.sample.contracts` und `json.dumps(command.to_dict())`
- [x] Doku: README.md und README.de.md um Python-Abschnitt, Komponenten, Voraussetzungen und Projektstruktur ergänzen
- [x] Copilot-Vault: Architektur, Mehrsprachigkeit, Arbeitsprotokoll, Offene Punkte aktualisieren

## Offene Punkte

- Im Modus OneFile können Typen aus verschiedenen Namensräumen denselben Namen haben; Python kennt nur ein Modul je Datei. Eine Lösung (Suffix oder Import-Alias) steht aus.
- Bei Namenskollision wird nur die Datei umbenannt, nicht der Klassenname; Import-Aliase sind noch nicht umgesetzt.
- `slots=True` gibt es ab Python 3.10; die Voraussetzung ist in der User Story dokumentiert.

## Werkzeuge

- Python 3.10 oder neuer für `python -m py_compile` und die Smoke-Tests
- T4-Vorverarbeitung: `t4 <datei.tt> -c <Namespace.Klasse> -o <datei.cs>`

## Entscheidungen

- Python-Zielversion: Python 3.10 oder neuer (`dataclass(slots=True, kw_only=True)`, `T | None`).
- Klassen und DTOs als `@dataclass(slots=True, kw_only=True)`, Interfaces als `class X(Protocol)`.
- `kw_only=True` vermeidet den Fehler „non-default argument follows default argument", wenn eine nullable Eigenschaft mit `= None` vor einer Pflichteigenschaft steht.
- Command-Interface als `class ICommand(Protocol[T])` mit Typparameter `T`; der Rückgabetyp steht im Kommentar `# implements ICommand[bool]`.
- Command-Eigenschaften nullable mit `= None`; Sammlungen `list[T]` und `dict[K, V]`.
- Enums als `class X(IntEnum)` mit Einträgen `Name = Wert`.
- Jede Datei beginnt mit dem Warnhinweis und `from __future__ import annotations`.
- C#-Namensraum wird in Kleinschreibung als Paketpfad abgebildet, zum Beispiel `atk/typeforge/sample/contracts`.
- Jeder Ordner erhält eine `__init__.py` mit Re-Exports, der Zielordner eine `__init__.py` als Index.
- Jeder Command enthält `type: str = "<Namensraum>.<Typ>, <Assembly>"` und `to_dict()` mit `$type` als erstem Feld.
- Importe sind relative Importe; die Punktanzahl ergibt sich aus der Zahl der gemeinsamen Namensraumsegmente. Für Typen im selben Namensraum entsteht `from .X import X`, für Typen im Wurzelordner `from .....ICommand import ICommand`.
- `ImportDependency` enthält `CurrentNamespace` und `ModuleName`, damit der Renderer den relativen Importpfad bilden kann.
- `ILanguageRenderer.RenderNamespacePath` bildet den Namensraum auf den Ordnerpfad ab; Python nutzt Kleinschreibung.
- `ILanguageRenderer.RenderIndex` erhält zusätzlich die Dateien im Wurzelordner, damit die Wurzel-`__init__.py` auch `ICommand` exportiert.
- Bei gleichem Namen für Folder-Export und Index (`__init__`) wird im Wurzelordner nur der Index geschrieben.
