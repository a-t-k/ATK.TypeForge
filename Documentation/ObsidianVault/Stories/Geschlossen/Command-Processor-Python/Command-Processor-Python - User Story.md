---
tags:
  - convert/to/Python
  - user-story
  - status/geschlossen
  - stand/2026-12-18
stand: 2026-12-18
gehoert-zu: "[[User Stories]]"
workflow: "[[Workflow Command-Processor-Python]]"
---

> 📖 **Begriffe:** Alle Fachbegriffe sind im
> [[Glossar - Ubiquitous Language|Glossar – Ubiquitous Language]] erklärt.

## 1. Die User Story

Als Entwicklerin eines Python-Dienstes möchte ich mit den generierten [[Glossar - Ubiquitous Language#Command|Commands]] über einen fertigen [[Glossar - Ubiquitous Language#Command Processor|Command Processor]] mit dem C#-Backend kommunizieren, damit ich den HTTP-Aufruf und die JSON-Serialisierung nicht in jedem Projekt neu schreiben muss.

## 2. Worum geht es?

Die Bibliothek `ATK.TypeForge` erzeugt Python-Typen aus C#-Typen. Damit ein Python-Projekt die Commands auch ausführen kann, liefert der Generator auf Wunsch einen Command Processor im [[Glossar - Ubiquitous Language#Zielordner|Zielordner]] mit. Die Datei liegt auf der Wurzelebene neben dem [[Glossar - Ubiquitous Language#Command-Interface|Command-Interface]] und wird von der `__init__.py` mit exportiert.

Der Command Processor sendet die Commands per HTTP-POST an die Command-URL. Er nutzt die generierten Commands unverändert: `json.dumps(command.to_dict())` enthält `$type` als erstes Feld, sodass der C#-ModelBinder das Command wieder deserialisieren kann.

Als HTTP-Client dient standardmäßig `urllib.request` aus der Standardbibliothek; damit braucht der Konsument keine Abhängigkeit. Optional nimmt der Konstruktor einen synchronen Client (zum Beispiel `requests`) oder einen asynchronen Client (zum Beispiel `httpx.AsyncClient`) entgegen. Für `execute_async` ist ein asynchroner Client nötig.

Die Command-URL kommt als Konstruktor-Parameter. Wie sie zur Laufzeit aus Umgebungsvariablen oder der Konfiguration gelesen wird, entscheidet der Konsument.

## 3. Ablauf

1. Der Aufrufer erstellt den Generator und wählt `Python` und `SeparatedFiles`.
2. Der Aufrufer setzt Command-Interface, Filter-Interface und Rückgabetyp und übergibt die Command-Typen.
3. Der Aufrufer ruft `AddCommandProcessor().Python()` auf.
4. Der Generator erzeugt die Typdateien wie gewohnt und ergänzt `WebCommandProcessor.py` im Wurzelordner.
5. Die `__init__.py` im Wurzelordner exportiert `WebCommandProcessor`.
6. Der Konsument erzeugt `WebCommandProcessor(command_url)` und ruft `execute(command)` oder `await execute_async(command)` auf.

## 4. Akzeptanzkriterien

| Nr. | Kriterium |
|---|---|
| AK-1 | Der Aufruf erfolgt über `AddCommandProcessor().Python()` auf dem Generator im Modus [[Glossar - Ubiquitous Language#SeparatedFiles|SeparatedFiles]]. |
| AK-2 | `AddCommandProcessor().Python()` liefert die Datei `WebCommandProcessor.py` im [[Glossar - Ubiquitous Language#Zielordner|Zielordner]] auf der Wurzelebene. |
| AK-3 | Die Datei entsteht als `BuildFile` mit `BuildFiLeType.CommandProcessor`. |
| AK-4 | `WebCommandProcessor.py` enthält die Klasse `WebCommandProcessor` mit `execute(command)` und `execute_async(command)`. |
| AK-5 | Der Konstruktor nimmt die Command-URL als ersten Parameter und optional einen HTTP-Client. |
| AK-6 | Ohne Client nutzt `execute` `urllib.request` mit `Request`, `method="POST"` und `Content-Type: application/json`. |
| AK-7 | Mit Client nutzt `execute` `post(url, data=..., headers=...)` und wertet `text` und `status_code` aus. |
| AK-8 | `execute` und `execute_async` senden `json.dumps(command.to_dict())` mit `$type` als erstem Feld. |
| AK-9 | `execute` und `execute_async` liefern die dekodierte Antwort; bei Status außerhalb 200 bis 299 werfen sie `WebCommandException` mit Status und Antwortkörper. |
| AK-10 | `execute_async` wirft `WebCommandException`, wenn kein asynchroner Client übergeben wurde. |
| AK-11 | `WebCommandException` erbt von `Exception` und trägt `status` und `response_body`. |
| AK-12 | Der Name des Command-Interface in `WebCommandProcessor.py` folgt `SetRequestCommandInterfaceNameForGeneratedCommands`. |
| AK-13 | Die `__init__.py` im Wurzelordner exportiert `WebCommandProcessor` mit `from .WebCommandProcessor import WebCommandProcessor`. |
| AK-14 | Ohne Aufruf von `AddCommandProcessor()` entstehen keine Dateien des Command Processors. |
| AK-15 | Die Datei beginnt mit dem Hinweis `Delivered by ATK.TypeForge. Changes are overwritten when the types are regenerated.` und `from __future__ import annotations`. |
| AK-16 | Der Command Processor braucht keine Abhängigkeit; `requests` und `httpx` sind optional. |

## 5. Nicht-Ziele

- Keine Erzeugung einer Konfigurationsdatei; die Command-URL kommt als Konstruktor-Parameter.
- Keine Erzeugung von `pyproject.toml` oder Paketkonfiguration.
- Keine Bindung an `requests` oder `httpx`.
- Keine Auslieferung im Modus [[Glossar - Ubiquitous Language#OneFile|OneFile]].
- Keine Command Processor für Rust.

## 6. Offene Punkte

- Eine Prüfung mit mypy oder pyright auf höchstem Level steht aus.
- Ob `execute_async` ohne Client auf `asyncio.to_thread` ausweichen soll, steht aus.
- Weitere Frameworks (FastAPI, Django) mit eigener Konfigurationsanbindung stehen aus.
