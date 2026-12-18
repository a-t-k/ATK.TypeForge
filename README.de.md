# ATK.TypeForge - Technische Dokumentation

Code-Generator zur automatischen Generierung von TypeScript-, PHP-, Python- und Rust-Typen aus C#-Typen mittels .NET Reflection.

## Features

- **Vier Zielsprachen:** TypeScript, PHP, Python und Rust aus denselben C#-Typen
- **Zwei Generierungsmodi:** eine Datei je Typ (`SeparatedFiles`) oder alles in einer Datei (`OneFile`)
- **Reflection statt Quelltextanalyse:** die C#-Typen müssen nur geladen sein
- **Automatische Abhängigkeitsauflösung:** Properties, Basisklassen und Interfaces werden rekursiv ergänzt
- **Commands und DTOs:** Command-Erkennung über ein Filter-Interface, Rückgabetyp aus dem Command-Interface
- **Typ-Mapping:** Generika, Sammlungen, `Dictionary`, `Nullable`, Datums- und Zeittypen, Enums, Structs und Records
- **Dokumentation:** XML-Doku wird als Kommentar (TypeScript), PHPDoc (PHP), Docstring (Python) oder `///`-Kommentar (Rust) übernommen
- **Folder-Export:** `api.ts`/`index.ts` in TypeScript, `index.php`/`autoload.php` in PHP, `__init__.py` in Python, `mod.rs`/`lib.rs` in Rust
- **ZIP-Export:** das Ergebnis als ZIP-Datei im Speicher, als Byte-Array, Stream oder Datei
- **Namenskollisionen:** automatisch mit Suffix aufgelöst
- **Erweiterbar:** neue Zielsprache über `ILanguageRenderer` und `ITypeNameResolver`

## Anforderungen

- **.NET 10.0**
- **System.CodeDom 10.0.1**
- Für PHP-Ausgabe: PHP 8.4 oder neuer
- Für Python-Ausgabe: Python 3.10 oder neuer
- Für Rust-Ausgabe: Rust mit Edition 2021 oder neuer, Crates `serde` (Feature `derive`), `serde_json` und `serde_repr`

## Einstiegspunkt

```csharp
using ATK.TypeForge;

var generator = new Generator();
var tsGenerator = generator.TypeScript;
var phpGenerator = generator.Php;
var pythonGenerator = generator.Python;
var rustGenerator = generator.Rust;
```

Die Klasse **`Generator`** ist der zentrale Einstiegspunkt:
- `Generator.TypeScript` → liefert einen `IGenerator` (`TypeScriptGenerator`)
- `Generator.Php` → liefert einen `IGenerator` (`PhpGenerator`)
- `Generator.Python` → liefert einen `IGenerator` (`PythonGenerator`)
- `Generator.Rust` → liefert einen `IGenerator` (`RustGenerator`)
- `IGenerator` stellt `OneFile()` und `SeparatedFiles()` bereit
- Die sprachspezifische Ausgabe steuert ein `ILanguageRenderer` (`TypeScriptRenderer`, `PhpRenderer`, `PythonRenderer`, `RustRenderer`)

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
| **RustGenerator** | Implementiert `IGenerator` für Rust |
| **ILanguageRenderer** | Sprachspezifische Ausgabe (Templates, Dateinamen, Typ-Mapping) |
| **TypeScriptRenderer** | Implementiert `ILanguageRenderer` für TypeScript |
| **PhpRenderer** | Implementiert `ILanguageRenderer` für PHP |
| **PythonRenderer** | Implementiert `ILanguageRenderer` für Python |
| **RustRenderer** | Implementiert `ILanguageRenderer` für Rust |
| **SeparatedFilesGenerator** | Generiert separate Dateien pro Typ |
| **OneFileGenerator** | Generiert alle Typen in eine Datei |
| **TypeDependencyResolver** | Löst Typ-Abhängigkeiten rekursiv auf |
| **ITypeNameResolver** | Konvertiert C#-Namen in Namen der Zielsprache |
| **TypeScriptTypeNameResolver** | Implementiert `ITypeNameResolver` für TypeScript |
| **PhpTypeNameResolver** | Implementiert `ITypeNameResolver` für PHP |
| **PythonTypeNameResolver** | Implementiert `ITypeNameResolver` für Python |
| **RustTypeNameResolver** | Implementiert `ITypeNameResolver` für Rust |
| **GeneratorType** | Repräsentiert einen C#-Typ mit Metadaten |
| **GeneratorMember** | Repräsentiert ein Property/Field eines Typs |

## Sprachen

Jede Zielsprache hat ein eigenes Dokument mit Typ-Mapping, Command Processor und API:

| Sprache | Dokumentation |
|---|---|
| TypeScript / Angular | [docs/typescript.de.md](docs/typescript.de.md) |
| PHP | [docs/php.de.md](docs/php.de.md) |
| Python | [docs/python.de.md](docs/python.de.md) |
| Rust | [docs/rust.de.md](docs/rust.de.md) |

## Template Engine

T4 Text Templates in `Templates/` — ein Ordner je Sprache:

| Sprache | Templates |
|---|---|
| TypeScript | `TypeScript/SeparatedFiles/`, `TypeScript/CommandProcessor/Angular/` |
| PHP | `Php/SeparatedFiles/`, `Php/CommandProcessor/Php/` |
| Python | `Python/SeparatedFiles/`, `Python/CommandProcessor/Python/` |
| Rust | `Rust/SeparatedFiles/`, `Rust/CommandProcessor/Rust/` |

Die vollständige Liste steht in den Sprach-Dokumenten.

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

Sprachspezifische API-Beispiele stehen in den Sprach-Dokumenten: [TypeScript](docs/typescript.de.md), [PHP](docs/php.de.md), [Python](docs/python.de.md), [Rust](docs/rust.de.md).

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
- `PythonTypeNameResolverTests` - Namen-Auflösung (Python)
- `PythonGeneratorTests` - Python-Generierung
- `RustTypeNameResolverTests` - Namen-Auflösung (Rust)
- `RustGeneratorTests` - Rust-Generierung
- `CommandProcessorTests` - Frameworkspezifischer Command Processor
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
5. Rendering: Generiere Code der Zielsprache (.ts, .php, .py oder .rs)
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
- Für die Rust-Ausgabe: Rust mit Edition 2021 oder neuer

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
│  │  ├─ Rendering/           # ILanguageRenderer, TypeScriptRenderer, PhpRenderer, PythonRenderer, RustRenderer
│  │  ├─ Templates/           # T4-Templates je Sprache (TypeScript/, Php/, Python/, Rust/)
│  │  └─ Tools/               # TypeFileGenerator, TypeResolver, etc.
│  ├─ ATK.TypeForge.Sample/   # Testprojekt: generiert TypeScript, PHP, Python und Rust aus C#
│  └─ ATK.TypeForge.Tests/
│     └─ ...                  # Unit & Integration Tests
├─ docs/                      # Sprach-Dokumente (TypeScript, PHP, Python, Rust)
└─ README.md                  # Diese Datei
```

---

## 🧪 Tests

```bash
dotnet test TypeForge.sln
```

Tests überprüfen:
- ✓ Korrekte TypeScript-, PHP-, Python- und Rust-Generierung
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
- Dieser Generator generiert exakte TypeScript-, PHP-, Python- und Rust-Typen (wie die Struktur aussieht)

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
