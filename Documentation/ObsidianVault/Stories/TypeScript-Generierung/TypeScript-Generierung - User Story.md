---
tags:
  - convert/to/TypeScript
  - user-story
  - stand/2026-12-17
stand: 2026-12-17
gehoert-zu: "[[User Stories]]"
workflow: "[[Workflow TypeScript-Generierung]]"
---

> 📖 **Begriffe:** Alle Fachbegriffe sind im
> [[Glossar - Ubiquitous Language|Glossar – Ubiquitous Language]] erklärt.

## 1. Die User Story

Als Entwicklerin eines Backends möchte ich TypeScript-Typen aus meinen C#-Typen erzeugen lassen, damit das Frontend immer dieselbe Typstruktur wie das Backend verwendet und keine Typen von Hand gepflegt werden müssen.

## 2. Worum geht es?

Die Bibliothek `ATK.TypeForge` liest C#-Typen über [[Glossar - Ubiquitous Language#Reflection|Reflection]] aus und erzeugt daraus TypeScript-Code. Der Aufrufer wählt einen [[Glossar - Ubiquitous Language#Generierungsmodus|Generierungsmodus]], übergibt die [[Glossar - Ubiquitous Language#Request Command|Request Command]] und optional weitere Typen wie [[Glossar - Ubiquitous Language#DTO|DTO]], und erhält fertige Dateien für den [[Glossar - Ubiquitous Language#Zielordner|Zielordner]].

Der Ablauf ist immer gleich: Typen auswählen, [[Glossar - Ubiquitous Language#Typ-Abhängigkeit|Typ-Abhängigkeit]] auflösen, [[Glossar - Ubiquitous Language#Typ-Metadaten|Typ-Metadaten]] erzeugen, TypeScript rendern und Dateien schreiben. Der Unterschied zwischen den Modi liegt nur darin, wie die Ausgabe auf Dateien verteilt wird.

## 3. Ablauf

1. Der Aufrufer erstellt den Generator und wählt den Modus: [[Glossar - Ubiquitous Language#SeparatedFiles|SeparatedFiles]] oder [[Glossar - Ubiquitous Language#OneFile|OneFile]].
2. Der Aufrufer setzt den Namen des [[Glossar - Ubiquitous Language#Command-Interface|Command-Interface]], das Filter-Interface für Request Commands und den Rückgabetyp der Commands.
3. Der Aufrufer übergibt die Command-Typen und optional weitere Typen.
4. Der Generator löst alle Abhängigkeiten rekursiv auf und ergänzt sie.
5. Der Generator erzeugt die Typ-Metadaten und entfernt Dubletten.
6. Der Generator rendert den TypeScript-Code über die [[Glossar - Ubiquitous Language#T4-Template|T4-Template]].
7. Der Aufrufer schreibt die Dateien in den Zielordner.

## 4. Akzeptanzkriterien

| Nr. | Kriterium |
|---|---|
| AK-1 | Der Einstieg erfolgt über `new Generator().TypeScript()`. |
| AK-2 | Der Aufrufer wählt den Modus über `OneFile()` oder `SeparatedFiles()`. |
| AK-3 | Nur nicht abstrakte Klassen, die das Filter-Interface implementieren, werden als [[Glossar - Ubiquitous Language#Command|Command]] erkannt. |
| AK-4 | Der Name des Command-Interface ist über `SetRequestCommandInterfaceNameForGeneratedCommands` setzbar; ohne Angabe lautet er `ICommand`. |
| AK-5 | Das Command-Interface wird als `export interface ICommand<T>{ _?: T}` erzeugt. |
| AK-6 | Jeder Command wird als `export class` mit dem Rückgabetyp aus dem Command-Interface erzeugt, zum Beispiel `export class ChangeUserRoleRequestCommand implements ICommand<boolean>`. |
| AK-7 | Command-Eigenschaften werden mit kleinem Anfangsbuchstaben und optional erzeugt, zum Beispiel `public userId?: string;`. |
| AK-8 | Jeder Command enthält die Zeile `private readonly $type? = "<Namensraum>.<Typ>, <Assembly>";`. |
| AK-9 | Alle von Commands und weiteren Typen erreichbaren Abhängigkeiten werden automatisch ergänzt. |
| AK-10 | Einfache Werttypen, `Guid`, `DateTime`, `Nullable` und Sammlungen gelten nicht als Abhängigkeit. |
| AK-11 | [[Glossar - Ubiquitous Language#Nullable|Nullable]] Typen werden ohne `null` erzeugt, zum Beispiel wird `int?` zu `number`. |
| AK-12 | Zahlen werden zu `number`, Zeichenketten, `char`, `Guid` und `DateTime` zu `string`, `bool` zu `boolean`, `object` zu `any`. |
| AK-13 | `IEnumerable<T>` und `List<T>` werden zu `T[]`. |
| AK-14 | [[Glossar - Ubiquitous Language#Generischer Typ|Generischer Typ]] behalten ihre Typparameter, zum Beispiel `PaginationResponse<User>`. |
| AK-15 | [[Glossar - Ubiquitous Language#Enum|Enum]] werden als `export enum` mit Namen und numerischem Wert erzeugt. |
| AK-16 | Klassen und [[Glossar - Ubiquitous Language#Interface|Interface]] werden als `export interface` mit ihren Eigenschaften erzeugt. |
| AK-17 | Vererbung wird als `extends` abgebildet, Interfaces werden als `extends` angehängt. |
| AK-18 | XML-Dokumentation der C#-Typen wird als Kommentar über den Typ übernommen. |
| AK-19 | Im Modus OneFile enthält eine Datei Warnhinweis, Command-Interface, Enums, Commands und übrige Typen in dieser Reihenfolge. |
| AK-20 | Im Modus SeparatedFiles erhält jeder Typ eine eigene Datei im Ordner seines Namensraums. |
| AK-21 | Im Modus SeparatedFiles erhält jeder Ordner eine `api.ts` und der Zielordner eine `index.ts` als [[Glossar - Ubiquitous Language#Barrel-Export|Barrel-Export]]. |
| AK-22 | Im Modus SeparatedFiles enthält jede Datei die nötigen Importe und den Warnhinweis. |
| AK-23 | Bei [[Glossar - Ubiquitous Language#Namenskollision|Namenskollision]] erhält der zweite Typ einen Zähler als Suffix, zum Beispiel `UserRoles_1`, und die `api.ts` exportiert ihn unter dem ursprünglichen Namen. |
| AK-24 | Im Modus SeparatedFiles kann der Zielordner vor dem Schreiben geleert werden. |
| AK-25 | Jede generierte Datei beginnt mit dem Hinweis `Auto-generated from C# code`. |

## 5. Nicht-Ziele

- Keine Laufzeit-Konvertierung von Daten zwischen C# und TypeScript.
- Keine Analyse von C#-Quelltext; die Typen müssen geladen sein.
- Keine Auflösung von Methoden als Abhängigkeit; Methoden sind standardmäßig aus.
- Keine Erzeugung von `| null` für Nullable Typen.
- Keine Umbenennung der C#-Typen.
- Keine Formatierung oder Prüfung des erzeugten TypeScript-Codes.

## 6. Offene Punkte

- Die Dokumentation nennt `Dictionary<K, V>` als Zuordnung; im Code ist keine eigene Zuordnung sichtbar.
- Die Dokumentation nennt `DateOnly` als `string`; im Code ist `DateOnly` nicht in der Liste der Zeichenketten-Typen.
- Die Dokumentation nennt `Record` und `Struct` als Typarten; im Code gibt es nur `Interface`, `Enum`, `Class` und `CommandClass`.
- Die Dokumentation beschreibt `GenerateTypeScript()` und `Build()`; im Code heißen die Schritte `GenerateString()` beziehungsweise `Generate(...)` und `Build(...)`.
- Die Dokumentation beschreibt `Save()` für OneFile; im Code erwartet `Save` einen Ordner und einen Dateinamen.
- Die Dokumentation beschreibt `SetReturnTypeOfCommands` mit Standard `Response` und `ApiResponse`; im Code gibt es keinen Standardwert.
- Die Dokumentation beschreibt `AddRangeOfCommandTypesToGenerate` als Umwandlung in TypeScript-Interfaces; im Code entstehen Klassen.
- Die Dokumentation beschreibt `Dictionary<K, V>` als `{ [key: K]: V }`; im Code ist das nicht umgesetzt.
- Der Test `SomeSameClassNamesWithDifferentNamespaces.Generation__Works` schlägt fehl: er erwartet 9 Dateien, erzeugt werden weniger.
