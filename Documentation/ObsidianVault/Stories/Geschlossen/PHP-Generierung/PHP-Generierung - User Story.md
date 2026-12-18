---
tags:
  - convert/to/PHP
  - user-story
  - status/geschlossen
  - stand/2026-12-18
stand: 2026-12-18
gehoert-zu: "[[User Stories]]"
workflow: "[[Workflow PHP-Generierung]]"
---

> 📖 **Begriffe:** Alle Fachbegriffe sind im
> [[Glossar - Ubiquitous Language|Glossar – Ubiquitous Language]] erklärt.

## 1. Die User Story

Als Entwicklerin eines Backends möchte ich PHP-Typen aus meinen C#-Typen erzeugen lassen, damit ein PHP-Frontend oder ein PHP-Dienst dieselbe Typstruktur wie das Backend verwendet und keine Typen von Hand gepflegt werden müssen.

## 2. Worum geht es?

Die Bibliothek `ATK.TypeForge` liest C#-Typen über [[Glossar - Ubiquitous Language#Reflection|Reflection]] aus und erzeugt daraus PHP-Code. PHP ist die zweite Zielsprache neben TypeScript. Die Pipeline aus Typauswahl, [[Glossar - Ubiquitous Language#Typ-Abhängigkeit|Typ-Abhängigkeit]], [[Glossar - Ubiquitous Language#Typ-Metadaten|Typ-Metadaten]] und Dateierzeugung bleibt unverändert; sprachspezifisch sind nur der Renderer und das Typ-Mapping.

Voraussetzung ist PHP 8.4 oder neuer, weil Interfaces ihre typisierten Eigenschaften über Property Hooks deklarieren (`public int $id { get; set; }`).

Der Aufrufer wählt einen [[Glossar - Ubiquitous Language#Generierungsmodus|Generierungsmodus]], übergibt die [[Glossar - Ubiquitous Language#Request Command|Request Command]] und optional weitere Typen wie [[Glossar - Ubiquitous Language#DTO|DTO]], und erhält fertige PHP-Dateien für den [[Glossar - Ubiquitous Language#Zielordner|Zielordner]].

In PHP übernimmt der [[Glossar - Ubiquitous Language#Folder-Export|Folder-Export]] das Nachladen der Typen: `index.php` je Ordner mit `require_once`, im Zielordner `autoload.php`. Bei PSR-4-Autoload über Composer sind diese Dateien nicht nötig, aber unschädlich.

Der C#-Namensraum wird 1:1 übernommen, nur der Punkt wird zum Backslash: `ATK.TypeForge.Sample.Contracts` wird zu `ATK\TypeForge\Sample\Contracts`. Eine Umwandlung in PascalCase je Segment findet nicht statt; die Ordnerstruktur entspricht der Schreibweise des Namensraums.

Jeder Command enthält das Feld `$type` mit dem Typnamen für die JSON-Deserialisierung in C#, zum Beispiel `ATK.TypeForge.Sample.Contracts.ChangeUserRoleRequestCommand, ATK.TypeForge.Sample`. Der Command implementiert `\JsonSerializable`; `jsonSerialize()` gibt `$type` als erstes Feld zurück, gefolgt von den übrigen Eigenschaften. So kann der C#-ModelBinder das Command bei der Kommunikation wieder deserialisieren, auch wenn das JSON von PHP kommt.

## 3. Ablauf

1. Der Aufrufer erstellt den Generator und wählt die Zielsprache: `new Generator().Php`.
2. Der Aufrufer wählt den Modus: [[Glossar - Ubiquitous Language#SeparatedFiles|SeparatedFiles]] oder [[Glossar - Ubiquitous Language#OneFile|OneFile]].
3. Der Aufrufer setzt den Namen des [[Glossar - Ubiquitous Language#Command-Interface|Command-Interface]], das Filter-Interface für Request Commands und den Rückgabetyp der Commands.
4. Der Aufrufer übergibt die Command-Typen und optional weitere Typen.
5. Der Generator löst alle Abhängigkeiten rekursiv auf und ergänzt sie.
6. Der Generator erzeugt die Typ-Metadaten und entfernt Dubletten.
7. Der Generator rendert den PHP-Code über den PHP-Renderer.
8. Der Aufrufer schreibt die Dateien in den Zielordner.

## 4. Akzeptanzkriterien

| Nr. | Kriterium |
|---|---|
| AK-1 | Der Einstieg erfolgt über `new Generator().Php`. |
| AK-2 | Der Aufrufer wählt den Modus über `OneFile()` oder `SeparatedFiles()`. |
| AK-3 | Nur nicht abstrakte Klassen, die das Filter-Interface implementieren, werden als [[Glossar - Ubiquitous Language#Command|Command]] erkannt. |
| AK-4 | Der Name des Command-Interface ist über `SetRequestCommandInterfaceNameForGeneratedCommands` setzbar; ohne Angabe lautet er `ICommand`. |
| AK-5 | Das Command-Interface wird als `interface ICommand` mit dem PHPDoc `@template T` erzeugt. |
| AK-6 | Jeder Command wird als `class` mit `implements ICommand, \JsonSerializable` erzeugt; der Rückgabetyp steht im PHPDoc `@implements ICommand<bool>`. |
| AK-7 | Command-Eigenschaften sind `public` und nullable mit `= null`, zum Beispiel `public ?string $userId = null;`. |
| AK-8 | Jede Datei beginnt mit `<?php`, danach `declare(strict_types=1);` und dem Warnhinweis. |
| AK-9 | Alle von Commands und weiteren Typen erreichbaren Abhängigkeiten werden automatisch ergänzt. |
| AK-10 | Einfache Werttypen, `Guid`, `DateTime`, `Nullable` und Sammlungen gelten nicht als Abhängigkeit. |
| AK-11 | [[Glossar - Ubiquitous Language#Nullable|Nullable]] Typen werden als `?T` erzeugt, zum Beispiel wird `int?` zu `?int`. |
| AK-12 | Zahlen werden zu `int` oder `float`, Zeichenketten, `char`, `Guid` und `DateTime` zu `string`, `bool` zu `bool`, `object` zu `mixed`. |
| AK-13 | `IEnumerable<T>` und `List<T>` werden zu `array` mit dem PHPDoc `@var T[]`. |
| AK-14 | `Dictionary<K,V>` wird zu `array` mit dem PHPDoc `@var array<K, V>`. |
| AK-15 | [[Glossar - Ubiquitous Language#Generischer Typ|Generischer Typ]] behalten ihre Typparameter im PHPDoc `@template`, zum Beispiel `@template T` und `@var T[]`. |
| AK-16 | [[Glossar - Ubiquitous Language#Enum|Enum]] werden als Enum mit `int` als zugrunde liegendem Typ und `case`-Einträgen erzeugt, zum Beispiel `enum UserRole: int`. |
| AK-17 | Klassen und [[Glossar - Ubiquitous Language#Interface|Interface]] werden als `class` oder `interface` mit typisierten Eigenschaften erzeugt; Interface-Eigenschaften nutzen Property Hooks (PHP 8.4). |
| AK-18 | Vererbung wird als `extends` abgebildet, Interfaces werden als `implements` angehängt. |
| AK-19 | XML-Dokumentation der C#-Typen wird als PHPDoc-Kommentar über den Typ übernommen. |
| AK-20 | Im Modus OneFile enthält eine Datei Warnhinweis, Command-Interface, Enums, Commands und übrige Typen in dieser Reihenfolge; alle Typen nutzen den globalen Namensraum. |
| AK-21 | Im Modus SeparatedFiles erhält jeder Typ eine eigene Datei mit der Endung `.php` im Ordner seines Namensraums; der C#-Namensraum wird 1:1 mit Backslash übernommen, zum Beispiel `ATK\TypeForge\Sample\Contracts`. |
| AK-22 | Im Modus SeparatedFiles erhält jeder Ordner eine `index.php` mit `require_once` für alle Typen des Ordners (Basisklassen und Interfaces zuerst) und der Zielordner eine `autoload.php` als [[Glossar - Ubiquitous Language#Folder-Export|Folder-Export]]. |
| AK-23 | Im Modus SeparatedFiles enthält jede Datei die nötigen `use`-Importe (nur für Typen aus anderen Namensräumen) und den Warnhinweis. |
| AK-24 | Bei [[Glossar - Ubiquitous Language#Namenskollision|Namenskollision]] erhält der zweite Typ einen Zähler als Suffix, zum Beispiel `UserRoles_1`, und die `index.php` exportiert ihn unter dem ursprünglichen Namen. |
| AK-25 | Im Modus SeparatedFiles kann der Zielordner vor dem Schreiben geleert werden. |
| AK-26 | Jede generierte Datei enthält den Hinweis `Auto-generated from C# code`. |
| AK-27 | Jeder Command enthält die Eigenschaft `public string $type = "<Namensraum>.<Typ>, <Assembly>";`, damit das Command bei der Kommunikation wieder in C# deserialisiert werden kann. |
| AK-28 | Jeder Command implementiert `\JsonSerializable`; `jsonSerialize()` gibt `$type` als erstes Feld zurück, gefolgt von den übrigen Eigenschaften. |
| AK-29 | `$type` ist das erste Feld im JSON, weil der ModelBinder den Typnamen zuerst liest. |

## 5. Nicht-Ziele

- Keine Laufzeit-Konvertierung von Daten zwischen C# und PHP.
- Keine Analyse von C#-Quelltext; die Typen müssen geladen sein.
- Keine Auflösung von Methoden als Abhängigkeit; Methoden sind standardmäßig aus.
- Keine Erzeugung von Konstruktoren mit Promotion; Eigenschaften werden direkt deklariert.
- Keine Umbenennung der C#-Typen.
- Keine Formatierung oder Prüfung des erzeugten PHP-Codes mit PHPStan, Psalm oder PHP-CS-Fixer.
- Keine Erzeugung von Composer-Konfiguration (`composer.json`) für den Konsumenten.

## 6. Offene Punkte

- Im Modus OneFile können Typen aus verschiedenen Namensräumen denselben Namen haben; PHP kennt nur einen Namensraum je Datei. Eine Lösung (bracketed namespaces oder Suffix) steht aus.
- Bei [[Glossar - Ubiquitous Language#Namenskollision|Namenskollision]] wird nur die Datei umbenannt, nicht der Klassenname; `use`-Importe mit Alias sind noch nicht umgesetzt.
