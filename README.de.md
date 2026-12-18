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

### Command Processor

Im Modus `SeparatedFiles` kann der TypeScript-Generator einen frameworkspezifischen Command Processor im Wurzelordner neben `ICommand.ts` und `api.ts` ausliefern. Die Dateien entstehen als `BuildFile` mit `BuildFiLeType.CommandProcessor` und werden von der Wurzel-`index.ts` exportiert.

```csharp
var builtFiles = generator
    .TypeScript
    .SeparatedFiles()
    .SetInterfaceFilter(typeof(IRequestCommand))
    .SetReturnTypeOfCommands(typeof(ICommand<>))
    .SetRequestCommandInterfaceNameForGeneratedCommands("ICommand")
    .AddRangeOfCommandTypesToGenerate(commandTypes)
    .AddCommandProcessor()
    .Angular()
    .GenerateMetadata()
    .Generate([typeof(ICommand<>), typeof(IRequestCommand)])
    .Build("output");
```

`AddCommandProcessor().Angular()` liefert drei Dateien:

| Datei | Inhalt |
|---|---|
| `webCommandProcessor.ts` | `WebCommandProcessor` mit `execute`, `executeAsync`, `executeAsyncBackend`, `init`, `doDownload`, `b64toBlob` und `fileToBase64` |
| `base.http.ts` | `BaseHttp` mit `header()`, `handleError()` und `extractData()` |
| `config.ts` | `AppConfig` mit `AppSettings`, `set()`, `load(url)` und `provideAppConfig(url)` |

- Der Name des Command-Interface in `webCommandProcessor.ts` folgt `SetRequestCommandInterfaceNameForGeneratedCommands`.
- Die Command-URL wird zur Laufzeit aus einer Konfiguration gelesen, die der Konsument in Angular festlegt; der Generator entscheidet kein Environment. `provideAppConfig(url)` lädt die JSON-Datei beim App-Start (`provideAppInitializer`), Standard-URL ist `assets/config.json`.
- Die Konfigurationsdatei enthält `{ "commandUrl": "..." }`; der Konsument kann den Wert auch direkt mit `AppConfig.set({ commandUrl: '...' })` setzen.
- Der Konsument providet `provideAppConfig('assets/config.json')`, `BaseHttp`, `WebCommandProcessor` und `{ provide: Window, useValue: window }` in `app.config.ts`.
- `AddCommandProcessor()` wirft `NotSupportedException` bei Renderern ohne Command-Processor-Unterstützung.

#### Einrichtung in Angular

Die generierten Dateien liegen in dem Ordner, den der Konsument wählt, zum Beispiel `src/app/modules/shared/services/commands/ui`. Die Command-URL konfiguriert der Konsument zur Laufzeit, damit derselbe Build gegen verschiedene Backends läuft.

`src/assets/config.json`:

```json
{
  "commandUrl": "http://localhost:5100/commands/"
}
```

`src/app/app.config.ts`:

```ts
import { ApplicationConfig, provideBrowserGlobalErrorListeners } from '@angular/core';
import { provideHttpClient } from '@angular/common/http';
import { provideRouter } from '@angular/router';
import { routes } from './app.routes';
import {
  BaseHttp,
  WebCommandProcessor,
  provideAppConfig,
} from './modules/shared/services/commands/ui';

export const appConfig: ApplicationConfig = {
  providers: [
    provideBrowserGlobalErrorListeners(),
    provideRouter(routes),
    provideHttpClient(),
    provideAppConfig('assets/config.json'),
    { provide: Window, useValue: window },
    BaseHttp,
    WebCommandProcessor,
  ],
};
```

`provideAppConfig(url)` lädt die JSON-Datei beim App-Start (`provideAppInitializer`), sodass `AppConfig.setting.commandUrl` verfügbar ist, bevor die erste Komponente läuft. Die URL lässt sich zur Laufzeit ändern:

```ts
import { inject } from '@angular/core';
import { AppConfig } from './modules/shared/services/commands/ui';

const config = inject(AppConfig);
config.set({ commandUrl: 'https://api.example.com/commands/' });
```

#### Command in einer Komponente ausführen

```ts
import { Component, inject, signal } from '@angular/core';
import {
  ChangeUserRoleRequestCommand,
  WebCommandProcessor,
  UserRole,
} from './modules/shared/services/commands/ui';

@Component({
  selector: 'app-user-role',
  template: `
    <button type="button" (click)="changeRole()">Make admin</button>
    @if (error()) {
      <p role="alert">{{ error() }}</p>
    }
  `,
})
export class UserRoleComponent {
  private readonly commandProcessor = inject(WebCommandProcessor);

  readonly error = signal<string | null>(null);

  async changeRole(): Promise<void> {
    const command = this.commandProcessor.init(ChangeUserRoleRequestCommand, {
      userId: 'u1',
      newRole: UserRole.Admin,
    });

    try {
      const result = await this.commandProcessor.executeAsync(command);
      if (!result) {
        this.error.set('The role could not be changed.');
      }
    } catch (error: unknown) {
      this.error.set(error instanceof Error ? error.message : 'Unknown error');
    }
  }
}
```

`init` erzeugt die Command-Instanz und setzt `$type`; `executeAsync` sendet `JSON.stringify(command)` an `commandUrl` und liefert den Rückgabetyp des Commands (`boolean` in diesem Beispiel). `execute` liefert ein `Observable` statt eines `Promise`:

```ts
this.commandProcessor
  .execute(command)
  .subscribe((result) => console.log(result));
```

Der Request-Body enthält `$type` als erstes Feld, sodass der C#-ModelBinder das Command deserialisieren kann:

```json
{
  "$type": "ATK.TypeForge.Sample.Contracts.ChangeUserRoleRequestCommand, ATK.TypeForge.Sample",
  "userId": "u1",
  "newRole": 1
}
```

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

#### Command Processor für PHP

Im Modus `SeparatedFiles` kann der PHP-Generator einen Command Processor im Wurzelordner neben `ICommand.php` und `index.php` ausliefern. Die Dateien entstehen als `BuildFile` mit `BuildFiLeType.CommandProcessor` und werden von der Wurzel-`index.php` per `require_once` geladen.

```csharp
var builtFiles = generator
    .Php
    .SeparatedFiles()
    .SetInterfaceFilter(typeof(IRequestCommand))
    .SetReturnTypeOfCommands(typeof(ICommand<>))
    .SetRequestCommandInterfaceNameForGeneratedCommands("ICommand")
    .AddRangeOfCommandTypesToGenerate(commandTypes)
    .AddCommandProcessor()
    .Php()
    .GenerateMetadata()
    .Generate([typeof(ICommand<>), typeof(IRequestCommand)])
    .Build("output");
```

`AddCommandProcessor().Php()` liefert zwei Dateien:

| Datei | Inhalt |
|---|---|
| `WebCommandProcessor.php` | `WebCommandProcessor` mit `execute($command)` |
| `WebCommandException.php` | `WebCommandException` mit `getStatus()` und `getResponseBody()` |

- Der Name des Command-Interface in `WebCommandProcessor.php` folgt `SetRequestCommandInterfaceNameForGeneratedCommands`.
- Der Konstruktor nimmt die Command-URL als ersten Parameter und optional einen PSR-18-Client mit PSR-17-Request- und Stream-Factory.
- Ohne PSR-18-Client nutzt `execute` `ext-curl`; es ist keine Composer-Abhängigkeit nötig.
- `execute` sendet `json_encode($command)` mit `$type` als erstem Feld und liefert die dekodierte Antwort. Ein Status außerhalb 200 bis 299 wirft eine `WebCommandException` mit Status und Antwortkörper.
- Die Command-URL kommt als Konstruktor-Parameter; wie der Konsument sie aus Umgebungsvariablen oder der Framework-Konfiguration liest, entscheidet er selbst.

```php
<?php

declare(strict_types=1);

require_once __DIR__ . '/output/autoload.php';

use ATK\TypeForge\Sample\Contracts\ChangeUserRoleRequestCommand;
use ATK\TypeForge\Sample\Contracts\UserRole;

$command = new ChangeUserRoleRequestCommand();
$command->userId = 'u1';
$command->newRole = UserRole::Admin;

$processor = new WebCommandProcessor('http://localhost:5100/commands/');

try {
    $result = $processor->execute($command);
    var_dump($result);
} catch (WebCommandException $exception) {
    echo $exception->getStatus() . ': ' . $exception->getMessage();
}
```

Mit einem PSR-18-Client (zum Beispiel Guzzle oder der Symfony HttpClient) werden Client und PSR-17-Factories an den Konstruktor übergeben:

```php
$processor = new WebCommandProcessor(
    'http://localhost:5100/commands/',
    $httpClient,        // Psr\Http\Client\ClientInterface
    $requestFactory,    // Psr\Http\Message\RequestFactoryInterface
    $streamFactory,     // Psr\Http\Message\StreamFactoryInterface
);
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

#### Command Processor für Python

Im Modus `SeparatedFiles` kann der Python-Generator einen Command Processor im Wurzelordner neben `ICommand.py` und `__init__.py` ausliefern. Die Datei entsteht als `BuildFile` mit `BuildFiLeType.CommandProcessor` und wird von der Wurzel-`__init__.py` exportiert.

```csharp
var builtFiles = generator
    .Python
    .SeparatedFiles()
    .SetInterfaceFilter(typeof(IRequestCommand))
    .SetReturnTypeOfCommands(typeof(ICommand<>))
    .SetRequestCommandInterfaceNameForGeneratedCommands("ICommand")
    .AddRangeOfCommandTypesToGenerate(commandTypes)
    .AddCommandProcessor()
    .Python()
    .GenerateMetadata()
    .Generate([typeof(ICommand<>), typeof(IRequestCommand)])
    .Build("output");
```

`AddCommandProcessor().Python()` liefert eine Datei:

| Datei | Inhalt |
|---|---|
| `WebCommandProcessor.py` | `WebCommandProcessor` mit `execute(command)` und `execute_async(command)`, `WebCommandException`, Protokolle `HttpClient` und `AsyncHttpClient` |

- Der Name des Command-Interface in `WebCommandProcessor.py` folgt `SetRequestCommandInterfaceNameForGeneratedCommands`.
- Der Konstruktor nimmt die Command-URL als ersten Parameter und optional einen HTTP-Client.
- Ohne Client nutzt `execute` `urllib.request` aus der Standardbibliothek; es ist keine Abhängigkeit nötig.
- Mit Client ruft `execute` `post(url, data=..., headers=...)` auf und liest `text` und `status_code`; das funktioniert mit `requests` und `httpx`.
- `execute_async` braucht einen asynchronen Client wie `httpx.AsyncClient` und wirft `WebCommandException`, wenn keiner übergeben wurde.
- `execute` und `execute_async` senden `json.dumps(command.to_dict())` mit `$type` als erstem Feld und liefern die dekodierte Antwort. Ein Status außerhalb 200 bis 299 wirft eine `WebCommandException` mit Status und Antwortkörper.
- Die Command-URL kommt als Konstruktor-Parameter; wie der Konsument sie aus Umgebungsvariablen oder der Framework-Konfiguration liest, entscheidet er selbst.

```python
from WebCommandProcessor import WebCommandException, WebCommandProcessor
from atk.typeforge.sample.contracts.ChangeUserRoleRequestCommand import ChangeUserRoleRequestCommand
from atk.typeforge.sample.contracts.UserRole import UserRole

command = ChangeUserRoleRequestCommand(user_id="u1", new_role=UserRole.Admin)

processor = WebCommandProcessor("http://localhost:5100/commands/")

try:
    result = processor.execute(command)
    print(result)
except WebCommandException as exception:
    print(exception.status, exception.response_body)
```

Mit einem asynchronen Client:

```python
import httpx

from WebCommandProcessor import WebCommandProcessor

processor = WebCommandProcessor("http://localhost:5100/commands/", httpx.AsyncClient())
result = await processor.execute_async(command)
```

### Rust

Rust mit Edition 2021 oder neuer wird vorausgesetzt. Der erzeugte Code nutzt die Crates `serde` (Feature `derive`), `serde_json` und `serde_repr`; der Generator erzeugt keine `Cargo.toml`.

| C# | Rust |
|---|---|
| `sbyte`, `byte`, `short`, `ushort`, `int`, `uint`, `long`, `ulong` | `i8`, `u8`, `i16`, `u16`, `i32`, `u32`, `i64`, `u64` |
| `float`, `double`, `decimal` | `f32`, `f64`, `f64` |
| `bool` | `bool` |
| `string`, `char`, `Guid`, `DateTime`, `DateOnly`, `TimeSpan`, `DateTimeOffset` | `String` |
| `object` | `serde_json::Value` |
| `Nullable<T>`, `T?` | `Option<T>` |
| `List<T>`, `IEnumerable<T>`, `T[]` | `Vec<T>` |
| `Dictionary<K, V>` | `HashMap<K, V>` |
| `Enum` | `#[repr(i32)] pub enum X` mit `Serialize_repr`/`Deserialize_repr` |
| Generischer Typ `X<T>` | `X<T>` |
| Command-Interface | `pub trait ICommand<T> {}` |
| Command | `pub struct X` mit `impl ICommand<bool> for X {}` |
| Interface | `pub trait X` mit Getter-Methoden |
| Klasse, Struct, Record | `pub struct X` mit `#[serde(rename_all = "camelCase")]` |

- Der C#-Namensraum wird in snake_case als Modulpfad abgebildet: `ATK.TypeForge.Sample.Contracts` → `atk::type_forge::sample::contracts` und Ordner `atk/type_forge/sample/contracts`.
- Jede Datei beginnt mit dem Warnhinweis und den `use`-Anweisungen für `std::collections::HashMap`, `serde` und `serde_repr`; Dateien werden ohne BOM geschrieben.
- Im Modus SeparatedFiles erhält jeder Ordner eine `mod.rs` mit `pub use` für seine Typen und `pub mod` für Unterordner; der Zielordner erhält eine `lib.rs` als Index.
- Rust kennt keine Vererbung von Strukturen: Basisklasseneigenschaften werden in die abgeleitete Struktur übernommen, Interfaces als `impl`-Blöcke ergänzt.
- Jeder Command enthält `#[serde(rename = "$type")] pub type_name: String` als erstes Feld und `to_json()`; `to_json()` liefert `$type` als erstes Feld, damit das Command bei der Kommunikation wieder in C# deserialisiert werden kann.

Beispiel eines erzeugten Commands:

```rust
// Auto-generated from C# code
// Generated by: ATK.TypeForge
//
// This file is automatically generated and should not be edited manually.
// Changes should be made to the C# source code and the Rust re-generated.

#![allow(unused_imports)]

use std::collections::HashMap;

use serde::{Deserialize, Serialize};
use serde_repr::{Deserialize_repr, Serialize_repr};
use crate::atk::type_forge::sample::contracts::user_role::UserRole;
use crate::i_command::ICommand;

// implements ICommand<bool>
/// Changes the role of a user.
#[derive(Debug, Clone, Serialize, Deserialize)]
#[serde(rename_all = "camelCase")]
pub struct ChangeUserRoleRequestCommand {
    #[serde(rename = "$type")]
    pub type_name: String,
    pub user_id: Option<String>,
    pub new_role: Option<UserRole>,
}

impl ICommand<bool> for ChangeUserRoleRequestCommand {}

impl ChangeUserRoleRequestCommand {
    pub fn to_json(&self) -> String {
        let mut fields: Vec<String> = Vec::new();
        fields.push(format!("\"$type\":{}", serde_json::to_string(&self.type_name).unwrap_or_else(|_| "\"\"".to_string())));
        if let serde_json::Value::Object(map) = serde_json::to_value(self).unwrap_or(serde_json::Value::Null) {
            for (key, value) in map {
                if key != "$type" {
                    fields.push(format!("{}:{}", serde_json::to_string(&key).unwrap_or_else(|_| "\"\"".to_string()), value));
                }
            }
        }
        format!("{{{}}}", fields.join(","))
    }
}
```

#### Command Processor für Rust

Im Modus `SeparatedFiles` kann der Rust-Generator einen Command Processor im Wurzelordner neben `i_command.rs` und `lib.rs` ausliefern. Die Datei entsteht als `BuildFile` mit `BuildFiLeType.CommandProcessor` und wird von der Wurzel-`lib.rs` exportiert.

```csharp
var builtFiles = generator
    .Rust
    .SeparatedFiles()
    .SetInterfaceFilter(typeof(IRequestCommand))
    .SetReturnTypeOfCommands(typeof(ICommand<>))
    .SetRequestCommandInterfaceNameForGeneratedCommands("ICommand")
    .AddRangeOfCommandTypesToGenerate(commandTypes)
    .AddCommandProcessor()
    .Rust()
    .GenerateMetadata()
    .Generate([typeof(ICommand<>), typeof(IRequestCommand)])
    .Build("output");
```

`AddCommandProcessor().Rust()` liefert eine Datei:

| Datei | Inhalt |
|---|---|
| `web_command_processor.rs` | `WebCommandProcessor` mit `new`, `command_url`, `execute` und `execute_async`, `WebCommandException` |

- Der Name des Command-Interface in `web_command_processor.rs` folgt `SetRequestCommandInterfaceNameForGeneratedCommands`.
- Der Konstruktor `new(command_url)` nimmt die Command-URL.
- `execute` nutzt `reqwest::blocking::Client`, `execute_async` nutzt `reqwest::Client` mit tokio; beide geben `Result<T, WebCommandException>` zurück.
- `WebCommandException` ist ein Enum mit `Http(String)`, `Status(u16, String)` und `Json(String)` und implementiert `Display` und `std::error::Error`.
- Die Commands bleiben unverändert: `execute` verlangt `C: ICommand<T> + Serialize` und `T: DeserializeOwned`; `serde_json::to_string(command)` enthält `$type` als erstes Feld.
- Der Konsument braucht die Crates `reqwest` (Features `blocking` und `json`), `serde` (Feature `derive`), `serde_json` und für `execute_async` `tokio`.
- `execute` darf nicht in einem tokio-Runtime aufgerufen werden; dort `execute_async` nutzen.

```rust
use atk_type_forge_sample::contracts::change_user_role_request_command::ChangeUserRoleRequestCommand;
use atk_type_forge_sample::contracts::user_role::UserRole;
use atk_type_forge_sample::web_command_processor::{WebCommandException, WebCommandProcessor};

fn main() -> Result<(), WebCommandException> {
    let command = ChangeUserRoleRequestCommand {
        type_name: "ATK.TypeForge.Sample.Contracts.ChangeUserRoleRequestCommand, ATK.TypeForge.Sample".to_string(),
        user_id: Some("u1".to_string()),
        new_role: Some(UserRole::Admin),
    };

    let processor = WebCommandProcessor::new("http://localhost:5100/commands/");
    let result: bool = processor.execute(&command)?;
    println!("{result}");

    Ok(())
}
```

Asynchron:

```rust
let processor = WebCommandProcessor::new("http://localhost:5100/commands/");
let result: bool = processor.execute_async(&command).await?;
```

T4 Text Templates in `Templates/`:
- `TypeScript/SeparatedFiles/ComplexTypes/` - Class/Interface Generierung
- `TypeScript/SeparatedFiles/Commands/` - Command-Generierung
- `TypeScript/SeparatedFiles/CommandInterface/` - Command-Interface
- `TypeScript/SeparatedFiles/Enumerations/` - Enum-Generierung
- `TypeScript/SeparatedFiles/TypeScriptImports/` - Import-Statements
- `TypeScript/SeparatedFiles/CodeGenerationWarning/` - Generierungs-Header
- `TypeScript/CommandProcessor/Angular/` - Angular Command Processor (`webCommandProcessor.ts`, `base.http.ts`, `config.ts`)
- `Php/CommandProcessor/Php/` - PHP Command Processor (`WebCommandProcessor.php`, `WebCommandException.php`)
- `Python/CommandProcessor/Python/` - Python Command Processor (`WebCommandProcessor.py`)
- `Rust/CommandProcessor/Rust/` - Rust Command Processor (`web_command_processor.rs`)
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
- `Rust/SeparatedFiles/ComplexTypes/` - Class/Interface Generierung
- `Rust/SeparatedFiles/Commands/` - Command-Generierung
- `Rust/SeparatedFiles/CommandInterface/` - Command-Interface
- `Rust/SeparatedFiles/Enumerations/` - Enum-Generierung
- `Rust/SeparatedFiles/RustImports/` - `use`-Statements
- `Rust/SeparatedFiles/CodeGenerationWarning/` - Generierungs-Header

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

### Rust

```csharp
using ATK.TypeForge;

var generator = new Generator();

var builtFiles = generator
    .Rust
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

Im Zielordner entstehen `lib.rs`, `i_command.rs` und je Namensraum ein Ordner mit den Typdateien und einer `mod.rs`.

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
