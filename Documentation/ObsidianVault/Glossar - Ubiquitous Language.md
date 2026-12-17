---
tags:
  - glossar
  - stand/2026-12-17
stand: 2026-12-17
---

## Begriffsindex

- [[#ADR]]
- [[#Command]]
- [[#Command-Interface]]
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
- [[#Zielordner]]

## ADR

**Kurz:** Ein Dokument, das eine Architekturentscheidung festhält.

**Details:** Ein ADR beschreibt Kontext, Entscheidung, Begründung, Konsequenzen und Alternativen. Es liegt im Ordner `ADRs/` des Haupt-Vaults und ist fortlaufend nummeriert. Ein ADR wird nicht geändert, sondern durch ein neues ADR abgelöst.

**Abgrenzung:** Keine User Story; ein ADR beschreibt eine Entscheidung, keine Anforderung.

**Im Code:** `Documentation/ObsidianVault/ADRs/`.

## Folder-Export

**Kurz:** Eine Datei, die alle Typen eines Ordners weiterreicht.

**Details:** Im Modus [[#SeparatedFiles]] legt der [[#Generator]] je Ordner eine Exportdatei an, die alle Typen dieses Ordners exportiert. Die Datei `index.ts` im [[#Zielordner]] exportiert alle Exportdateien der Ordner. Der Konsument importiert nur aus dem Index. In TypeScript heißt diese Datei `api.ts` und das Muster Barrel-Export; in PHP heißt sie `index.php` mit `require_once`, in Python entspricht `__init__.py` mit Re-Exports demselben Zweck.

**Abgrenzung:** Kein eigener Typ, nur eine Exportdatei.

**Im Code:** `ILanguageRenderer.RenderFolderExport`, `ILanguageRenderer.RenderIndex`, `TypeScriptRenderer.RenderFolderExport`, `TypeScriptRenderer.RenderIndex`.

## Command

**Kurz:** Ein C#-Typ, der eine auszuführende Aktion beschreibt.

**Details:** Ein Command ist eine Klasse, die das [[#Command-Interface]] implementiert und nicht abstrakt ist. Der Generator erzeugt daraus eine TypeScript-Klasse mit optionalen Eigenschaften und einem Rückgabetyp.

**Abgrenzung:** Kein [[#DTO]]; ein Command trägt eine Aktion, ein DTO nur Daten.

**Im Code:** `GeneratorTypeKind.CommandClass`, `CommandTypeScriptGenerator`.

## Command-Interface

**Kurz:** Die TypeScript-Schnittstelle, die jeder generierte Command implementiert.

**Details:** Der Name ist konfigurierbar, Standard ist `ICommand`. Die Schnittstelle ist generisch über den Rückgabetyp: `export interface ICommand<T>{ _?: T}`. Sie wird in beiden [[#Generierungsmodus|Generierungsmodi]] genau einmal erzeugt.

**Abgrenzung:** Nicht zu verwechseln mit dem C#-Interface, das als Filter dient (siehe [[#Request Command]]).

**Im Code:** `CommandInterface.Settings.RequestCommandInterfaceName`, `CommandInterface.tt`.

## DTO

**Kurz:** Ein reiner Datenträger ohne Verhalten.

**Details:** DTOs werden über `AddRangeOfExtraTypesToGenerate` übergeben und als TypeScript-Interface erzeugt. Abhängige Typen werden automatisch ergänzt.

**Abgrenzung:** Kein [[#Command]].

**Im Code:** `AddRangeOfExtraTypesToGenerate`, `ComplexTypeScriptGenerator`.

## Enum

**Kurz:** Eine C#-Enumeration, die als TypeScript-Enum erzeugt wird.

**Details:** Der Generator übernimmt die Namen und die numerischen Werte. Unterstützt werden Enums mit `int` und `byte` als zugrunde liegendem Typ.

**Abgrenzung:** Kein [[#Interface]].

**Im Code:** `GeneratorTypeKind.Enum`, `EnumTypeScriptGenerator`.

## Generischer Typ

**Kurz:** Ein Typ mit Typparametern, zum Beispiel `PaginationResponse<T>`.

**Details:** Der Generator erhält die Typparameter in der TypeScript-Ausgabe. Bei einer generischen Typdefinition werden die Parameternamen übernommen, zum Beispiel `PaginationResponse<T>`. Bei einer geschlossenen generischen Verwendung werden die konkreten Argumente eingesetzt, zum Beispiel `PaginationResponse<User>`.

**Abgrenzung:** Kein [[#Nullable]].

**Im Code:** `TypeNameResolver.Resolve`, `TypeFileGenerator.GetFileNameFromType`.

## Generator

**Kurz:** Die Bibliothek `ATK.TypeForge`, die aus C#-Typen TypeScript-Code erzeugt.

**Details:** Einstiegspunkt ist `Generator.TypeScript` oder `Generator.Php`. Von dort führt der Weg über einen [[#Generierungsmodus]] zu den Typ-Metadaten, dem gerenderten Text und schließlich zu den Dateien. Der Name ist sprachneutral gewählt, damit später weitere Ziel- und Quellsprachen ergänzt werden können.

**Abgrenzung:** Kein Werkzeug für Laufzeit-Konvertierung von Daten.

**Im Code:** `Generator`, `IGenerator`, `TypeScriptGenerator`, `PhpGenerator`, `ILanguageRenderer`, `TypeScriptRenderer`, `PhpRenderer`.

## Generierungsmodus

**Kurz:** Die Art, wie die Ausgabe auf Dateien verteilt wird.

**Details:** Es gibt zwei Modi: [[#SeparatedFiles]] erzeugt eine Datei je Typ mit [[#Folder-Export]], [[#OneFile]] erzeugt eine einzige Datei mit allen Typen.

**Abgrenzung:** Kein Format der Typen; die Typen sind in beiden Modi gleich.

**Im Code:** `IGenerator.OneFile`, `IGenerator.SeparatedFiles`.

## Interface

**Kurz:** Eine C#-Schnittstelle, die als TypeScript-Interface erzeugt wird.

**Details:** Interfaces werden wie Klassen behandelt, aber als `export interface` ausgegeben. Sie können von anderen Interfaces erben.

**Abgrenzung:** Nicht zu verwechseln mit dem [[#Command-Interface]].

**Im Code:** `GeneratorTypeKind.Interface`, `InterfaceGeneratorType`.

## Namenskollision

**Kurz:** Zwei Typen mit gleichem Namen aus verschiedenen Namensräumen.

**Details:** Im Modus [[#SeparatedFiles]] erhalten Kollisionen einen Zähler als Suffix, zum Beispiel `UserRoles_1`. Der Export in der `api.ts` verwendet dann einen Alias, damit der ursprüngliche Name erhalten bleibt.

**Abgrenzung:** Keine Umbenennung der C#-Typen.

**Im Code:** `SeparatedFilesGeneratorWithRenderedTypes.PreventNameCollision`.

## Nullable

**Kurz:** Ein C#-Typ, der `null` annehmen kann, zum Beispiel `int?`.

**Details:** Der Generator entfernt die Nullable-Hülle und erzeugt den Basistyp. In der TypeScript-Ausgabe entsteht kein `| null`.

**Abgrenzung:** Kein optionales Feld; optionale Felder entstehen nur bei Command-Eigenschaften.

**Im Code:** `TypeNameResolver.Resolve`, `TypeDependencyResolver.GetDependencies`.

## OneFile

**Kurz:** Ein [[#Generierungsmodus]], bei dem alle Typen in einer Datei stehen.

**Details:** Die Ausgabe enthält Warnhinweis, [[#Command-Interface]], alle [[#Enum|Enums]], alle [[#Command|Commands]] und alle übrigen Typen in dieser Reihenfolge. Es gibt keine Importe.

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

**Abgrenzung:** Kein [[#Command-Interface]] in TypeScript.

**Im Code:** `SetInterfaceFilter`, `AddRangeOfCommandTypesToGenerate`.

## SeparatedFiles

**Kurz:** Ein [[#Generierungsmodus]], bei dem jeder Typ in einer eigenen Datei steht.

**Details:** Die Dateien liegen in Ordnern, die dem C#-Namensraum entsprechen. Jeder Ordner erhält eine `api.ts`, der [[#Zielordner]] eine `index.ts`. Jede Datei beginnt mit einem Warnhinweis und enthält die nötigen Importe.

**Abgrenzung:** Kein [[#OneFile]].

**Im Code:** `SeparatedFilesGenerator`, `SeparatedFilesGeneratorWithMetaData`, `SeparatedFilesGeneratorWithRenderedTypes`.

## T4-Template

**Kurz:** Eine Textvorlage, die den TypeScript-Code erzeugt.

**Details:** Die Vorlagen liegen je Sprache getrennt, zum Beispiel unter `Templates/TypeScript/SeparatedFiles/` und `Templates/Php/SeparatedFiles/`. Sie werden zur Entwicklungszeit in C#-Klassen umgewandelt und zur Laufzeit mit den [[#Typ-Metadaten]] gefüllt.

**Abgrenzung:** Keine Laufzeit-Vorlage aus Dateien.

**Im Code:** `Templates/TypeScript/SeparatedFiles/**/*.tt`, `Templates/Php/SeparatedFiles/**/*.tt`.

## Typ-Abhängigkeit

**Kurz:** Ein Typ, auf den ein anderer Typ verweist.

**Details:** Der Generator löst Abhängigkeiten rekursiv über Eigenschaften, Basisklassen und Interfaces auf. Einfache Werttypen, `Guid`, `DateTime` und Sammlungen gelten nicht als Abhängigkeit. Im Modus [[#SeparatedFiles]] entstehen daraus die Importe.

**Abgrenzung:** Keine Abhängigkeit über Methoden; Methoden werden standardmäßig nicht aufgelöst.

**Im Code:** `TypeDependencyResolver`, `TypeDependencyResolverOptions`.

## Typ-Metadaten

**Kurz:** Die Beschreibung eines C#-Typs für die Vorlagen.

**Details:** Die Metadaten enthalten Name, Art, Mitglieder, Basisklasse, Interfaces, Dokumentation und den Namen für die JSON-Deserialisierung. Sie werden einmal je Typ erzeugt und dedupliziert.

**Abgrenzung:** Kein fertiger TypeScript-Code.

**Im Code:** `GeneratorType`, `GeneratorMember`, `MetadataHelper`.

## Zielordner

**Kurz:** Der Ordner, in den die generierten Dateien geschrieben werden.

**Details:** Der Zielordner wird beim Erzeugen der Dateien angegeben. Im Modus [[#SeparatedFiles]] kann er vor dem Schreiben geleert werden. Im Modus [[#OneFile]] wird nur geschrieben, wenn der Ordner existiert.

**Abgrenzung:** Kein Quellordner.

**Im Code:** `BuildedSeparatedFiles.Save`, `OneFileGeneratorWithMetaData.Save`.
