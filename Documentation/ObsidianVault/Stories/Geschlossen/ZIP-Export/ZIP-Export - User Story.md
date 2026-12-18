---
tags:
  - convert/to/ZIP
  - user-story
  - status/geschlossen
  - stand/2026-12-18
stand: 2026-12-18
gehoert-zu: "[[User Stories]]"
workflow: "[[Workflow ZIP-Export]]"
---

> 📖 **Begriffe:** Alle Fachbegriffe sind im
> [[Glossar - Ubiquitous Language|Glossar – Ubiquitous Language]] erklärt.

## 1. Die User Story

Als Entwicklerin eines Backends möchte ich die generierten Typdateien als ZIP-Datei erhalten, damit ich sie ohne Zwischenschritt über das Dateisystem weitergeben, archivieren oder in ein anderes Projekt laden kann.

## 2. Worum geht es?

Die Bibliothek `ATK.TypeForge` erzeugt die Typdateien im Speicher. Bisher werden sie über `Save` in den [[Glossar - Ubiquitous Language#Zielordner|Zielordner]] geschrieben. Zusätzlich soll der Aufrufer das Ergebnis als ZIP-Datei erhalten können, ohne die Dateien vorher auf die Festplatte zu schreiben.

Der Ablauf ist fließend: Der Aufrufer erzeugt die Dateien wie gewohnt, ruft `ToZip()` auf und erhält ein `BuildedZipFile`. Dieses kann er als Byte-Array abrufen, in einen Stream schreiben oder als ZIP-Datei speichern. Die Einträge im ZIP tragen relative Pfade ohne den Zielordner als Präfix, damit das Archiv direkt in einen Ordner entpackt werden kann.

## 3. Ablauf

1. Der Aufrufer erzeugt die Dateien wie gewohnt über `Build` (Modus [[Glossar - Ubiquitous Language#SeparatedFiles|SeparatedFiles]]) oder `GenerateString` (Modus [[Glossar - Ubiquitous Language#OneFile|OneFile]]).
2. Der Aufrufer ruft `ToZip()` auf.
3. Der Aufrufer erhält ein `BuildedZipFile` mit den Einträgen und deren Inhalt.
4. Der Aufrufer ruft `ToArray()` ab, schreibt in einen Stream oder speichert mit `Save(pfad)` als ZIP-Datei.

## 4. Akzeptanzkriterien

| Nr. | Kriterium |
|---|---|
| AK-1 | Im Modus [[Glossar - Ubiquitous Language#SeparatedFiles|SeparatedFiles]] liefert `BuildedSeparatedFiles.ToZip()` ein `BuildedZipFile` mit allen generierten Dateien. |
| AK-2 | Im Modus [[Glossar - Ubiquitous Language#OneFile|OneFile]] liefert `IOneFileGeneratorWithMetaData.ToZip(dateiname)` ein `BuildedZipFile` mit genau einer Datei unter dem angegebenen Namen. |
| AK-3 | Die Einträge im ZIP tragen relative Pfade mit `/` als Trennzeichen, ohne den Zielordner als Präfix, zum Beispiel `ATK/TypeForge/Tests/UserRoles.ts`. |
| AK-4 | `BuildedZipFile.EntryNames` liefert die Namen aller Einträge. |
| AK-5 | `BuildedZipFile.ToArray()` liefert das ZIP als Byte-Array. |
| AK-6 | `BuildedZipFile.Save(pfad)` schreibt die ZIP-Datei und legt fehlende Ordner an. |
| AK-7 | `BuildedZipFile.Save(stream)` schreibt das ZIP in einen Stream. |
| AK-8 | Die Dateien im ZIP werden mit der Kodierung des Renderers geschrieben (TypeScript mit BOM, PHP ohne BOM). |
| AK-9 | Der Inhalt der Einträge entspricht dem Inhalt, den `Save` in den Zielordner schreiben würde. |
| AK-10 | Der ZIP-Export funktioniert für TypeScript und PHP. |
| AK-11 | Der ZIP-Export benötigt keinen Schreibzugriff auf den Zielordner. |

## 5. Nicht-Ziele

- Keine Verschlüsselung oder Signatur des ZIP-Archivs.
- Keine Komprimierungsstufe als Konfiguration; es wird `CompressionLevel.Optimal` verwendet.
- Keine Erzeugung eines ZIP-Streams über mehrere Sprachen oder mehrere Läufe hinweg.
- Keine Änderung an `Save`; der ZIP-Export ist ein zusätzlicher Weg.

## 6. Offene Punkte

- Keine offenen Punkte.
