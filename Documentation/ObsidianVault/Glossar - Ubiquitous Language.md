---
tags:
  - glossar
  - stand/2026-12-18
stand: 2026-12-18
---

## Begriffsindex

- [[#ADR]]
- [[#Command]]
- [[#Command-Interface]]
- [[#Command Processor]]
- [[#DTO]]
- [[#Enum]]
- [[#Folder-Export]]
- [[#Generischer Typ]]
- [[#Generator]]
- [[#Generierungsmodus]]
- [[#Interface]]
- [[#Namenskollision]]
- [[#Nullable]]
- [[#OneFile]]
- [[#Reflection]]
- [[#Request Command]]
- [[#SeparatedFiles]]
- [[#T4-Template]]
- [[#Typ-Abhängigkeit]]
- [[#Typ-Metadaten]]
- [[#ZIP-Export]]
- [[#Zielordner]]

## ADR

**Kurz:** Ein Dokument, das eine Architekturentscheidung festhält.

**Details:** Ein ADR beschreibt Kontext, Entscheidung, Begründung, Konsequenzen und Alternativen. Es liegt im Ordner `ADRs/` des Haupt-Vaults und ist fortlaufend nummeriert. Ein ADR wird nicht geändert, sondern durch ein neues ADR abgelöst.

**Abgrenzung:** Keine User Story; ein ADR beschreibt eine Entscheidung, keine Anforderung.

**Im Code:** `Documentation/ObsidianVault/ADRs/`.

## Folder-Export

**Kurz:** Eine Datei, die alle Typen eines Ordners weiterreicht.

**Details:** Im Modus [[#SeparatedFiles]] legt der [[#Generator]] je Ordner eine Exportdatei an, die alle Typen dieses Ordners exportiert. Die Datei `index.ts` im [[#Zielordner]] exportiert alle Exportdateien der Ordner. Der Konsument importiert nur aus dem Index. In TypeScript heißt diese Datei `api.ts` und das Muster Barrel-Export; in PHP heißt sie `index.php` mit `require_once` (Basisklassen und Interfaces zuerst) und der Index `autoload.php`, in Python heißt sie `__init__.py` mit Re-Exports und der Index `__init__.py`. In Rust heißt sie `mod.rs` mit `pub use` und `pub mod` für Unterordner und der Index `lib.rs`.

**Abgrenzung:** Kein eigener Typ, nur eine Exportdatei.

**Im Code:** `ILanguageRenderer.RenderFolderExport`, `ILanguageRenderer.RenderIndex`, `TypeScriptRenderer.RenderFolderExport`, `TypeScriptRenderer.RenderIndex`, `PhpRenderer.RenderFolderExport`, `PhpRenderer.RenderIndex`, `PythonRenderer.RenderFolderExport`, `PythonRenderer.RenderIndex`, `RustRenderer.RenderFolderExport`, `RustRenderer.RenderIndex`.

## Command

**Kurz:** Ein C#-Typ, der eine auszuführende Aktion beschreibt.

**Details:** Ein Command ist eine Klasse, die das [[#Command-Interface]] implementiert und nicht abstrakt ist. Der Generator erzeugt daraus eine TypeScript-Klasse mit optionalen Eigenschaften und einem Rückgabetyp, eine PHP-Klasse mit nullable Eigenschaften (`= null`) und dem Rückgabetyp im PHPDoc `@implements ICommand<…>`, eine Python-Dataclass mit nullable Eigenschaften (`= None`) und dem Rückgabetyp im Kommentar `# implements ICommand<…>` oder eine Rust-Struktur mit `Option<T>`-Eigenschaften und dem Rückgabetyp im Kommentar `// implements ICommand<…>`. Jeder Command enthält das Feld `$type` mit dem Typnamen für die JSON-Deserialisierung in C#; in PHP liefert `jsonSerialize()` `$type` als erstes Feld, in Python `to_dict()`, in Rust `to_json()` mit `#[serde(rename = "$type")]`.

**Abgrenzung:** Kein [[#DTO]]; ein Command trägt eine Aktion, ein DTO nur Daten.

**Im Code:** `GeneratorTypeKind.CommandClass`, `CommandTypeScriptGenerator`, `CommandPhpGenerator`, `CommandPythonGenerator`, `CommandRustGenerator`.

## Command-Interface

**Kurz:** Die Schnittstelle der Zielsprache, die jeder generierte Command implementiert.

**Details:** Der Name ist konfigurierbar, Standard ist `ICommand`. In TypeScript ist die Schnittstelle generisch über den Rückgabetyp: `export interface ICommand<T>{ _?: T}`. In PHP ist sie nicht generisch: `interface ICommand` mit dem PHPDoc `@template T`; der Rückgabetyp steht am Command im PHPDoc `@implements ICommand<bool>`. In Python ist sie ein `Protocol` mit dem Typparameter `T`: `class ICommand(Protocol[T])`; der Rückgabetyp steht am Command im Kommentar `# implements ICommand<bool>`. In Rust ist sie ein Trait mit dem Typparameter `T`: `pub trait ICommand<T> {}`; der Rückgabetyp steht am Command im Kommentar `// implements ICommand<bool>`. Sie wird in beiden [[#Generierungsmodus|Generierungsmodi]] genau einmal erzeugt.

**Abgrenzung:** Nicht zu verwechseln mit dem C#-Interface, das als Filter dient (siehe [[#Request Command]]).

**Im Code:** `CommandInterface.RequestCommandInterfaceName`, `CommandInterface.tt`, `Templates/Python/SeparatedFiles/CommandInterface/CommandInterface.tt`, `Templates/Rust/SeparatedFiles/CommandInterface/CommandInterface.tt`.

## Command Processor

**Kurz:** Ein frameworkspezifischer Dienst, der die generierten [[#Command|Commands]] ausführt.

**Details:** Der Command Processor wird im Modus [[#SeparatedFiles]] auf Wunsch über `AddCommandProcessor()` mitgeliefert und liegt im [[#Zielordner]] neben dem [[#Command-Interface]] und der `api.ts`. Für Angular liefert `AddCommandProcessor().Angular()` die Dateien `webCommandProcessor.ts` mit `execute`, `executeAsync`, `executeAsyncBackend`, `init`, `doDownload`, `b64toBlob` und `fileToBase64`, `base.http.ts` mit `header()`, `handleError()` und `extractData()` sowie `config.ts` mit `AppConfig`, das die Command-URL zur Laufzeit aus einer Konfiguration des Konsumenten liest (`provideAppConfig(url)`, Standard `assets/config.json`). Der Name des Command-Interface in `webCommandProcessor.ts` folgt `SetRequestCommandInterfaceNameForGeneratedCommands`. Die Wurzel-`index.ts` exportiert die Dateien mit. Der Konsument providet `provideAppConfig(url)`, `BaseHttp`, `WebCommandProcessor` und `{ provide: Window, useValue: window }` in `app.config.ts`. Für React liefert `AddCommandProcessor().React()` die Dateien `webCommandProcessor.ts` mit `execute`, `executeAsync`, `executeAsyncBackend`, `init`, `doDownload`, `b64toBlob` und `fileToBase64`, `config.ts` mit `configureCommands`, `getCommandUrl` und `loadCommandConfig` sowie `useWebCommand.ts` mit `CommandProvider`, `useWebCommandProcessor` und `useWebCommand`; ohne Client nutzt der Prozessor `fetch`, optional nimmt der Konstruktor einen `WebCommandHttpClient`, Fehler sind `Error` mit `status` und `body`. Für PHP liefert `AddCommandProcessor().Php()` die Dateien `WebCommandProcessor.php` mit `execute($command)` und `WebCommandException.php`; der Konstruktor nimmt die Command-URL und optional einen PSR-18-Client mit PSR-17-Factories, ohne Client nutzt `execute` `ext-curl`. Für Python liefert `AddCommandProcessor().Python()` die Datei `WebCommandProcessor.py` mit `execute(command)` und `execute_async(command)`; der Konstruktor nimmt die Command-URL und optional einen HTTP-Client, ohne Client nutzt `execute` `urllib.request`. Für Rust liefert `AddCommandProcessor().Rust()` die Datei `web_command_processor.rs` mit `WebCommandProcessor` und `WebCommandException`; `execute` und `execute_async` nutzen `reqwest` und geben `Result<T, WebCommandException>` zurück.

**Abgrenzung:** Kein [[#Command]] und kein [[#Command-Interface]]; der Command Processor führt Commands aus, er beschreibt sie nicht.

**Im Code:** `ISeparatedFilesGenerator.AddCommandProcessor`, `ICommandProcessorSelector.Angular`, `ICommandProcessorSelector.Php`, `ICommandProcessorSelector.Python`, `ICommandProcessorSelector.Rust`, `CommandProcessorOptions`, `CommandProcessorFramework`, `BuildFiLeType.CommandProcessor`, `Templates/TypeScript/CommandProcessor/Angular/`, `Templates/Php/CommandProcessor/Php/`, `Templates/Python/CommandProcessor/Python/`, `Templates/Rust/CommandProcessor/Rust/`.

## DTO

**Kurz:** Ein reiner Datenträger ohne Verhalten.

**Details:** DTOs werden über `AddRangeOfExtraTypesToGenerate` übergeben und als TypeScript-Interface, PHP-Klasse, Python-Dataclass oder Rust-Struktur erzeugt. Abhängige Typen werden automatisch ergänzt.

**Abgrenzung:** Kein [[#Command]].

**Im Code:** `AddRangeOfExtraTypesToGenerate`, `ComplexTypeScriptGenerator`, `ComplexTypePhpGenerator`, `ComplexTypePythonGenerator`, `ComplexTypeRustGenerator`.

## Enum

**Kurz:** Eine C#-Enumeration, die als Enum der Zielsprache erzeugt wird.

**Details:** Der Generator übernimmt die Namen und die numerischen Werte. In TypeScript entsteht `export enum`, in PHP `enum X: int` mit `case`-Einträgen, in Python `class X(IntEnum)` mit Einträgen in der Form `Name = Wert`, in Rust `#[repr(i32)] pub enum X` mit `Name = Wert`. Unterstützt werden Enums mit `int` und `byte` als zugrunde liegendem Typ.

**Abgrenzung:** Kein [[#Interface]].

**Im Code:** `GeneratorTypeKind.Enum`, `EnumTypeScriptGenerator`, `EnumPhpGenerator`, `EnumPythonGenerator`, `EnumRustGenerator`.

## Generischer Typ

**Kurz:** Ein Typ mit Typparametern, zum Beispiel `PaginationResponse<T>`.

**Details:** Der Generator erhält die Typparameter in der Ausgabe. Bei einer generischen Typdefinition werden die Parameternamen übernommen, zum Beispiel `PaginationResponse<T>`. Bei einer geschlossenen generischen Verwendung werden die konkreten Argumente eingesetzt, zum Beispiel `PaginationResponse<User>`. In PHP stehen die Typparameter nur im PHPDoc (`@template T`, `@var T[]`), weil PHP keine generischen Typen kennt. In Python werden sie als Typparameter geschrieben, zum Beispiel `PaginationResponse[T]` und `list[T]`. In Rust werden sie als Typparameter geschrieben, zum Beispiel `PaginationResponse<T>` und `Vec<T>`.

**Abgrenzung:** Kein [[#Nullable]].

**Im Code:** `TypeNameResolver.Resolve`, `PhpTypeNameResolver.ResolveDocType`, `PythonTypeNameResolver.ResolveDocType`, `RustTypeNameResolver.ResolveDocType`, `TypeFileGenerator.GetFileNameFromType`.

## Generator

**Kurz:** Die Bibliothek `ATK.TypeForge`, die aus C#-Typen TypeScript-, PHP-, Python- oder Rust-Code erzeugt.

**Details:** Einstiegspunkt ist `Generator.TypeScript`, `Generator.Php`, `Generator.Python` oder `Generator.Rust`. Von dort führt der Weg über einen [[#Generierungsmodus]] zu den Typ-Metadaten, dem gerenderten Text und schließlich zu den Dateien. Der Name ist sprachneutral gewählt, damit später weitere Ziel- und Quellsprachen ergänzt werden können.

**Abgrenzung:** Kein Werkzeug für Laufzeit-Konvertierung von Daten.

**Im Code:** `Generator`, `IGenerator`, `TypeScriptGenerator`, `PhpGenerator`, `PythonGenerator`, `RustGenerator`, `ILanguageRenderer`, `TypeScriptRenderer`, `PhpRenderer`, `PythonRenderer`, `RustRenderer`.

## Generierungsmodus

**Kurz:** Die Art, wie die Ausgabe auf Dateien verteilt wird.

**Details:** Es gibt zwei Modi: [[#SeparatedFiles]] erzeugt eine Datei je Typ mit [[#Folder-Export]], [[#OneFile]] erzeugt eine einzige Datei mit allen Typen.

**Abgrenzung:** Kein Format der Typen; die Typen sind in beiden Modi gleich.

**Im Code:** `IGenerator.OneFile`, `IGenerator.SeparatedFiles`.

## Interface

**Kurz:** Eine C#-Schnittstelle, die als Interface der Zielsprache erzeugt wird.

**Details:** Interfaces werden wie Klassen behandelt, aber als `export interface` (TypeScript), `interface` (PHP), `class X(Protocol)` (Python) oder `pub trait` (Rust) ausgegeben. Sie können von anderen Interfaces erben. In PHP deklarieren Interfaces ihre typisierten Eigenschaften über Property Hooks (`public int $id { get; set; }`, PHP 8.4). In Rust deklariert ein Trait Getter-Methoden, und jede Struktur erhält einen `impl`-Block.

**Abgrenzung:** Nicht zu verwechseln mit dem [[#Command-Interface]].

**Im Code:** `GeneratorTypeKind.Interface`, `InterfaceGeneratorType`, `ComplexTypePhpGenerator`, `ComplexTypePythonGenerator`, `ComplexTypeRustGenerator`.

## Namenskollision

**Kurz:** Zwei Typen mit gleichem Namen aus verschiedenen Namensräumen.

**Details:** Im Modus [[#SeparatedFiles]] erhalten Kollisionen einen Zähler als Suffix, zum Beispiel `UserRoles_1`. Der Export in der `api.ts` verwendet dann einen Alias, damit der ursprüngliche Name erhalten bleibt. In PHP wird nur die Datei umbenannt; der Klassenname bleibt, weil die Namensräume die Typen trennen. In Python wird die Datei umbenannt und die `__init__.py` exportiert den Typ unter dem ursprünglichen Namen. In Rust wird die Datei umbenannt und die `mod.rs` exportiert den Typ unter dem ursprünglichen Namen.

**Abgrenzung:** Keine Umbenennung der C#-Typen.

**Im Code:** `SeparatedFilesGeneratorWithRenderedTypes.PreventNameCollision`.

## Nullable

**Kurz:** Ein C#-Typ, der `null` annehmen kann, zum Beispiel `int?`.

**Details:** Der Generator entfernt die Nullable-Hülle und erzeugt den Basistyp. In der TypeScript-Ausgabe entsteht kein `| null`. In PHP entsteht `?T` und im PHPDoc `T|null`; `mixed` bleibt `mixed`. In Python entsteht `T | None`. In Rust entsteht `Option<T>`.

**Abgrenzung:** Kein optionales Feld; optionale Felder entstehen nur bei Command-Eigenschaften.

**Im Code:** `TypeNameResolver.Resolve`, `PhpTypeNameResolver.Resolve`, `PythonTypeNameResolver.Resolve`, `RustTypeNameResolver.Resolve`, `TypeDependencyResolver.GetDependencies`.

## OneFile

**Kurz:** Ein [[#Generierungsmodus]], bei dem alle Typen in einer Datei stehen.

**Details:** Die Ausgabe enthält Warnhinweis, [[#Command-Interface]], alle [[#Enum|Enums]], alle [[#Command|Commands]] und alle übrigen Typen in dieser Reihenfolge. Es gibt keine Importe. In PHP, Python und Rust nutzen alle Typen den globalen Namensraum.

**Abgrenzung:** Kein [[#Folder-Export]].

**Im Code:** `OneFileGenerator`, `OneFileGeneratorWithMetaData`.

## Reflection

**Kurz:** Das Auslesen von Typinformationen zur Laufzeit in .NET.

**Details:** Der Generator liest Eigenschaften, Basisklassen, Interfaces und Dokumentation über Reflection aus. Die C#-Typen müssen dafür geladen sein.

**Abgrenzung:** Keine Quelltextanalyse.

**Im Code:** `System.Type`, `MetadataHelper`.

## Request Command

**Kurz:** Ein C#-Interface, das einen Command als Anfrage kennzeichnet.

**Details:** Der Name des Interfaces ist frei wählbar und wird über `SetInterfaceFilter` gesetzt. Nur Klassen, die dieses Interface implementieren, werden als Commands erkannt.

**Abgrenzung:** Kein [[#Command-Interface]] in der Zielsprache.

**Im Code:** `SetInterfaceFilter`, `AddRangeOfCommandTypesToGenerate`.

## SeparatedFiles

**Kurz:** Ein [[#Generierungsmodus]], bei dem jeder Typ in einer eigenen Datei steht.

**Details:** Die Dateien liegen in Ordnern, die dem C#-Namensraum entsprechen. Jeder Ordner erhält eine `api.ts` (TypeScript), `index.php` (PHP), `__init__.py` (Python) oder `mod.rs` (Rust), der [[#Zielordner]] eine `index.ts`, `autoload.php`, `__init__.py` oder `lib.rs`. Jede Datei beginnt mit einem Warnhinweis und enthält die nötigen Importe. In PHP wird der C#-Namensraum 1:1 mit Backslash übernommen, und die Dateien werden ohne BOM geschrieben. In Python wird der Namensraum in Kleinschreibung als Paketpfad abgebildet, zum Beispiel `atk/typeforge/sample/contracts`. In Rust wird der Namensraum in snake_case als Modulpfad abgebildet, zum Beispiel `atk/typeforge/sample/contracts`.

**Abgrenzung:** Kein [[#OneFile]].

**Im Code:** `SeparatedFilesGenerator`, `SeparatedFilesGeneratorWithMetaData`, `SeparatedFilesGeneratorWithRenderedTypes`.

## T4-Template

**Kurz:** Eine Textvorlage, die den Code der Zielsprache erzeugt.

**Details:** Die Vorlagen liegen je Sprache getrennt, zum Beispiel unter `Templates/TypeScript/SeparatedFiles/`, `Templates/Php/SeparatedFiles/`, `Templates/Python/SeparatedFiles/` und `Templates/Rust/SeparatedFiles/`. Sie werden zur Entwicklungszeit in C#-Klassen umgewandelt und zur Laufzeit mit den [[#Typ-Metadaten]] gefüllt.

**Abgrenzung:** Keine Laufzeit-Vorlage aus Dateien.

**Im Code:** `Templates/TypeScript/SeparatedFiles/**/*.tt`, `Templates/Php/SeparatedFiles/**/*.tt`, `Templates/Python/SeparatedFiles/**/*.tt`, `Templates/Rust/SeparatedFiles/**/*.tt`.

## Typ-Abhängigkeit

**Kurz:** Ein Typ, auf den ein anderer Typ verweist.

**Details:** Der Generator löst Abhängigkeiten rekursiv über Eigenschaften, Basisklassen und Interfaces auf. Einfache Werttypen, `Guid`, `DateTime` und Sammlungen gelten nicht als Abhängigkeit. Im Modus [[#SeparatedFiles]] entstehen daraus die Importe.

**Abgrenzung:** Keine Abhängigkeit über Methoden; Methoden werden standardmäßig nicht aufgelöst.

**Im Code:** `TypeDependencyResolver`, `TypeDependencyResolverOptions`.

## Typ-Metadaten

**Kurz:** Die Beschreibung eines C#-Typs für die Vorlagen.

**Details:** Die Metadaten enthalten Name, Art, Mitglieder, Basisklasse, Interfaces, Dokumentation und den Namen für die JSON-Deserialisierung (`TypeNameForJsonDeserialization`, im Command als `$type`). Sie werden einmal je Typ erzeugt und dedupliziert.

**Abgrenzung:** Kein fertiger Code der Zielsprache.

**Im Code:** `GeneratorType`, `GeneratorMember`, `MetadataHelper`.

## ZIP-Export

**Kurz:** Die Ausgabe der generierten Dateien als ZIP-Archiv im Speicher.

**Details:** Der Aufrufer ruft `ToZip()` auf und erhält ein `BuildedZipFile`. Die Einträge tragen relative Pfade mit `/` als Trennzeichen, ohne den [[#Zielordner]] als Präfix. Das Archiv kann als Byte-Array abgerufen, in einen Stream geschrieben oder als ZIP-Datei gespeichert werden. Die Kodierung der Einträge entspricht der Kodierung des Renderers.

**Abgrenzung:** Kein Ersatz für `Save`; der ZIP-Export ist ein zusätzlicher Ausgabeweg.

**Im Code:** `BuildedZipFile`, `BuildedSeparatedFiles.ToZip`, `IOneFileGeneratorWithMetaData.ToZip`.

## Zielordner

**Kurz:** Der Ordner, in den die generierten Dateien geschrieben werden.

**Details:** Der Zielordner wird beim Erzeugen der Dateien angegeben. Im Modus [[#SeparatedFiles]] kann er vor dem Schreiben geleert werden. Im Modus [[#OneFile]] wird nur geschrieben, wenn der Ordner existiert. Alternativ kann das Ergebnis über den [[#ZIP-Export]] ohne Zielordner ausgegeben werden.

**Abgrenzung:** Kein Quellordner.

**Im Code:** `BuildedSeparatedFiles.Save`, `OneFileGeneratorWithMetaData.Save`.
