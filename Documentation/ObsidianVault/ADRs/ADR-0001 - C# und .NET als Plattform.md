---
tags:
  - adr
  - adr/0001
  - stand/2026-12-17
stand: 2026-12-17
status: akzeptiert
---

> 📖 **Begriffe:** Alle Fachbegriffe sind im
> [[Glossar - Ubiquitous Language|Glossar – Ubiquitous Language]] erklärt.

## 1. Kontext

Die Bibliothek liest C#-Typen aus und erzeugt daraus Code für andere Sprachen. Die Typen liegen als kompilierte .NET-Assemblies vor, nicht als Quelltext. Damit stellt sich die Frage, auf welcher Plattform die Bibliothek läuft und wie sie an die Typinformationen kommt.

## 2. Entscheidung

Die Bibliothek wird in C# geschrieben und läuft auf .NET 10. Die Typinformationen werden über [[Glossar - Ubiquitous Language#Reflection|Reflection]] aus geladenen Assemblies gelesen. Es gibt keine Quelltextanalyse.

## 3. Begründung

- Reflection liefert Eigenschaften, Basisklassen, Interfaces und Attribute ohne Parser und ohne Kompilierung.
- Die XML-Dokumentation der C#-Typen liegt neben der Assembly und kann mitgelesen werden.
- .NET 10 ist die aktuelle Laufzeit; die Bibliothek wird als NuGet-Paket verteilt und im Backend-Prozess oder in einem Build-Schritt aufgerufen.
- Der Generator läuft dort, wo die Typen schon geladen sind; es ist kein zusätzlicher Build-Schritt für die Typanalyse nötig.

## 4. Konsequenzen

- Die C#-Typen müssen geladen sein; eine Analyse von Quelltext ohne Assembly ist nicht möglich.
- Die Bibliothek ist an .NET gebunden und nicht für andere Laufzeiten verwendbar.
- Reflection ist langsamer als Quelltextanalyse, spielt aber bei der einmaligen Generierung keine Rolle.
- Neue Zielsprachen ändern nichts an der Plattform; sie betreffen nur das Rendern.

## 5. Alternativen

| Alternative | Warum nicht |
|---|---|
| Quelltextanalyse mit Roslyn | Aufwendiger, braucht Quelltext statt Assembly, doppelte Typauflösung |
| Eigener C#-Parser | Zu viel Aufwand, deckt die Sprache nicht vollständig ab |
| Laufzeit-Konvertierung von Daten | Anderes Ziel; der Generator erzeugt Typen, keine Daten |

## 6. Verweise

- [[TypeScript-Generierung - User Story]]
- [[PHP-Generierung - User Story]]
- [[ADR-0002 - Mehrsprachigkeit durch Renderer]]
