---
tags:
  - convert/to/TypeScript
  - user-story
  - status/geschlossen
  - stand/2026-12-18
stand: 2026-12-18
gehoert-zu: "[[User Stories]]"
workflow: "[[Workflow Command-Processor]]"
---

> 📖 **Begriffe:** Alle Fachbegriffe sind im
> [[Glossar - Ubiquitous Language|Glossar – Ubiquitous Language]] erklärt.

## 1. Die User Story

Als Entwicklerin eines Angular-Frontends möchte ich mit den generierten [[Glossar - Ubiquitous Language#Command|Commands]] über einen fertigen [[Glossar - Ubiquitous Language#Command Processor|Command Processor]] mit dem Backend kommunizieren, damit ich den HTTP-Aufruf und die JSON-Serialisierung nicht in jedem Projekt neu schreiben muss.

## 2. Worum geht es?

Die Bibliothek `ATK.TypeForge` erzeugt TypeScript-Typen aus C#-Typen. Damit ein Angular-Projekt die Commands auch ausführen kann, liefert der Generator auf Wunsch einen frameworkspezifischen Command Processor im [[Glossar - Ubiquitous Language#Zielordner|Zielordner]] mit. Die Dateien liegen auf der Wurzelebene neben dem [[Glossar - Ubiquitous Language#Command-Interface|Command-Interface]] und der `api.ts`, damit der Konsument sie mit einem Import aus dem Wurzelordner erreicht.

Der Command Processor ist ein Angular-Dienst, der die Commands per HTTP-POST an die konfigurierte Command-URL sendet. Er nutzt die generierten Commands unverändert: `JSON.stringify(command)` enthält `$type` als erstes Feld, sodass der C#-ModelBinder das Command wieder deserialisieren kann.

Die Auslieferung ist optional. Ohne Aufruf von `AddCommandProcessor()` bleibt die Ausgabe unverändert. Der Aufruf ist nur im Modus [[Glossar - Ubiquitous Language#SeparatedFiles|SeparatedFiles]] und nur bei Renderern mit Command-Processor-Unterstützung möglich.

## 3. Ablauf

1. Der Aufrufer erstellt den Generator und wählt `TypeScript` und `SeparatedFiles`.
2. Der Aufrufer setzt Command-Interface, Filter-Interface und Rückgabetyp und übergibt die Command-Typen.
3. Der Aufrufer ruft `AddCommandProcessor().Angular()` auf.
4. Der Generator erzeugt die Typdateien wie gewohnt und ergänzt die Dateien des Command Processors im Wurzelordner.
5. Die Wurzel-`index.ts` exportiert die Dateien des Command Processors mit.
6. Der Aufrufer schreibt die Dateien in den Zielordner.
7. Der Konsument providet `provideAppConfig(url)`, `BaseHttp`, `WebCommandProcessor` und `{ provide: Window, useValue: window }` in `app.config.ts` und legt die Command-URL in seiner Laufzeit-Konfiguration fest.

## 4. Akzeptanzkriterien

| Nr. | Kriterium |
|---|---|
| AK-1 | Der Aufruf erfolgt über `AddCommandProcessor()` auf dem Generator im Modus [[Glossar - Ubiquitous Language#SeparatedFiles|SeparatedFiles]]. |
| AK-2 | Die Auswahl des Frameworks erfolgt über `AddCommandProcessor().Angular()`. |
| AK-3 | `AddCommandProcessor().Angular()` liefert die Dateien `webCommandProcessor.ts`, `base.http.ts` und `config.ts` im [[Glossar - Ubiquitous Language#Zielordner|Zielordner]] auf der Wurzelebene. |
| AK-4 | Die Dateien des Command Processors entstehen als `BuildFile` mit `BuildFiLeType.CommandProcessor`. |
| AK-5 | `webCommandProcessor.ts` enthält die Klasse `WebCommandProcessor` mit `execute`, `executeAsync`, `executeAsyncBackend`, `init`, `doDownload`, `b64toBlob` und `fileToBase64`. |
| AK-6 | `webCommandProcessor.ts` importiert das [[Glossar - Ubiquitous Language#Command-Interface|Command-Interface]] aus `./<Name>`, `BaseHttp` aus `./base.http` und `AppConfig` aus `./config`. |
| AK-7 | Der Name des Command-Interface in `webCommandProcessor.ts` folgt `SetRequestCommandInterfaceNameForGeneratedCommands`. |
| AK-8 | `base.http.ts` enthält die Klasse `BaseHttp` mit `header()`, `handleError()` und `extractData()`. |
| AK-9 | `config.ts` enthält die Klasse `AppConfig` mit `AppSettings`, `set()`, `load(url)` und `provideAppConfig(url)`; die Command-URL wird zur Laufzeit aus einer Konfiguration gelesen, die der Konsument in Angular festlegt. |
| AK-10 | `provideAppConfig(url)` lädt die JSON-Datei beim App-Start über `provideAppInitializer`; ohne Angabe lautet die URL `assets/config.json`. Die Konfigurationsdatei enthält `{ "commandUrl": "..." }`. |
| AK-11 | Die Wurzel-`index.ts` exportiert `webCommandProcessor`, `base.http` und `config` mit `export * from "./<name>";`. |
| AK-12 | Die `api.ts` im Wurzelordner exportiert die Dateien des Command Processors nicht. |
| AK-13 | Ohne Aufruf von `AddCommandProcessor()` entstehen keine Dateien des Command Processors. |
| AK-14 | `AddCommandProcessor()` wirft `NotSupportedException` bei Renderern ohne Command-Processor-Unterstützung (PHP, Python, Rust). |
| AK-15 | Die Dateien des Command Processors beginnen mit dem Hinweis `Delivered by ATK.TypeForge. Changes are overwritten when the types are regenerated.` |
| AK-16 | Der Command Processor sendet `JSON.stringify(command)` per HTTP-POST an die Command-URL, sodass `$type` als erstes Feld im JSON steht. |

## 5. Nicht-Ziele

- Keine Command Processor für PHP, Python oder Rust.
- Keine Auslieferung im Modus [[Glossar - Ubiquitous Language#OneFile|OneFile]].
- Keine Erzeugung von `app.config.ts`, `environment.ts` oder `angular.json`; der Konsument providet die Dienste selbst.
- Keine Anpassung der generierten Commands an den Command Processor.
- Keine Laufzeit-Konvertierung von Daten zwischen C# und TypeScript.

## 6. Offene Punkte

- Weitere Frameworks (React, Vue, Svelte) stehen aus.
- Ob der Command Processor auch im Modus [[Glossar - Ubiquitous Language#OneFile|OneFile]] ausgeliefert werden soll, steht aus.
- Eine Prüfung der erzeugten Dateien mit `tsc --strict` in einem Angular-Projekt steht aus.
