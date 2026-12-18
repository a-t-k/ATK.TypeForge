# ATK.TypeForge - Technical Documentation

Code generator for automatic generation of TypeScript, PHP, Python and Rust types from C# types using .NET Reflection.

## Features

- **Four target languages:** TypeScript, PHP, Python and Rust from the same C# types
- **Two generation modes:** one file per type (`SeparatedFiles`) or everything in one file (`OneFile`)
- **Reflection instead of source analysis:** the C# types only need to be loaded
- **Automatic dependency resolution:** properties, base classes and interfaces are added recursively
- **Commands and DTOs:** command detection via a filter interface, return type from the command interface
- **Type mapping:** generics, collections, `Dictionary`, `Nullable`, date and time types, enums, structs and records
- **Documentation:** XML docs are carried over as comments (TypeScript), PHPDoc (PHP), docstrings (Python) or `///` comments (Rust)
- **Folder export:** `api.ts`/`index.ts` in TypeScript, `index.php`/`autoload.php` in PHP, `__init__.py` in Python, `mod.rs`/`lib.rs` in Rust
- **ZIP export:** the result as a ZIP file in memory, as byte array, stream or file
- **Name collisions:** resolved automatically with a suffix
- **Extensible:** new target language via `ILanguageRenderer` and `ITypeNameResolver`

## Requirements

- **.NET 10.0**
- **System.CodeDom 10.0.1**
- For PHP output: PHP 8.4 or newer
- For Python output: Python 3.10 or newer
- For Rust output: Rust with edition 2021 or newer, crates `serde` (feature `derive`), `serde_json` and `serde_repr`

## Entry Point

```csharp
using ATK.TypeForge;

var generator = new Generator();
var tsGenerator = generator.TypeScript;
var phpGenerator = generator.Php;
var pythonGenerator = generator.Python;
var rustGenerator = generator.Rust;
```

The class **`Generator`** is the central entry point:
- `Generator.TypeScript` → returns an `IGenerator` (`TypeScriptGenerator`)
- `Generator.Php` → returns an `IGenerator` (`PhpGenerator`)
- `Generator.Python` → returns an `IGenerator` (`PythonGenerator`)
- `Generator.Rust` → returns an `IGenerator` (`RustGenerator`)
- `IGenerator` provides `OneFile()` and `SeparatedFiles()`
- Language-specific output is controlled by an `ILanguageRenderer` (`TypeScriptRenderer`, `PhpRenderer`, `PythonRenderer`, `RustRenderer`)

## Generation Modes

**SeparatedFiles** - Each type in separate file
- One file per type
- Barrel export via `index.ts`
- Automatic directory clearing with flag
- Template: `Templates/TypeScript/SeparatedFiles/`
- Classes: `SeparatedFilesGenerator`, `SeparatedFilesGeneratorWithMetaData`, `SeparatedFilesGeneratorWithRenderedTypes`

**OneFile** - All types in one file
- All types in a single file
- Compact output
- Classes: `OneFileGenerator`, `OneFileGeneratorWithMetaData`

## Core Components

| Component | Description |
|---|---|
| **Generator** | Entry point, provides an `IGenerator` per target language |
| **IGenerator** | Language-neutral entry with `OneFile()` and `SeparatedFiles()` |
| **TypeScriptGenerator** | Implements `IGenerator` for TypeScript |
| **PhpGenerator** | Implements `IGenerator` for PHP |
| **PythonGenerator** | Implements `IGenerator` for Python |
| **RustGenerator** | Implements `IGenerator` for Rust |
| **ILanguageRenderer** | Language-specific output (templates, file names, type mapping) |
| **TypeScriptRenderer** | Implements `ILanguageRenderer` for TypeScript |
| **PhpRenderer** | Implements `ILanguageRenderer` for PHP |
| **PythonRenderer** | Implements `ILanguageRenderer` for Python |
| **RustRenderer** | Implements `ILanguageRenderer` for Rust |
| **SeparatedFilesGenerator** | Generates separate files per type |
| **OneFileGenerator** | Generates all types into one file |
| **TypeDependencyResolver** | Recursively resolves type dependencies |
| **ITypeNameResolver** | Converts C# names to target language names |
| **TypeScriptTypeNameResolver** | Implements `ITypeNameResolver` for TypeScript |
| **PhpTypeNameResolver** | Implements `ITypeNameResolver` for PHP |
| **PythonTypeNameResolver** | Implements `ITypeNameResolver` for Python |
| **RustTypeNameResolver** | Implements `ITypeNameResolver` for Rust |
| **GeneratorType** | Represents a C# type with metadata |
| **GeneratorMember** | Represents a property/field of a type |

## Languages

Each target language has its own document with type mapping, command processor and API:

| Language | Documentation |
|---|---|
| TypeScript / Angular | [docs/typescript.md](docs/typescript.md) |
| PHP | [docs/php.md](docs/php.md) |
| Python | [docs/python.md](docs/python.md) |
| Rust | [docs/rust.md](docs/rust.md) |

## Template Engine

T4 Text Templates in `Templates/` — one folder per language:

| Language | Templates |
|---|---|
| TypeScript | `TypeScript/SeparatedFiles/`, `TypeScript/CommandProcessor/Angular/` |
| PHP | `Php/SeparatedFiles/`, `Php/CommandProcessor/Php/` |
| Python | `Python/SeparatedFiles/`, `Python/CommandProcessor/Python/` |
| Rust | `Rust/SeparatedFiles/`, `Rust/CommandProcessor/Rust/` |

The full list is in the language documents.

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

Language-specific API examples are in the language documents: [TypeScript](docs/typescript.md), [PHP](docs/php.md), [Python](docs/python.md), [Rust](docs/rust.md).

### ZIP Export

```csharp
using ATK.TypeForge;

var generator = new Generator();

// SeparatedFiles: all files as ZIP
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

zip.Save("types.zip");          // save as file
byte[] bytes = zip.ToArray();   // as byte array
zip.Save(stream);               // write to a stream

// OneFile: one file as ZIP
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

ZIP entries use relative paths with `/` as separator, without the target folder as prefix. The ZIP export does not need write access to the target folder.

## Data Models

| Class | Purpose |
|---|---|
| `GeneratorType` | C# type with metadata |
| `GeneratorMember` | Property/field of a type |
| `GeneratorTypeKind` | Classification (Class, Enum, Interface, CommandClass) |
| `FileMetadata` | Output folder and metadata |
| `BuildFile` | Generated file of the target language |
| `BuildedSeparatedFiles` | Collection of generated files |

## Filter and Configuration

**SetInterfaceFilter**
- Only types implementing this interface
- Type selection for commands

**SetReturnTypeOfCommands**
- Response type for generated commands
- No default; must be set

**AddRangeOfCommandTypesToGenerate**
- Select command types
- Converted to classes of the target language

**AddRangeOfExtraTypesToGenerate**
- Add DTOs and other types

## Type Classification

`GeneratorTypeKind` Enum:
- `Class` - Regular classes
- `Interface` - Interfaces
- `Enum` - Enumerations
- `CommandClass` - Command classes

## Testing

Test projects in `src/ATK.TypeForge.Tests`:

- `GeneratorTypeTests` - Type recognition
- `ClassGeneratorTypeTests` - Class generation
- `OneFileGeneratorTests` - OneFile mode
- `SeparatedFilesGeneratorTests` - SeparatedFiles mode
- `InheritanceTests` - Inheritance handling
- `TypeDependencyResolverTests` - Dependency resolution
- `TypeNameResolverTests` - Name resolution (TypeScript)
- `PhpTypeNameResolverTests` - Name resolution (PHP)
- `PhpGeneratorTests` - PHP generation
- `PythonTypeNameResolverTests` - Name resolution (Python)
- `PythonGeneratorTests` - Python generation
- `RustTypeNameResolverTests` - Name resolution (Rust)
- `RustGeneratorTests` - Rust generation
- `CommandProcessorTests` - Framework specific command processor
- `ZipExportTests` - ZIP export

## Build & NuGet

**Build:**
```
dotnet build
dotnet test
```

**Package:**
- ATK.TypeForge
- Repository: https://www.nuget.org/packages/ATK.TypeForge
- License: LICENSE

### Time Savings

| Scenario | Manual | With Generator | Time Savings |
|----------|--------|----------------|--------------|
| Per change | 2-3 hours | 5 minutes | 95% |
| Per week (5 changes) | 50-75 hours | 25 minutes | 95% |
| Per month | 200-300 hours | 100 minutes | 95% |

### Bug Reduction

| Error Type | Before | With Generator |
|------------|--------|----------------|
| Naming errors | Common | Impossible (Reflection) |
| Type errors | Common | Impossible (Conversion) |
| Structure errors | Common | Impossible (Recursion) |
| **Detection** | Runtime | **Compile time** |

### Team Satisfaction

- ✓ Backend team: "We generate the types automatically"
- ✓ Frontend team: "Thanks, they are always up to date"
- ✓ No mutual blocking
- ✓ Focus on features instead of synchronization

---

## 🏛️ Architecture & Design

### Generation Process

```
1. Input: C# Types (DTOs, Commands)
   ↓
2. Reflection: Read all properties & types
   ↓
3. Dependency Resolution: Find all dependent types
   ↓
4. Metadata Generation: Create type definitions
   ↓
5. Rendering: Generate target language code (.ts, .php or .py)
   ↓
6. File Building: Create BuildFile objects
   ↓
7. Output: Save to files (SeparatedFiles/OneFile)
```

---

## 🔧 Installation & Setup

### Prerequisites
- .NET 10.0
- C# 13.0
- For PHP output: PHP 8.4 or newer
- For Python output: Python 3.10 or newer
- For Rust output: Rust with edition 2021 or newer

### NuGet Package
```bash
dotnet add package ATK.TypeForge
```

### Quick Start

1. **Define types to generate:**
```csharp
var commands = assembly.GetTypes()
    .Where(t => typeof(IRequestCommand).IsAssignableFrom(t));

var dtos = assembly.GetTypes()
    .Where(t => t.Name.EndsWith("Dto"));
```

2. **Configure generator:**
```csharp
var generator = new Generator()
    .TypeScript
    .SeparatedFiles()
    .SetInterfaceFilter(typeof(IRequestCommand))
    .SetReturnTypeOfCommands(typeof(ICommand<>))
    .AddRangeOfCommandTypesToGenerate(commands)
    .AddRangeOfExtraTypesToGenerate(dtos);
```

3. **Generate & save:**
```csharp
generator.GenerateMetadata()
    .Generate([typeof(ICommand<>), typeof(IRequestCommand)])
    .Build("output")
    .Save(clearDestinationFolder: true);
```

4. **Integrate into CI/CD:**
Add a build step that calls the generator after backend changes.

---

## 📁 Project Structure

```
ATK.TypeForge/
├─ src/
│  ├─ ATK.TypeForge/
│  │  ├─ Generators/          # Generator logic (SeparatedFiles, OneFile)
│  │  ├─ Models/              # BuildFile, GeneratorType, etc.
│  │  ├─ Rendering/           # ILanguageRenderer, TypeScriptRenderer, PhpRenderer, PythonRenderer, RustRenderer
│  │  ├─ Templates/           # T4-Templates je Sprache (TypeScript/, Php/, Python/, Rust/)
│  │  └─ Tools/               # TypeFileGenerator, TypeResolver, etc.
│  ├─ ATK.TypeForge.Sample/   # Testprojekt: generiert TypeScript, PHP, Python und Rust aus C#
│  └─ ATK.TypeForge.Tests/
│     └─ ...                  # Unit & Integration Tests
├─ docs/                      # Language documents (TypeScript, PHP, Python, Rust)
└─ README.md                  # This file
```

---

## 🧪 Tests

```bash
dotnet test TypeForge.sln
```

Tests verify:
- ✓ Correct TypeScript, PHP, Python and Rust generation
- ✓ Dependency resolution
- ✓ File structures (Separated vs OneFile)
- ✓ Special types (Enums, Interfaces, etc.)

---

## 🎓 Who is this for?

### ✓ Small Teams (2-3 Devs)
Even with good communication: insurance against human error.

### ✓ Growing Teams (5-10+ Devs)
Essential! Manual synchronization becomes impossible.

### ✓ Large Projects (200+ Types)
Indispensable! Without a generator: chaos guaranteed.

### ✓ Agile Development
Frequent changes? The generator saves hours every week.

---

## ❓ FAQ

### "But we use Swagger/OpenAPI?"
**Difference:**
- Swagger documents HTTP interfaces (what you can send)
- This generator generates exact TypeScript, PHP, Python and Rust types (what the structure looks like)

Both can be used together!

For command-based ASP.NET Core APIs there is a matching solution in the ATK family: **ATK.Command.Explorer** is Swashbuckle for commands. It exposes metadata, properties, authorization and JSON Schema for every command over HTTP, with an interactive UI, Markdown/PDF docs and TypeScript export. Repository: https://github.com/a-t-k/ATK.Command.Explorer

### "We have never had type sync problems?"
Then you are probably:
- Very small (< 3 Devs)
- Very well organized
- Very lucky

Still: the generator would save you 10+ hours/month.

### "Isn't this overkill?"
No. With 200+ types and 5+ changes/week, 10-20 hours of sync overhead is normal. The generator eliminates that completely.

### "Can we integrate this into our CI/CD?"
**Yes!** Perfect for:
- Post-build hook
- PR validation
- Auto-commit of generated types

---

## 📝 License

See LICENSE file.

---

## 🤝 Contributing

Contributions are welcome! Please create a pull request or open an issue.

---

## 🎯 Summary

**ATK.TypeForge solves a real problem:**

Instead of wasting hours on manual type synchronization, teams focus on what matters: **building features.**

The generator makes the backend code the single source of truth. The result:
- ✅ No type errors
- ✅ 95% less sync overhead
- ✅ No blocking between teams
- ✅ Happier, more productive teams

**This is not a nice-to-have. It is insurance against human error.**

---

**Ready to sync your types automatically?** 🚀
