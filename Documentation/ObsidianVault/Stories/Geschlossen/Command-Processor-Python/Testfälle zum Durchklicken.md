---
tags:
  - convert/to/Python
  - testfall
  - status/geschlossen
  - stand/2026-12-18
stand: 2026-12-18
gehoert-zu: "[[Command-Processor-Python - User Story]]"
---

> 📖 **Begriffe:** Alle Fachbegriffe sind im
> [[Glossar - Ubiquitous Language|Glossar – Ubiquitous Language]] erklärt.

## 1. Die User Story

Als Entwicklerin eines Python-Dienstes möchte ich mit den generierten [[Glossar - Ubiquitous Language#Command|Commands]] über einen fertigen [[Glossar - Ubiquitous Language#Command Processor|Command Processor]] mit dem C#-Backend kommunizieren.

## 2. Worum geht es?

Die Testfälle prüfen die Akzeptanzkriterien der [[Command-Processor-Python - User Story]] durch Ausführen der Tests und Sichtprüfung der erzeugten Dateien.

## 3. Testfälle

| Nr. | Schritt | Erwartung | Kriterium |
|---|---|---|---|
| TF-1 | `dotnet test` ausführen | Alle Tests sind grün. | AK-1 bis AK-16 |
| TF-2 | `CommandProcessorTests.AddCommandProcessor_Python_AddsFileToRootFolder` ausführen | Es entsteht `WebCommandProcessor.py` mit `BuildFiLeType.CommandProcessor` im Wurzelordner. | AK-1, AK-2, AK-3 |
| TF-3 | `CommandProcessorTests.AddCommandProcessor_Python_UsesConfiguredInterfaceName` ausführen | `WebCommandProcessor.py` importiert `IMyCommand` aus `.IMyCommand` und nutzt `IMyCommand[TResult]` in `execute`. | AK-4, AK-12 |
| TF-4 | `CommandProcessorTests.AddCommandProcessor_Python_UsesUrllibByDefaultAndOptionalClient` ausführen | `WebCommandProcessor.py` enthält `urllib.request`, den optionalen Client im Konstruktor, `execute_async`, `WebCommandException` und `json.dumps(command.to_dict())`. | AK-5, AK-6, AK-7, AK-8, AK-10, AK-11 |
| TF-5 | `CommandProcessorTests.AddCommandProcessor_Python_IndexExportsCommandProcessor` ausführen | Die `__init__.py` im Wurzelordner exportiert `WebCommandProcessor`. | AK-13 |
| TF-6 | `PythonGenerationTests.SeparatedFiles_WithPythonCommandProcessor_GeneratesFileInRoot` ausführen | `WebCommandProcessor.py` enthält `execute`, `execute_async`, `urllib.request.Request` und `WebCommandException`; die `__init__.py` exportiert die Klasse. | AK-4, AK-6, AK-9, AK-11, AK-13 |
| TF-7 | `PythonGenerationTests.SeparatedFiles_WithoutCommandProcessor_GeneratesNoCommandProcessorFiles` ausführen | Ohne Aufruf entstehen keine Dateien des Command Processors. | AK-14 |
| TF-8 | Generierte Datei öffnen | Die Datei beginnt mit dem Hinweis `Delivered by ATK.TypeForge. Changes are overwritten when the types are regenerated.` und `from __future__ import annotations`. | AK-15 |
| TF-9 | `python -m py_compile` auf alle generierten Dateien ausführen | Keine Syntaxfehler. | AK-4, AK-11 |
| TF-10 | `WebCommandProcessor` gegen einen lokalen HTTP-Server ausführen | Der Request-Body enthält `$type` als erstes Feld, danach die Eigenschaften; die Antwort wird dekodiert zurückgegeben. | AK-8, AK-9 |
| TF-11 | `WebCommandProcessor` gegen eine URL mit Status 404 ausführen | `WebCommandException` wird geworfen und enthält Status und Antwortkörper. | AK-9, AK-11 |
| TF-12 | `await execute_async(command)` mit einem asynchronen Client ausführen | Der Request-Body enthält `$type` als erstes Feld; die Antwort wird dekodiert zurückgegeben. | AK-8, AK-9 |
| TF-13 | `await execute_async(command)` ohne Client ausführen | `WebCommandException` wird geworfen. | AK-10 |
