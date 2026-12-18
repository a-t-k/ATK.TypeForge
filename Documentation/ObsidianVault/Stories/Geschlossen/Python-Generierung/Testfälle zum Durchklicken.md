---
tags:
  - convert/to/Python
  - testfall
  - status/geschlossen
  - stand/2026-12-18
stand: 2026-12-18
gehoert-zu: "[[Python-Generierung - User Story]]"
---

> 📖 **Begriffe:** Alle Fachbegriffe sind im
> [[Glossar - Ubiquitous Language|Glossar – Ubiquitous Language]] erklärt.

## 1. Die User Story

Als Entwicklerin eines Backends möchte ich Python-Typen aus meinen C#-Typen erzeugen lassen, damit ein Python-Dienst dieselbe Typstruktur wie das Backend verwendet.

## 2. Worum geht es?

Die Testfälle prüfen die Akzeptanzkriterien der [[Python-Generierung - User Story]] durch Ausführen der Tests und Sichtprüfung der erzeugten Dateien.

## 3. Testfälle

| Nr. | Schritt | Erwartung | Kriterium |
|---|---|---|---|
| TF-1 | `dotnet test` ausführen | Alle Tests sind grün. | AK-1 bis AK-29 |
| TF-2 | `PythonGeneratorTests.GenerateWithOneFileGeneratorWorks` ausführen | Der erzeugte Text enthält den Warnhinweis, `from __future__ import annotations`, `class ICommand(Protocol[T])`, `class UserRoles(IntEnum)`, `@dataclass(slots=True, kw_only=True)`, `class ChangeUserRoleRequestCommand(ICommand)`, `# implements ICommand[bool]`, `type: str = "..."`, `to_dict()` und den Docstring des Commands. | AK-5, AK-6, AK-8, AK-16, AK-19, AK-20, AK-27, AK-28 |
| TF-3 | `PythonGeneratorTests.GenerateWithSeparatedFilesGeneratorWorks` ausführen | Es entstehen Dateien mit der Endung `.py`, je Ordner eine `__init__.py` und im Zielordner eine `__init__.py`. | AK-21, AK-22 |
| TF-4 | `PythonGeneratorTests.GenerateWithSeparatedFilesGeneratorWorksAndGenerateCollisionFreeNames` ausführen | Bei Namenskollision entsteht `UserRoles_1.py`, und die `__init__.py` exportiert den Typ unter dem ursprünglichen Namen. | AK-24 |
| TF-5 | `PythonTypeNameResolverTests` ausführen | Zahlen werden zu `int` oder `float`, `bool` zu `bool`, `object` zu `Any`, `List<T>` zu `list[T]`, `Dictionary<K,V>` zu `dict[K, V]`. | AK-12, AK-13, AK-14 |
| TF-6 | `TypeDependencyResolverTests` ausführen | Abhängigkeiten werden rekursiv gefunden, Nullable und einfache Typen nicht. | AK-9, AK-10, AK-11 |
| TF-7 | Generierte Datei öffnen | Die Datei beginnt mit dem Warnhinweis und `from __future__ import annotations`. | AK-8, AK-26 |
| TF-8 | Generierte Datei mit `python -m py_compile` prüfen | Keine Syntaxfehler. | AK-8, AK-17 |
| TF-9 | `BuildedSeparatedFiles.Save(clearDestinationFolder: true)` aufrufen | Der Zielordner ist vor dem Schreiben leer. | AK-25 |
| TF-10 | `python -c "import atk.typeforge.sample.contracts"` ausführen | Alle Typen werden geladen, ohne dass Python einen unbekannten Typ meldet. | AK-22 |
| TF-11 | `json.dumps(command.to_dict())` in Python ausführen | Das JSON enthält `$type` als erstes Feld mit dem Typnamen für die C#-Deserialisierung, danach die übrigen Eigenschaften. | AK-27, AK-28, AK-29 |
