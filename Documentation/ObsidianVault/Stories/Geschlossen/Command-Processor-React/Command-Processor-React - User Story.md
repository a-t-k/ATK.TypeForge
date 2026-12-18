---
tags:
  - convert/to/TypeScript
  - user-story
  - status/geschlossen
  - stand/2026-12-18
stand: 2026-12-18
gehoert-zu: "[[User Stories]]"
workflow: "[[Workflow Command-Processor-React]]"
---

> 📖 **Begriffe:** Alle Fachbegriffe sind im
> [[Glossar - Ubiquitous Language|Glossar – Ubiquitous Language]] erklärt.

## 1. Die User Story

Als Entwicklerin eines React-Frontends möchte ich mit den generierten [[Glossar - Ubiquitous Language#Command|Commands]] über einen fertigen [[Glossar - Ubiquitous Language#Command Processor|Command Processor]] mit dem Backend kommunizieren, damit ich den HTTP-Aufruf und die JSON-Serialisierung nicht in jedem Projekt neu schreiben muss.

## 2. Worum geht es?

Die Bibliothek `ATK.TypeForge` erzeugt TypeScript-Typen aus C#-Typen. Damit ein React-Projekt die Commands auch ausführen kann, liefert der Generator auf Wunsch einen frameworkspezifischen Command Processor im [[Glossar - Ubiquitous Language#Zielordner|Zielordner]] mit. Die Dateien liegen auf der Wurzelebene neben dem [[Glossar - Ubiquitous Language#Command-Interface|Command-Interface]] und der `api.ts`, damit der Konsument sie mit einem Import aus dem Wurzelordner erreicht.

React kennt keine Dependency Injection. Der Command Processor ist deshalb eine Klasse, die ohne Client `fetch` nutzt und optional einen `WebCommandHttpClient` im Konstruktor annimmt. Die Command-URL kommt zur Laufzeit aus `configureCommands(...)`, `loadCommandConfig(url)` oder dem `CommandProvider`-Context. Fehler sind `Error`-Instanzen mit `status` und `body`, keine eigene Exception-Klasse.

Die Auslieferung ist optional. Ohne Aufruf von `AddCommandProcessor()` bleibt die Ausgabe unverändert. Der Aufruf ist nur im Modus [[Glossar - Ubiquitous Language#SeparatedFiles|SeparatedFiles]] und nur bei Renderern mit Command-Processor-Unterstützung möglich.

## 3. Ablauf

1. Der Aufrufer erstellt den Generator und wählt `TypeScript` und `SeparatedFiles`.
2. Der Aufrufer setzt Command-Interface, Filter-Interface und Rückgabetyp und übergibt die Command-Typen.
3. Der Aufrufer ruft `AddCommandProcessor().React()` auf.
4. Der Generator erzeugt die Typdateien wie gewohnt und ergänzt die Dateien des Command Processors im Wurzelordner.
5. Die Wurzel-`index.ts` exportiert die Dateien des Command Processors mit.
6. Der Aufrufer schreibt die Dateien in den Zielordner.
7. Der Konsument setzt die Command-URL über `configureCommands(...)`, `loadCommandConfig(url)` oder `<CommandProvider commandUrl="...">` und nutzt `WebCommandProcessor` oder `useWebCommand()`.

## 4. Akzeptanzkriterien

| Nr. | Kriterium |
|---|---|
| AK-1 | Der Aufruf erfolgt über `AddCommandProcessor()` auf dem Generator im Modus [[Glossar - Ubiquitous Language#SeparatedFiles|SeparatedFiles]]. |
| AK-2 | Die Auswahl des Frameworks erfolgt über `AddCommandProcessor().React()`. |
| AK-3 | `AddCommandProcessor().React()` liefert die Dateien `webCommandProcessor.ts`, `config.ts` und `useWebCommand.ts` im [[Glossar - Ubiquitous Language#Zielordner|Zielordner]] auf der Wurzelebene. |
| AK-4 | Die Dateien des Command Processors entstehen als `BuildFile` mit `BuildFiLeType.CommandProcessor`. |
| AK-5 | `webCommandProcessor.ts` enthält die Klasse `WebCommandProcessor` mit `execute`, `executeAsync`, `executeAsyncBackend`, `init`, `doDownload`, `b64toBlob` und `fileToBase64`. |
| AK-6 | `webCommandProcessor.ts` importiert das [[Glossar - Ubiquitous Language#Command-Interface|Command-Interface]] aus `./<Name>` und `getCommandUrl` aus `./config`. |
| AK-7 | Der Name des Command-Interface in `webCommandProcessor.ts` und `useWebCommand.ts` folgt `SetRequestCommandInterfaceNameForGeneratedCommands`. |
| AK-8 | `webCommandProcessor.ts` enthält das Interface `WebCommandHttpClient` mit `post(url, body, headers)` und den optionalen Konstruktor-Parameter `httpClient?: WebCommandHttpClient`. |
| AK-9 | Ohne Client sendet `executeAsync` `JSON.stringify(command)` per `fetch` an die Command-URL; mit Client ruft es `httpClient.post(url, body, headers)` auf. |
| AK-10 | Ein Status außerhalb 200 bis 299 wirft einen `Error` mit `status` und `body`; das Interface `WebCommandError` erweitert `Error` um diese Felder. Es gibt keine Klasse `WebCommandException`. |
| AK-11 | `config.ts` enthält `CommandSettings` mit `commandUrl`, `configureCommands(next)`, `getCommandUrl()` und `loadCommandConfig(url = 'assets/config.json')`; die Command-URL wird zur Laufzeit gelesen, kein `environment`-Import. |
| AK-12 | `useWebCommand.ts` enthält `CommandProvider` mit `commandUrl` und `processor`, `useWebCommandProcessor()` und `useWebCommand()` mit `executeAsync`, `loading` und `error`. |
| AK-13 | Die Wurzel-`index.ts` exportiert `webCommandProcessor`, `config` und `useWebCommand` mit `export * from "./<name>";`. |
| AK-14 | Die `api.ts` im Wurzelordner exportiert die Dateien des Command Processors nicht. |
| AK-15 | Ohne Aufruf von `AddCommandProcessor()` entstehen keine Dateien des Command Processors. |
| AK-16 | Die Dateien des Command Processors beginnen mit dem Hinweis `Delivered by ATK.TypeForge. Changes are overwritten when the types are regenerated.` |
| AK-17 | Der Command Processor sendet `JSON.stringify(command)` per HTTP-POST an die Command-URL, sodass `$type` als erstes Feld im JSON steht. |

## 5. Nicht-Ziele

- Keine Auslieferung im Modus [[Glossar - Ubiquitous Language#OneFile|OneFile]].
- Keine Erzeugung von `main.tsx`, `vite.config.ts` oder `package.json`; der Konsument richtet das React-Projekt selbst ein.
- Keine Anpassung der generierten Commands an den Command Processor.
- Keine Laufzeit-Konvertierung von Daten zwischen C# und TypeScript.
- Keine eigene Exception-Klasse; Fehler bleiben `Error` mit `status` und `body`.

## 6. Offene Punkte

- Ob der Command Processor auch im Modus [[Glossar - Ubiquitous Language#OneFile|OneFile]] ausgeliefert werden soll, steht aus.
- Eine Prüfung der erzeugten Dateien mit `tsc --strict` in einem React-Projekt steht aus.
