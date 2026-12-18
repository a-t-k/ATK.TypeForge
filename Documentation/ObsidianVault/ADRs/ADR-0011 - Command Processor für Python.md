---
tags:
  - adr
  - adr/0011
  - stand/2026-12-18
stand: 2026-12-18
status: akzeptiert
---

> 📖 **Begriffe:** Alle Fachbegriffe sind im
> [[Glossar - Ubiquitous Language|Glossar – Ubiquitous Language]] erklärt.

## 1. Kontext

Der [[Glossar - Ubiquitous Language#Command Processor|Command Processor]] wird für Angular und PHP ausgeliefert. Python-Dienste brauchen denselben Dienst: die generierten [[Glossar - Ubiquitous Language#Command|Commands]] per HTTP-POST an die Command-URL senden und die Antwort dekodieren. Python bringt mit `urllib.request` einen HTTP-Client in der Standardbibliothek mit; `requests` und `httpx` sind verbreitet, aber zusätzliche Abhängigkeiten. Asynchrone Dienste brauchen einen asynchronen Aufruf.

## 2. Entscheidung

Der Python-Generator liefert auf Wunsch einen Command Processor im [[Glossar - Ubiquitous Language#Zielordner|Zielordner]] mit:

- Der Aufruf erfolgt über `AddCommandProcessor().Python()` auf dem Generator im Modus [[Glossar - Ubiquitous Language#SeparatedFiles|SeparatedFiles]].
- Die Datei `WebCommandProcessor.py` liegt auf der Wurzelebene neben dem [[Glossar - Ubiquitous Language#Command-Interface|Command-Interface]].
- Die Datei entsteht als `BuildFile` mit `BuildFiLeType.CommandProcessor` und wird von der `__init__.py` mit exportiert.
- Die Datei liegt als T4-Template unter `Templates/Python/CommandProcessor/Python/`.
- Der Name des Command-Interface in `WebCommandProcessor.py` folgt `SetRequestCommandInterfaceNameForGeneratedCommands`.
- Der Konstruktor nimmt die Command-URL als ersten Parameter und optional einen HTTP-Client.
- Ohne Client nutzt `execute` `urllib.request`; damit braucht der Konsument keine Abhängigkeit.
- `execute_async` nutzt einen asynchronen Client (zum Beispiel `httpx.AsyncClient`) und wirft `WebCommandException`, wenn keiner übergeben wurde.
- `WebCommandException` erbt von `Exception` und trägt `status` und `response_body`.

## 3. Begründung

- `urllib.request` ist in der Standardbibliothek und braucht keine Abhängigkeit.
- Ein fester Client würde den Konsumenten auf `requests` oder `httpx` festlegen; der optionale Parameter lässt beides offen.
- `execute_async` mit einem asynchronen Client ist der übliche Weg in asynchronen Diensten; ohne Client bleibt der Aufruf synchron.
- Die Command-URL kommt als Konstruktor-Parameter, weil Python keinen DI-Container in der Sprache hat; wie der Konsument sie liest, entscheidet er selbst.
- Die Commands sind `@dataclass(slots=True, kw_only=True)` und haben damit schon einen Keyword-Konstruktor; ein `init()` wie in Angular ist nicht nötig.

## 4. Konsequenzen

- Die User Story `Command-Processor-Python` liegt unter `Stories/Geschlossen/` und beschreibt das Verhalten in AK-1 bis AK-16.
- `CommandProcessorFramework` enthält den Wert `Python`; `ICommandProcessorSelector` enthält `Python()`.
- `PythonRenderer` implementiert `SupportsCommandProcessor` und `RenderCommandProcessor`.
- Das Glossar nennt die Python-Datei im Eintrag `Command Processor`.
- Offene Punkte: Prüfung mit mypy oder pyright, `asyncio.to_thread` als Ausweichweg für `execute_async`, Konfigurationsanbindung für FastAPI und Django.

## 5. Alternativen

| Alternative | Warum nicht |
|---|---|
| `requests` fest einbauen | Zusätzliche Abhängigkeit für jedes Projekt |
| Nur `urllib.request` ohne Client | Kein asynchroner Aufruf möglich |
| `httpx` fest einbauen | Legt den Konsumenten auf eine Bibliothek fest |
| Konfigurationsdatei wie in Angular | Python hat keinen DI-Container in der Sprache; der Konsument liest die URL selbst |

## 6. Verweise

- [[ADR-0007 - Command Processor als Teil der Generierung]]
- [[ADR-0009 - WebCommandProcessor statt CommandProcessor]]
- [[ADR-0010 - Command Processor für PHP]]
- [[Command-Processor-Python - User Story]]
- [[Python-Generierung - User Story]]
