---
tags:
  - adr
  - adr/0002
  - stand/2026-12-18
stand: 2026-12-18
status: akzeptiert
---

> 📖 **Begriffe:** Alle Fachbegriffe sind im
> [[Glossar - Ubiquitous Language|Glossar – Ubiquitous Language]] erklärt.

## 1. Kontext

Das Ziel der Bibliothek ist, aus C#-Typen in mehrere Zielsprachen zu generieren. Umgesetzt sind TypeScript und PHP. Die Pipeline aus Typauswahl, [[Glossar - Ubiquitous Language#Typ-Abhängigkeit|Typ-Abhängigkeit]], [[Glossar - Ubiquitous Language#Typ-Metadaten|Typ-Metadaten]] und Dateierzeugung ist sprachneutral; sprachspezifisch sind Syntax, Dateinamen und Typ-Mapping.

## 2. Entscheidung

Die Pipeline bleibt sprachneutral. Alles Sprachspezifische steckt hinter zwei Schnittstellen:

- `ILanguageRenderer` kapselt Dateiendung, Dateikodierung, Dateinamen für [[Glossar - Ubiquitous Language#Folder-Export|Folder-Export]] und Index, das Typ-Mapping und das Rendern von Dateikopf, Warnung, Namensraum, [[Glossar - Ubiquitous Language#Command-Interface|Command-Interface]], [[Glossar - Ubiquitous Language#Enum|Enum]], [[Glossar - Ubiquitous Language#Command|Command]], Klasse, [[Glossar - Ubiquitous Language#Interface|Interface]], Importen, Folder-Export und Index.
- `ITypeNameResolver` ist die Strategie für das Typ-Mapping mit `Resolve` und `ResolveDocType`.

Der Einstieg ist `Generator.TypeScript` oder `Generator.Php` und liefert einen `IGenerator` mit `OneFile()` und `SeparatedFiles()`. Die Templates liegen je Sprache getrennt unter `Templates/<Sprache>/`.

## 3. Begründung

- Die Pipeline ist einmal geschrieben und wird von jeder Sprache genutzt; Fehler in der Abhängigkeitsauflösung wirken für alle Sprachen.
- Ein neuer Renderer ist eine neue Klasse plus Templates; die Pipeline bleibt unberührt.
- Tests der Pipeline gelten für alle Sprachen; nur die Renderer brauchen eigene Tests.
- Der Name `ATK.TypeForge` ist sprachneutral und passt zur Erweiterung.

## 4. Konsequenzen

- `MetadataHelper` und die Generator-Typen erhalten den `ITypeNameResolver` als Parameter und sind damit sprachneutral.
- `ImportDependency` und `BuildFiLeType` sind sprachneutral benannt.
- Ein neuer Sprachgenerator implementiert `IGenerator` und `ILanguageRenderer` und wird in `Generator` als Property ergänzt.
- Die TypeScript-Templates liegen unter `Templates/TypeScript/SeparatedFiles/`, die PHP-Templates unter `Templates/Php/SeparatedFiles/`.
- PHP ist als zweite Sprache umgesetzt; der Renderer schreibt Dateien ohne BOM und nutzt `<?php` mit `declare(strict_types=1);` als Dateikopf.

## 5. Alternativen

| Alternative | Warum nicht |
|---|---|
| TypeScript fest verdrahtet lassen | Jede neue Sprache würde die Pipeline duplizieren |
| Ein Renderer mit `switch` über die Sprache | Unübersichtlich, jede Sprache kennt alle anderen |
| Templates ohne Renderer-Abstraktion | Dateinamen und Typ-Mapping blieben sprachspezifisch im Code |

## 6. Verweise

- [[ADR-0001 - C# und .NET als Plattform]]
- [[ADR-0003 - Dokumentation im Obsidian-Vault]]
- [[ADR-0004 - Agent Skills im Repository]]
