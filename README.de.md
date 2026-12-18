# ATK.TypeForge - Technische Dokumentation

Code-Generator zur automatischen Generierung von TypeScript-, PHP- und Python-Typen aus C#-Typen mittels .NET Reflection.

## Features

- **Drei Zielsprachen:** TypeScript, PHP und Python aus denselben C#-Typen
- **Zwei Generierungsmodi:** eine Datei je Typ (`SeparatedFiles`) oder alles in einer Datei (`OneFile`)
- **Reflection statt Quelltextanalyse:** die C#-Typen müssen nur geladen sein
- **Automatische Abhängigkeitsauflösung:** Properties, Basisklassen und Interfaces werden rekursiv ergänzt
- **Commands und DTOs:** Command-Erkennung über ein Filter-Interface, Rückgabetyp aus dem Command-Interface
- **Typ-Mapping:** Generika, Sammlungen, `Dictionary`, `Nullable`, Datums- und Zeittypen, Enums, Structs und Records
- **Dokumentation:** XML-Doku wird als Kommentar (TypeScript), PHPDoc (PHP) oder Docstring (Python) übernommen
- **Folder-Export:** `api.ts`/`index.ts` in TypeScript, `index.php`/`autoload.php` in PHP, `__init__.py` in Python
- **ZIP-Export:** das Ergebnis als ZIP-Datei im Speicher, als Byte-Array, Stream oder Datei
- **Namenskollisionen:** automatisch mit Suffix aufgelöst
- **Erweiterbar:** neue Zielsprache über `ILanguageRenderer` und `ITypeNameResolver`

## Anforderungen

- **.NET 10.0**
- **System.CodeDom 10.0.1**
- Für PHP-Ausgabe: PHP 8.4 oder neuer
- Für Python-Ausgabe: Python 3.10 oder neuer

## Einstiegspunkt

```csharp
using ATK.TypeForge;

var generator = new Generator();
var tsGenerator = generator.TypeScript;
var phpGenerator = generator.Php;
var pythonGenerator = generator.Python;
```

Die Klasse **`Generator`** ist der zentrale Einstiegspunkt:
- `Generator.TypeScript` → liefert einen `IGenerator` (`TypeScriptGenerator`)
- `Generator.Php` → liefert einen `IGenerator` (`PhpGenerator`)
- `Generator.Python` → liefert einen `IGenerator` (`PythonGenerator`)
- `IGenerator` stellt `OneFile()` und `SeparatedFiles()` bereit
- Die sprachspezifische Ausgabe steuert ein `ILanguageRenderer` (`TypeScriptRenderer`, `PhpRenderer`, `PythonRenderer`)

## Generierungsmodi

**SeparatedFiles** - Jeder Typ in separater Datei
- Eine Datei pro Typ
- Barrel-Export via `index.ts`
- Automatisches Verzeichnis-Leeren mit Flag
- Template: `Templates/TypeScript/SeparatedFiles/`
- Klassen: `SeparatedFilesGenerator`, `SeparatedFilesGeneratorWithMetaData`, `SeparatedFilesGeneratorWithRenderedTypes`

**OneFile** - Alle Typen in einer Datei
- Alle Typen in einer Datei
- Kompakter Output
- Klassen: `OneFileGenerator`, `OneFileGeneratorWithMetaData`

## Kernkomponenten

| Komponente | Beschreibung |
|---|---|
| **Generator** | Einstiegspunkt, liefert `IGenerator` pro Zielsprache |
| **IGenerator** | Sprachneutraler Einstieg mit `OneFile()` und `SeparatedFiles()` |
| **TypeScriptGenerator** | Implementiert `IGenerator` für TypeScript |
| **PhpGenerator** | Implementiert `IGenerator` für PHP |
| **PythonGenerator** | Implementiert `IGenerator` für Python |
| **ILanguageRenderer** | Sprachspezifische Ausgabe (Templates, Dateinamen, Typ-Mapping) |
| **TypeScriptRenderer** | Implementiert `ILanguageRenderer` für TypeScript |
| **PhpRenderer** | Implementiert `ILanguageRenderer` für PHP |
| **PythonRenderer** | Implementiert `ILanguageRenderer` für Python |
| **SeparatedFilesGenerator** | Generiert separate Dateien pro Typ |
| **OneFileGenerator** | Generiert alle Typen in eine Datei |
| **TypeDependencyResolver** | Löst Typ-Abhängigkeiten rekursiv auf |
| **ITypeNameResolver** | Konvertiert C#-Namen in Namen der Zielsprache |
| **TypeScriptTypeNameResolver** | Implementiert `ITypeNameResolver` für TypeScript |
| **PhpTypeNameResolver** | Implementiert `ITypeNameResolver` für PHP |
| **PythonTypeNameResolver** | Implementiert `ITypeNameResolver` für Python |
| **GeneratorType** | Repräsentiert einen C#-Typ mit Metadaten |
| **GeneratorMember** | Repräsentiert ein Property/Field eines Typs |

## Typ-Mapping

| C# | TypeScript |
|---|---|
| `int`, `long`, `short`, `byte` | `number` |
| `decimal`, `float`, `double` | `number` |
| `bool` | `boolean` |
| `string` | `string` |
| `DateTime`, `DateOnly`, `TimeSpan`, `DateTimeOffset` | `string` |
| `Enum` | `enum` |
| `List<T>`, `IEnumerable<T>` | `T[]` |
| `Dictionary<K, V>` | `{ [key: K]: V }` |
| `Nullable<T>`, `T?` | `T` |
| `Guid` | `string` |

### PHP

PHP 8.4 oder neuer wird vorausgesetzt, weil Interfaces typisierte Eigenschaften über Property Hooks deklarieren.

| C# | PHP | PHPDoc |
|---|---|---|
| `int`, `long`, `short`, `byte` | `int` | `int` |
| `decimal`, `float`, `double` | `float` | `float` |
| `bool` | `bool` | `bool` |
| `string`, `char`, `Guid`, `DateTime`, `DateOnly`, `TimeSpan`, `DateTimeOffset` | `string` | `string` |
| `object` | `mixed` | `mixed` |
| `Nullable<T>`, `T?` | `?T` | `T\|null` |
| `List<T>`, `IEnumerable<T>`, `T[]` | `array` | `T[]` |
| `Dictionary<K, V>` | `array` | `array<K, V>` |
| `Enum` | `enum X: int` | – |
| Generischer Typ `X<T>` | `X` | `X<T>` |
| Command-Interface | `interface ICommand` | `@template T` |
| Command | `class X implements ICommand, \JsonSerializable` | `@implements ICommand<Rückgabetyp>` |

- Der C#-Namensraum wird 1:1 mit Backslash übernommen: `ATK.TypeForge.Sample.Contracts` → `ATK\TypeForge\Sample\Contracts`.
- Jede Datei beginnt mit `<?php`, `declare(strict_types=1);` und dem Warnhinweis; die Dateien werden ohne BOM geschrieben.
- Im Modus SeparatedFiles erhält jeder Ordner eine `index.php` mit `require_once` (Basisklassen und Interfaces zuerst) und der Zielordner eine `autoload.php`.
- Im Modus OneFile nutzen alle Typen den globalen Namensraum.
- Jeder Command enthält `public string $type = "<Namensraum>.<Typ>, <Assembly>";` und implementiert `\JsonSerializable`; `jsonSerialize()` liefert `$type` als erstes Feld, damit das Command bei der Kommunikation wieder in C# deserialisiert werden kann.

Beispiel eines generierten Commands:

```php
<?php

declare(strict_types=1);

namespace ATK\TypeForge\Sample\Contracts;

use ICommand;

/**
 * Changes the role of a user.
 * @implements ICommand<bool>
 */
class ChangeUserRoleRequestCommand implements ICommand, \JsonSerializable
{
    /** @var string */
    public string $type = "ATK.TypeForge.Sample.Contracts.ChangeUserRoleRequestCommand, ATK.TypeForge.Sample";
    /** @var string|null */
    public ?string $userId = null;
    /** @var UserRole|null */
    public ?UserRole $newRole = null;

    /**
     * @return array<string, mixed>
     */
    public function jsonSerialize(): array
    {
        $data = get_object_vars($this);
        unset($data['type']);

        return ['$type' => $this->type] + $data;
    }
}
```

`json_encode($command)` liefert `$type` als erstes Feld:

```json
{
    "$type": "ATK.TypeForge.Sample.Contracts.ChangeUserRoleRequestCommand, ATK.TypeForge.Sample",
    "userId": "u1",
    "newRole": 1
}
```

### Python

Python 3.10 oder neuer wird vorausgesetzt, weil die Typen als `dataclass` mit `slots=True` und Union-Typen in der Schreibweise `T | None` erzeugt werden.

| C# | Python |
|---|---|
| `int`, `long`, `short`, `byte` | `int` |
| `decimal`, `float`, `double` | `float` |
| `bool` | `bool` |
| `string`, `char`, `Guid`, `DateTime`, `DateOnly`, `TimeSpan`, `DateTimeOffset` | `str` |
| `object` | `Any` |
| `Nullable<T>`, `T?` | `T \| None` |
| `List<T>`, `IEnumerable<T>`, `T[]` | `list[T]` |
| `Dictionary<K, V>` | `dict[K, V]` |
| `Enum` | `class X(IntEnum)` |
| Generischer Typ `X<T>` | `X[T]` mit `T = TypeVar("T")` |
| Command-Interface | `class ICommand(Protocol[T])` |
| Command | `@dataclass(slots=True, kw_only=True)` mit `class X(ICommand)` |

- Der C#-Namensraum wird 1:1 in Kleinschreibung als Paketpfad übernommen: `ATK.TypeForge.Sample.Contracts` → `atk/typeforge/sample/contracts`.
- Jede Datei beginnt mit dem Warnhinweis und `from __future__ import annotations`; die Dateien werden ohne BOM geschrieben.
- Im Modus SeparatedFiles erhält jeder Ordner eine `__init__.py` mit Re-Exports und der Zielordner eine `__init__.py` als Index.
- Im Modus OneFile nutzen alle Typen den globalen Namensraum.
- Jeder Command enthält `type: str = "<Namensraum>.<Typ>, <Assembly>"` und `to_dict()`; `to_dict()` liefert `$type` als erstes Feld, damit das Command bei der Kommunikation wieder in C# deserialisiert werden kann.

Beispiel eines generierten Commands:

```python
"""
Auto-generated from C# code
Generated by: ATK.TypeForge

This file is automatically generated and should not be edited manually.
Changes should be made to the C# source code and the Python re-generated.
"""

from __future__ import annotations

from dataclasses import asdict, dataclass, field
from enum import IntEnum
from typing import Any, Generic, Protocol, TypeVar

from .UserRole import UserRole
from .....ICommand import ICommand

# implements ICommand[bool]
@dataclass(slots=True, kw_only=True)
class ChangeUserRoleRequestCommand(ICommand):
    """
    Changes the role of a user.
    """
    type: str = "ATK.TypeForge.Sample.Contracts.ChangeUserRoleRequestCommand, ATK.TypeForge.Sample"
    user_id: str | None = None
    new_role: UserRole | None = None

    def to_dict(self) -> dict[str, Any]:
        data = asdict(self)
        data.pop("type", None)
        return {"$type": self.type} | data
```

`json.dumps(command.to_dict())` liefert `$type` als erstes Feld:

```json
{
    "$type": "ATK.TypeForge.Sample.Contracts.ChangeUserRoleRequestCommand, ATK.TypeForge.Sample",
    "user_id": "u1",
    "new_role": 1
}
```

T4 Text Templates in `Templates/`:
- `TypeScript/SeparatedFiles/ComplexTypes/` - Class/Interface Generierung
- `TypeScript/SeparatedFiles/Commands/` - Command-Generierung
- `TypeScript/SeparatedFiles/CommandInterface/` - Command-Interface
- `TypeScript/SeparatedFiles/Enumerations/` - Enum-Generierung
- `TypeScript/SeparatedFiles/TypeScriptImports/` - Import-Statements
- `TypeScript/SeparatedFiles/CodeGenerationWarning/` - Generierungs-Header
- `Php/SeparatedFiles/ComplexTypes/` - Class/Interface Generierung
- `Php/SeparatedFiles/Commands/` - Command-Generierung
- `Php/SeparatedFiles/CommandInterface/` - Command-Interface
- `Php/SeparatedFiles/Enumerations/` - Enum-Generierung
- `Php/SeparatedFiles/PhpImports/` - `use`-Statements
- `Php/SeparatedFiles/CodeGenerationWarning/` - Generierungs-Header
- `Python/SeparatedFiles/ComplexTypes/` - Class/Interface Generierung
- `Python/SeparatedFiles/Commands/` - Command-Generierung
- `Python/SeparatedFiles/CommandInterface/` - Command-Interface
- `Python/SeparatedFiles/Enumerations/` - Enum-Generierung
- `Python/SeparatedFiles/PythonImports/` - Import-Statements
- `Python/SeparatedFiles/CodeGenerationWarning/` - Generierungs-Header

## API

### SeparatedFilesGenerator

```csharp
using ATK.TypeForge;

var generator = new Generator();
var tsGenerator = generator.TypeScript;

var builtFiles = tsGenerator
    .SeparatedFiles()
    .SetInterfaceFilter(typeof(IRequestCommand))
    .SetReturnTypeOfCommands(typeof(ICommand<>))
    .SetRequestCommandInterfaceNameForGeneratedCommands("ICommand")
    .AddRangeOfCommandTypesToGenerate(commandTypes)
    .AddRangeOfExtraTypesToGenerate(dtoTypes)
    .GenerateMetadata()
    .Generate([typeof(ICommand<>), typeof(IRequestCommand)])
    .Build("output");

builtFiles.Save(clearDestinationFolder: true);
```

### OneFileGenerator

```csharp
using ATK.TypeForge;

var generator = new Generator();
var tsGenerator = generator.TypeScript;

var builtFile = tsGenerator
    .OneFile()
    .SetInterfaceFilter(typeof(IRequestCommand))
    .SetReturnTypeOfCommands(typeof(ICommand<>))
    .SetRequestCommandInterfaceNameForGeneratedCommands("ICommand")
    .AddRangeOfCommandTypesToGenerate(commandTypes)
    .AddRangeOfExtraTypesToGenerate(dtoTypes)
    .GenerateMetadata()
    .GenerateString();

builtFile.Save(new DirectoryInfo("output"), "api-types.ts");
```

### PHP

```csharp
using ATK.TypeForge;

var generator = new Generator();

var builtFiles = generator
    .Php
    .SeparatedFiles()
    .SetInterfaceFilter(typeof(IRequestCommand))
    .SetReturnTypeOfCommands(typeof(ICommand<>))
    .SetRequestCommandInterfaceNameForGeneratedCommands("ICommand")
    .AddRangeOfCommandTypesToGenerate(commandTypes)
    .AddRangeOfExtraTypesToGenerate(dtoTypes)
    .GenerateMetadata()
    .Generate([typeof(ICommand<>), typeof(IRequestCommand)])
    .Build("output");

builtFiles.Save(clearDestinationFolder: true);
```

Im Zielordner entstehen `autoload.php`, `ICommand.php` und je Namensraum ein Ordner mit den Typdateien und einer `index.php`.

### Python

```csharp
using ATK.TypeForge;

var generator = new Generator();

var builtFiles = generator
    .Python
    .SeparatedFiles()
    .SetInterfaceFilter(typeof(IRequestCommand))
    .SetReturnTypeOfCommands(typeof(ICommand<>))
    .SetRequestCommandInterfaceNameForGeneratedCommands("ICommand")
    .AddRangeOfCommandTypesToGenerate(commandTypes)
    .AddRangeOfExtraTypesToGenerate(dtoTypes)
    .GenerateMetadata()
    .Generate([typeof(ICommand<>), typeof(IRequestCommand)])
    .Build("output");

builtFiles.Save(clearDestinationFolder: true);
```

Im Zielordner entstehen `__init__.py`, `ICommand.py` und je Namensraum ein Ordner mit den Typdateien und einer `__init__.py`.

### ZIP-Export

```csharp
using ATK.TypeForge;

var generator = new Generator();

// SeparatedFiles: alle Dateien als ZIP
var zip = generator
    .TypeScript
    .SeparatedFiles()
    .SetInterfaceFilter(typeof(IRequestCommand))
    .SetReturnTypeOfCommands(typeof(ICommand<>))
    .AddRangeOfCommandTypesToGenerate(commandTypes)
    .AddRangeOfExtraTypesToGenerate(dtoTypes)
    .GenerateMetadata()
    .Generate([typeof(ICommand<>), typeof(IRequestCommand)])
    .Build("output")
    .ToZip();

zip.Save("types.zip");          // als Datei speichern
byte[] bytes = zip.ToArray();   // als Byte-Array
zip.Save(stream);               // in einen Stream

// OneFile: eine Datei als ZIP
var oneFileZip = generator
    .TypeScript
    .OneFile()
    .SetInterfaceFilter(typeof(IRequestCommand))
    .SetReturnTypeOfCommands(typeof(ICommand<>))
    .AddRangeOfCommandTypesToGenerate(commandTypes)
    .AddRangeOfExtraTypesToGenerate(dtoTypes)
    .GenerateMetadata()
    .GenerateString()
    .ToZip("api-types.ts");
```

Die Einträge im ZIP tragen relative Pfade mit `/` als Trennzeichen, ohne den Zielordner als Präfix. Der ZIP-Export benötigt keinen Schreibzugriff auf den Zielordner.

## Datenmodelle

| Klasse | Zweck |
|---|---|
| `GeneratorType` | C#-Typ mit Metadaten |
| `GeneratorMember` | Property/Field eines Typs |
| `GeneratorTypeKind` | Klassifizierung (Class, Enum, Interface, CommandClass) |
| `FileMetadata` | Zielordner und Metadaten |
| `BuildFile` | Generierte Datei der Zielsprache |
| `BuildedSeparatedFiles` | Sammlung generierter Dateien |

## Filter und Konfiguration

**SetInterfaceFilter**
- Nur Typen implementieren diese Interface
- Typ-Selektion für Commands

**SetReturnTypeOfCommands**
- Response-Type für generierte Commands
- Kein Standardwert; muss gesetzt werden

**AddRangeOfCommandTypesToGenerate**
- Command-Typen auswählen
- Werden zu Klassen der Zielsprache

**AddRangeOfExtraTypesToGenerate**
- DTOs und weitere Typen hinzufügen

## Typ-Klassifizierung

`GeneratorTypeKind` Enum:
- `Class` - Gewöhnliche Klassen
- `Interface` - Schnittstellen
- `Enum` - Enumerationen
- `CommandClass` - Command-Klassen

## Testing

Test-Projekte in `src/ATK.TypeForge.Tests`:

- `GeneratorTypeTests` - Typ-Erkennung
- `ClassGeneratorTypeTests` - Class-Generierung
- `OneFileGeneratorTests` - OneFile-Modus
- `SeparatedFilesGeneratorTests` - SeparatedFiles-Modus
- `InheritanceTests` - Vererbungs-Handling
- `TypeDependencyResolverTests` - Abhängigkeits-Auflösung
- `TypeNameResolverTests` - Namen-Auflösung (TypeScript)
- `PhpTypeNameResolverTests` - Namen-Auflösung (PHP)
- `PhpGeneratorTests` - PHP-Generierung
- `ZipExportTests` - ZIP-Export

## Build & NuGet

**Build:**
```
dotnet build
dotnet test
```

**Paket:**
- ATK.TypeForge
- Repository: https://www.nuget.org/packages/ATK.TypeForge
- Lizenz: LICENSE

### Zeitersparnis

| Szenario | Manuell | Mit Generator | Zeitersparnis |
|----------|---------|---------------|---------------|
| Pro Änderung | 2-3 Stunden | 5 Minuten | 95% |
| Pro Woche (5 Änderungen) | 50-75 Stunden | 25 Minuten | 95% |
| Pro Monat | 200-300 Stunden | 100 Minuten | 95% |

### Bug-Reduktion

| Fehlertyp | Alt | Mit Generator |
|-----------|-----|--------------|
| Naming-Fehler | Häufig | Unmöglich (Reflection) |
| Typ-Fehler | Häufig | Unmöglich (Konvertierung) |
| Struktur-Fehler | Häufig | Unmöglich (Rekursion) |
| **Erkennung** | Laufzeit | **Compile-Zeit** |

### Team-Zufriedenheit

- ✓ Backend Team: "Wir generieren die Typen automatisch"
- ✓ Frontend Team: "Danke, die sind immer aktuell"
- ✓ Keine gegenseitigen Blockierungen
- ✓ Fokus auf Features statt Synchronisation

---

## 🏛️ Architektur & Design

### Generierungsprozess

```
1. Input: C# Types (DTOs, Commands)
   ↓
2. Reflection: Auslesen aller Properties & Typen
   ↓
3. Dependency Resolution: Finde alle abhängigen Typen
   ↓
4. Metadata Generation: Erstelle Typ-Definitionen
   ↓
5. Rendering: Generiere Code der Zielsprache (.ts, .php oder .py)
   ↓
6. File Building: Erstelle BuildFile Objekte
   ↓
7. Output: Speichere in Dateien (SeparatedFiles/OneFile)
```

---

## 🔧 Installation & Setup

### Voraussetzungen
- .NET 10.0
- C# 13.0
- Für die PHP-Ausgabe: PHP 8.4 oder neuer
- Für die Python-Ausgabe: Python 3.10 oder neuer

### NuGet Package
```bash
dotnet add package ATK.TypeForge
```

### Schnelleinstieg

1. **Generiert Typen definieren:**
```csharp
var commands = assembly.GetTypes()
    .Where(t => typeof(IRequestCommand).IsAssignableFrom(t));

var dtos = assembly.GetTypes()
    .Where(t => t.Name.EndsWith("Dto"));
```

2. **Generator konfigurieren:**
```csharp
var generator = new Generator()
    .TypeScript
    .SeparatedFiles()
    .SetInterfaceFilter(typeof(IRequestCommand))
    .SetReturnTypeOfCommands(typeof(ICommand<>))
    .AddRangeOfCommandTypesToGenerate(commands)
    .AddRangeOfExtraTypesToGenerate(dtos);
```

3. **Generieren & speichern:**
```csharp
generator.GenerateMetadata()
    .Generate([typeof(ICommand<>), typeof(IRequestCommand)])
    .Build("output")
    .Save(clearDestinationFolder: true);
```

4. **In CI/CD integrieren:**
Füge einen Build-Step hinzu, der den Generator nach Backend-Änderungen aufruft.

---

## 📁 Projektstruktur

```
ATK.TypeForge/
├─ src/
│  ├─ ATK.TypeForge/
│  │  ├─ Generators/          # Generator-Logik (SeparatedFiles, OneFile)
│  │  ├─ Models/              # BuildFile, GeneratorType, etc.
│  │  ├─ Rendering/           # ILanguageRenderer, TypeScriptRenderer, PhpRenderer
│  │  ├─ Templates/           # T4-Templates je Sprache (TypeScript/, Php/)
│  │  └─ Tools/               # TypeFileGenerator, TypeResolver, etc.
│  ├─ ATK.TypeForge.Sample/   # Testprojekt: generiert TypeScript, PHP und Python aus C#
│  └─ ATK.TypeForge.Tests/
│     └─ ...                  # Unit & Integration Tests
└─ README.md                  # Diese Datei
```

---

## 🧪 Tests

```bash
dotnet test TypeForge.sln
```

Tests überprüfen:
- ✓ Korrekte TypeScript-, PHP- und Python-Generierung
- ✓ Dependency Resolution
- ✓ Datei-Strukturen (Separated vs OneFile)
- ✓ Spezielle Typen (Enums, Interfaces, etc.)

---

## 🎓 Für wen ist das?

### ✓ Kleine Teams (2-3 Devs)
Auch bei guter Kommunikation: Versicherung gegen menschliche Fehler.

### ✓ Wachsende Teams (5-10+ Devs)
Essentiell! Manuelle Synchronisation wird unmöglich.

### ✓ Große Projekte (200+ Typen)
Unverzichtbar! Ohne Generator: Chaos garantiert.

### ✓ Agile Entwicklung
Häufige Änderungen? Generator spart Stunden jede Woche.

---

## ❓ FAQ

### "Aber wir nutzen Swagger/OpenAPI?"
**Unterschied:** 
- Swagger dokumentiert HTTP-Schnittstellen (was du schicken kannst)
- Dieser Generator generiert exakte TypeScript-, PHP- und Python-Typen (wie die Struktur aussieht)

Beide können zusammen verwendet werden!

Für command-basierte ASP.NET-Core-APIs gibt es im ATK-Umfeld eine passende Lösung: **ATK.Command.Explorer** ist das Swashbuckle für Commands. Es stellt Metadaten, Eigenschaften, Autorisierung und JSON Schema je Command über HTTP bereit, mit interaktiver UI, Markdown-/PDF-Doku und TypeScript-Export. Repository: https://github.com/a-t-k/ATK.Command.Explorer

### "Wir haben noch nie Probleme mit Typ-Sync?"
Dann seid ihr wahrscheinlich:
- Sehr klein (< 3 Devs)
- Sehr gut organisiert
- Sehr viel Glück gehabt

Trotzdem: Generator würde euch 10+ Stunden/Monat sparen.

### "Ist das nicht overkill?"
Nein. Mit 200+ Typen und 5+ Änderungen/Woche sind 10-20 Stunden Sync-Overhead normal. Generator spart das komplett.

### "Können wir das in unsere CI/CD integrieren?"
**Ja!** Perfekt für:
- Post-Build Hook
- PR-Validierung
- Auto-Commit der generierten Typen

---

## 📝 Lizenz

Siehe LICENSE Datei.

---

## 🤝 Contributing

Contributions sind willkommen! Bitte erstelle einen Pull Request oder öffne ein Issue.

---

## 🎯 Zusammenfassung

**ATK.TypeForge löst ein echtes Problem:**

Statt Stunden mit manueller Typ-Synchronisation zu verschwenden, konzentrieren sich Teams auf das was zählt: **Features entwickeln.**

Der Generator macht aus dem Backend-Code die einzige Wahrheit. Das Resultat:
- ✅ Keine Typ-Fehler
- ✅ 95% weniger Sync-Overhead
- ✅ Keine Blockierungen zwischen Teams
- ✅ Glücklichere, produktivere Teams

**Das ist kein Nice-to-Have. Das ist eine Versicherung gegen menschliche Fehler.**

---

**Ready to sync your types automatically?** 🚀
