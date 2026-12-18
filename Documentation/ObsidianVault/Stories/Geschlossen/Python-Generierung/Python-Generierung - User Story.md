---
tags:
  - convert/to/Python
  - user-story
  - status/geschlossen
  - stand/2026-12-18
stand: 2026-12-18
gehoert-zu: "[[User Stories]]"
workflow: "[[Workflow Python-Generierung]]"
---

> 📖 **Begriffe:** Alle Fachbegriffe sind im
> [[Glossar - Ubiquitous Language|Glossar – Ubiquitous Language]] erklärt.

## 1. Die User Story

Als Entwicklerin eines Backends möchte ich Python-Typen aus meinen C#-Typen erzeugen lassen, damit ein Python-Dienst oder ein Python-Skript dieselbe Typstruktur wie das Backend verwendet und keine Typen von Hand gepflegt werden müssen.

## 2. Worum geht es?

Die Bibliothek `ATK.TypeForge` liest C#-Typen über [[Glossar - Ubiquitous Language#Reflection|Reflection]] aus und erzeugt daraus Python-Code. Python ist die dritte Zielsprache neben TypeScript und PHP. Die Pipeline aus Typauswahl, [[Glossar - Ubiquitous Language#Typ-Abhängigkeit|Typ-Abhängigkeit]], [[Glossar - Ubiquitous Language#Typ-Metadaten|Typ-Metadaten]] und Dateierzeugung bleibt unverändert; sprachspezifisch sind nur der Renderer und das Typ-Mapping.

Voraussetzung ist Python 3.10 oder neuer, weil die Typen als `dataclass` mit `slots=True` und `kw_only=True` sowie Union-Typen in der Schreibweise `T | None` erzeugt werden. `kw_only=True` vermeidet Konflikte, wenn eine nullable Eigenschaft mit `= None` vor einer Pflichteigenschaft steht.

Der Aufrufer wählt einen [[Glossar - Ubiquitous Language#Generierungsmodus|Generierungsmodus]], übergibt die [[Glossar - Ubiquitous Language#Request Command|Request Command]] und optional weitere Typen wie [[Glossar - Ubiquitous Language#DTO|DTO]], und erhält fertige Python-Dateien für den [[Glossar - Ubiquitous Language#Zielordner|Zielordner]].

In Python übernimmt der [[Glossar - Ubiquitous Language#Folder-Export|Folder-Export]] das Nachladen der Typen: `__init__.py` je Ordner mit Re-Exports, im Zielordner `__init__.py` als Index. Bei einer Installation als Paket sind diese Dateien nicht nötig, aber unschädlich.

Der C#-Namensraum wird in Kleinschreibung als Paketpfad abgebildet: `ATK.TypeForge.Sample.Contracts` wird zum Paket `atk/typeforge/sample/contracts`. Die Ordnerstruktur entspricht der Schreibweise des Namensraums in Kleinschreibung.

Jeder Command enthält das Feld `type` mit dem Typnamen für die JSON-Deserialisierung in C#, zum Beispiel `ATK.TypeForge.Sample.Contracts.ChangeUserRoleRequestCommand, ATK.TypeForge.Sample`. Der Command implementiert `to_dict()`, das `$type` als erstes Feld zurückgibt, gefolgt von den übrigen Eigenschaften. So kann der C#-ModelBinder das Command bei der Kommunikation wieder deserialisieren, auch wenn das JSON von Python kommt.

## 3. Ablauf

1. Der Aufrufer erstellt den Generator und wählt die Zielsprache: `new Generator().Python`.
2. Der Aufrufer wählt den Modus: [[Glossar - Ubiquitous Language#SeparatedFiles|SeparatedFiles]] oder [[Glossar - Ubiquitous Language#OneFile|OneFile]].
3. Der Aufrufer setzt den Namen des [[Glossar - Ubiquitous Language#Command-Interface|Command-Interface]], das Filter-Interface für Request Commands und den Rückgabetyp der Commands.
4. Der Aufrufer übergibt die Command-Typen und optional weitere Typen.
5. Der Generator löst alle Abhängigkeiten rekursiv auf und ergänzt sie.
6. Der Generator erzeugt die Typ-Metadaten und entfernt Dubletten.
7. Der Generator rendert den Python-Code über den Python-Renderer.
8. Der Aufrufer schreibt die Dateien in den Zielordner.

## 4. Akzeptanzkriterien

| Nr. | Kriterium |
|---|---|
| AK-1 | Der Einstieg erfolgt über `new Generator().Python`. |
| AK-2 | Der Aufrufer wählt den Modus über `OneFile()` oder `SeparatedFiles()`. |
| AK-3 | Nur nicht abstrakte Klassen, die das Filter-Interface implementieren, werden als [[Glossar - Ubiquitous Language#Command|Command]] erkannt. |
| AK-4 | Der Name des Command-Interface ist über `SetRequestCommandInterfaceNameForGeneratedCommands` setzbar; ohne Angabe lautet er `ICommand`. |
| AK-5 | Das Command-Interface wird als `class ICommand(Protocol[T])` mit dem Typparameter `T` erzeugt. |
| AK-6 | Jeder Command wird als `@dataclass(slots=True, kw_only=True)` mit `class X(ICommand)` erzeugt; der Rückgabetyp steht im Kommentar `# implements ICommand<bool>`. |
| AK-7 | Command-Eigenschaften sind nullable mit `= None`, zum Beispiel `user_id: str | None = None`. |
| AK-8 | Jede Datei beginnt mit dem Warnhinweis und `from __future__ import annotations`. |
| AK-9 | Alle von Commands und weiteren Typen erreichbaren Abhängigkeiten werden automatisch ergänzt. |
| AK-10 | Einfache Werttypen, `Guid`, `DateTime`, `Nullable` und Sammlungen gelten nicht als Abhängigkeit. |
| AK-11 | [[Glossar - Ubiquitous Language#Nullable|Nullable]] Typen werden als `T | None` erzeugt, zum Beispiel wird `int?` zu `int | None`. |
| AK-12 | Zahlen werden zu `int` oder `float`, Zeichenketten, `char`, `Guid` und `DateTime` zu `str`, `bool` zu `bool`, `object` zu `Any`. |
| AK-13 | `IEnumerable<T>` und `List<T>` werden zu `list[T]`. |
| AK-14 | `Dictionary<K,V>` wird zu `dict[K, V]`. |
| AK-15 | [[Glossar - Ubiquitous Language#Generischer Typ|Generischer Typ]] behalten ihre Typparameter, zum Beispiel `PaginationResponse[T]` und `list[T]`. |
| AK-16 | [[Glossar - Ubiquitous Language#Enum|Enum]] werden als `class X(IntEnum)` mit Einträgen in der Form `Name = Wert` erzeugt, zum Beispiel `class UserRole(IntEnum)`. |
| AK-17 | Klassen und [[Glossar - Ubiquitous Language#Interface|Interface]] werden als `@dataclass(slots=True, kw_only=True)` oder `class X(Protocol)` mit typisierten Eigenschaften erzeugt. |
| AK-18 | Vererbung wird als Basisklasse abgebildet, Interfaces werden als Basisklassen angehängt. |
| AK-19 | XML-Dokumentation der C#-Typen wird als Docstring über den Typ übernommen. |
| AK-20 | Im Modus OneFile enthält eine Datei Warnhinweis, Command-Interface, Enums, Commands und übrige Typen in dieser Reihenfolge; alle Typen nutzen den globalen Namensraum. |
| AK-21 | Im Modus SeparatedFiles erhält jeder Typ eine eigene Datei mit der Endung `.py` im Ordner seines Namensraums; der C#-Namensraum wird in Kleinschreibung als Paketpfad übernommen, zum Beispiel `atk/typeforge/sample/contracts`. |
| AK-22 | Im Modus SeparatedFiles erhält jeder Ordner eine `__init__.py` mit Re-Exports und der Zielordner eine `__init__.py` als [[Glossar - Ubiquitous Language#Folder-Export|Folder-Export]]. |
| AK-23 | Im Modus SeparatedFiles enthält jede Datei die nötigen Importe für alle referenzierten Typen (auch aus demselben Namensraum, weil jede Datei ein eigenes Modul ist) und den Warnhinweis. |
| AK-24 | Bei [[Glossar - Ubiquitous Language#Namenskollision|Namenskollision]] erhält der zweite Typ einen Zähler als Suffix, zum Beispiel `UserRoles_1`, und die `__init__.py` exportiert ihn unter dem ursprünglichen Namen. |
| AK-25 | Im Modus SeparatedFiles kann der Zielordner vor dem Schreiben geleert werden. |
| AK-26 | Jede generierte Datei enthält den Hinweis `Auto-generated from C# code`. |
| AK-27 | Jeder Command enthält die Eigenschaft `type: str = "<Namensraum>.<Typ>, <Assembly>"`, damit das Command bei der Kommunikation wieder in C# deserialisiert werden kann. |
| AK-28 | Jeder Command enthält `to_dict()`, das `$type` als erstes Feld zurückgibt, gefolgt von den übrigen Eigenschaften. |
| AK-29 | `$type` ist das erste Feld im JSON, weil der ModelBinder den Typnamen zuerst liest. |

## 5. Nicht-Ziele

- Keine Laufzeit-Konvertierung von Daten zwischen C# und Python.
- Keine Analyse von C#-Quelltext; die Typen müssen geladen sein.
- Keine Auflösung von Methoden als Abhängigkeit; Methoden sind standardmäßig aus.
- Keine Erzeugung von Konstruktoren mit Promotion; Eigenschaften werden direkt deklariert.
- Keine Umbenennung der C#-Typen.
- Keine Formatierung oder Prüfung des erzeugten Python-Codes mit Ruff, Black oder mypy.
- Keine Erzeugung von `pyproject.toml` für den Konsumenten.

## 6. Offene Punkte

- Im Modus OneFile können Typen aus verschiedenen Namensräumen denselben Namen haben; Python kennt nur ein Modul je Datei. Eine Lösung (Suffix oder Import-Alias) steht aus.
- Bei [[Glossar - Ubiquitous Language#Namenskollision|Namenskollision]] wird nur die Datei umbenannt, nicht der Klassenname; Import-Aliase sind noch nicht umgesetzt.
- `slots=True` und `kw_only=True` gibt es ab Python 3.10; die Voraussetzung ist geprüft und in Abschnitt 2 dokumentiert.
