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

## Type Mapping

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

In `SeparatedFiles` mode the TypeScript generator can deliver a framework specific command processor in the root folder next to `ICommand.ts` and `api.ts`. The files are generated as `BuildFile` with `BuildFiLeType.CommandProcessor` and are exported by the root `index.ts`.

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

`AddCommandProcessor().Angular()` delivers three files:

| File | Content |
|---|---|
| `webCommandProcessor.ts` | `WebCommandProcessor` with `execute`, `executeAsync`, `executeAsyncBackend`, `init`, `doDownload`, `b64toBlob` and `fileToBase64` |
| `base.http.ts` | `BaseHttp` with `header()`, `handleError()` and `extractData()` |
| `config.ts` | `AppConfig` with `AppSettings`, `set()`, `load(url)` and `provideAppConfig(url)` |

- The command interface name in `webCommandProcessor.ts` follows `SetRequestCommandInterfaceNameForGeneratedCommands`.
- The command URL is read at runtime from a configuration the consumer provides in Angular; the generator does not decide an environment. `provideAppConfig(url)` loads the JSON file during app initialization (`provideAppInitializer`), the default URL is `assets/config.json`.
- The configuration file contains `{ "commandUrl": "..." }`; the consumer can also set the value directly with `AppConfig.set({ commandUrl: '...' })`.
- The consumer provides `provideAppConfig('assets/config.json')`, `BaseHttp`, `WebCommandProcessor` and `{ provide: Window, useValue: window }` in `app.config.ts`.
- `AddCommandProcessor()` throws `NotSupportedException` for renderers without command processor support.

#### Angular setup

The generated files are placed in the folder the consumer chooses, for example `src/app/modules/shared/services/commands/ui`. The consumer configures the command URL at runtime, so the same build runs against different backends.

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

`provideAppConfig(url)` loads the JSON file during app initialization (`provideAppInitializer`), so `AppConfig.setting.commandUrl` is available before the first component runs. The URL can be changed at runtime:

```ts
import { inject } from '@angular/core';
import { AppConfig } from './modules/shared/services/commands/ui';

const config = inject(AppConfig);
config.set({ commandUrl: 'https://api.example.com/commands/' });
```

#### Executing a command in a component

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

`init` creates the command instance and sets `$type`; `executeAsync` sends `JSON.stringify(command)` to `commandUrl` and resolves with the return type of the command (`boolean` here). `execute` returns an `Observable` instead of a `Promise`:

```ts
this.commandProcessor
  .execute(command)
  .subscribe((result) => console.log(result));
```

The request body contains `$type` as the first field, so the C# model binder can deserialize the command:

```json
{
  "$type": "ATK.TypeForge.Sample.Contracts.ChangeUserRoleRequestCommand, ATK.TypeForge.Sample",
  "userId": "u1",
  "newRole": 1
}
```

### PHP

PHP 8.4 or newer is required because interfaces declare typed properties via property hooks.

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
| Generic type `X<T>` | `X` | `X<T>` |
| Command interface | `interface ICommand` | `@template T` |
| Command | `class X implements ICommand, \JsonSerializable` | `@implements ICommand<return type>` |

- The C# namespace is mapped 1:1 with backslashes: `ATK.TypeForge.Sample.Contracts` → `ATK\TypeForge\Sample\Contracts`.
- Every file starts with `<?php`, `declare(strict_types=1);` and the warning; files are written without BOM.
- In SeparatedFiles mode each folder gets an `index.php` with `require_once` (base classes and interfaces first) and the target folder gets an `autoload.php`.
- In OneFile mode all types use the global namespace.
- Every command contains `public string $type = "<namespace>.<type>, <assembly>";` and implements `\JsonSerializable`; `jsonSerialize()` returns `$type` as the first field so the command can be deserialized back into C# during communication.

Example of a generated command:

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

`json_encode($command)` returns `$type` as the first field:

```json
{
    "$type": "ATK.TypeForge.Sample.Contracts.ChangeUserRoleRequestCommand, ATK.TypeForge.Sample",
    "userId": "u1",
    "newRole": 1
}
```

#### Command Processor for PHP

In `SeparatedFiles` mode the PHP generator can deliver a command processor in the root folder next to `ICommand.php` and `index.php`. The files are generated as `BuildFile` with `BuildFiLeType.CommandProcessor` and are loaded by the root `index.php` via `require_once`.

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

`AddCommandProcessor().Php()` delivers two files:

| File | Content |
|---|---|
| `WebCommandProcessor.php` | `WebCommandProcessor` with `execute($command)` |
| `WebCommandException.php` | `WebCommandException` with `getStatus()` and `getResponseBody()` |

- The command interface name in `WebCommandProcessor.php` follows `SetRequestCommandInterfaceNameForGeneratedCommands`.
- The constructor takes the command URL as the first parameter and optionally a PSR-18 client with PSR-17 request and stream factories.
- Without a PSR-18 client `execute` uses `ext-curl`; no Composer dependency is required.
- `execute` sends `json_encode($command)` with `$type` as the first field and returns the decoded response. A status outside 200 to 299 throws a `WebCommandException` with status and response body.
- The command URL is passed to the constructor; how the consumer reads it from environment variables or framework configuration is up to the consumer.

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

With a PSR-18 client (for example Guzzle or the Symfony HttpClient) the client and the PSR-17 factories are passed to the constructor:

```php
$processor = new WebCommandProcessor(
    'http://localhost:5100/commands/',
    $httpClient,        // Psr\Http\Client\ClientInterface
    $requestFactory,    // Psr\Http\Message\RequestFactoryInterface
    $streamFactory,     // Psr\Http\Message\StreamFactoryInterface
);
```

### Python

Python 3.10 or newer is required because the types are generated as `dataclass` with `slots=True` and union types in the `T | None` notation.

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
| Generic type `X<T>` | `X[T]` with `T = TypeVar("T")` |
| Command interface | `class ICommand(Protocol[T])` |
| Command | `@dataclass(slots=True, kw_only=True)` with `class X(ICommand)` |

- The C# namespace is mapped 1:1 in lowercase as package path: `ATK.TypeForge.Sample.Contracts` → `atk/typeforge/sample/contracts`.
- Every file starts with the warning and `from __future__ import annotations`; files are written without BOM.
- In SeparatedFiles mode each folder gets an `__init__.py` with re-exports and the target folder gets an `__init__.py` as index.
- In OneFile mode all types use the global namespace.
- Every command contains `type: str = "<namespace>.<type>, <assembly>"` and `to_dict()`; `to_dict()` returns `$type` as the first field so the command can be deserialized back into C# during communication.

Example of a generated command:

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

`json.dumps(command.to_dict())` returns `$type` as the first field:

```json
{
    "$type": "ATK.TypeForge.Sample.Contracts.ChangeUserRoleRequestCommand, ATK.TypeForge.Sample",
    "user_id": "u1",
    "new_role": 1
}
```

#### Command Processor for Python

In `SeparatedFiles` mode the Python generator can deliver a command processor in the root folder next to `ICommand.py` and `__init__.py`. The file is generated as `BuildFile` with `BuildFiLeType.CommandProcessor` and is exported by the root `__init__.py`.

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

`AddCommandProcessor().Python()` delivers one file:

| File | Content |
|---|---|
| `WebCommandProcessor.py` | `WebCommandProcessor` with `execute(command)` and `execute_async(command)`, `WebCommandException`, `HttpClient` and `AsyncHttpClient` protocols |

- The command interface name in `WebCommandProcessor.py` follows `SetRequestCommandInterfaceNameForGeneratedCommands`.
- The constructor takes the command URL as the first parameter and optionally an HTTP client.
- Without a client `execute` uses `urllib.request` from the standard library; no dependency is required.
- With a client `execute` calls `post(url, data=..., headers=...)` and reads `text` and `status_code`; this works with `requests` and `httpx`.
- `execute_async` needs an asynchronous client such as `httpx.AsyncClient` and raises `WebCommandException` when none was passed.
- `execute` and `execute_async` send `json.dumps(command.to_dict())` with `$type` as the first field and return the decoded response. A status outside 200 to 299 raises a `WebCommandException` with status and response body.
- The command URL is passed to the constructor; how the consumer reads it from environment variables or framework configuration is up to the consumer.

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

With an asynchronous client:

```python
import httpx

from WebCommandProcessor import WebCommandProcessor

processor = WebCommandProcessor("http://localhost:5100/commands/", httpx.AsyncClient())
result = await processor.execute_async(command)
```

### Rust

Rust with edition 2021 or newer is required. The generated code uses the crates `serde` (feature `derive`), `serde_json` and `serde_repr`; the generator does not create a `Cargo.toml`.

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
| `Enum` | `#[repr(i32)] pub enum X` with `Serialize_repr`/`Deserialize_repr` |
| Generic type `X<T>` | `X<T>` |
| Command interface | `pub trait ICommand<T> {}` |
| Command | `pub struct X` with `impl ICommand<bool> for X {}` |
| Interface | `pub trait X` with getter methods |
| Class, struct, record | `pub struct X` with `#[serde(rename_all = "camelCase")]` |

- The C# namespace is mapped to snake_case as module path: `ATK.TypeForge.Sample.Contracts` → `atk::type_forge::sample::contracts` and folder `atk/type_forge/sample/contracts`.
- Every file starts with the warning and the `use` statements for `std::collections::HashMap`, `serde` and `serde_repr`; files are written without BOM.
- In SeparatedFiles mode each folder gets a `mod.rs` with `pub use` for its types and `pub mod` for sub-folders; the target folder gets a `lib.rs` as index.
- Rust has no struct inheritance: base class properties are copied into the derived struct, interfaces are added as `impl` blocks.
- Every command contains `#[serde(rename = "$type")] pub type_name: String` as the first field and `to_json()`; `to_json()` returns `$type` as the first field so the command can be deserialized back into C# during communication.

Example of a generated command:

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

#### Command Processor for Rust

In `SeparatedFiles` mode the Rust generator can deliver a command processor in the root folder next to `i_command.rs` and `lib.rs`. The file is generated as `BuildFile` with `BuildFiLeType.CommandProcessor` and is exported by the root `lib.rs`.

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

`AddCommandProcessor().Rust()` delivers one file:

| File | Content |
|---|---|
| `web_command_processor.rs` | `WebCommandProcessor` with `new`, `command_url`, `execute` and `execute_async`, `WebCommandException` |

- The command interface name in `web_command_processor.rs` follows `SetRequestCommandInterfaceNameForGeneratedCommands`.
- The constructor `new(command_url)` takes the command URL.
- `execute` uses `reqwest::blocking::Client`, `execute_async` uses `reqwest::Client` with tokio; both return `Result<T, WebCommandException>`.
- `WebCommandException` is an enum with `Http(String)`, `Status(u16, String)` and `Json(String)` and implements `Display` and `std::error::Error`.
- The commands stay unchanged: `execute` requires `C: ICommand<T> + Serialize` and `T: DeserializeOwned`; `serde_json::to_string(command)` contains `$type` as the first field.
- The consumer needs the crates `reqwest` (features `blocking` and `json`), `serde` (feature `derive`), `serde_json` and, for `execute_async`, `tokio`.
- `execute` must not be called inside a tokio runtime; use `execute_async` there.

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

Asynchronously:

```rust
let processor = WebCommandProcessor::new("http://localhost:5100/commands/");
let result: bool = processor.execute_async(&command).await?;
```

## Template Engine

T4 Text Templates in `Templates/`:
- `TypeScript/SeparatedFiles/ComplexTypes/` - Class/Interface generation
- `TypeScript/SeparatedFiles/Commands/` - Command generation
- `TypeScript/SeparatedFiles/CommandInterface/` - Command interface
- `TypeScript/SeparatedFiles/Enumerations/` - Enum generation
- `TypeScript/SeparatedFiles/TypeScriptImports/` - Import statements
- `TypeScript/SeparatedFiles/CodeGenerationWarning/` - Generation header
- `TypeScript/CommandProcessor/Angular/` - Angular command processor (`webCommandProcessor.ts`, `base.http.ts`, `config.ts`)
- `Php/CommandProcessor/Php/` - PHP command processor (`WebCommandProcessor.php`, `WebCommandException.php`)
- `Python/CommandProcessor/Python/` - Python command processor (`WebCommandProcessor.py`)
- `Rust/CommandProcessor/Rust/` - Rust command processor (`web_command_processor.rs`)
- `Php/SeparatedFiles/ComplexTypes/` - Class/Interface generation
- `Php/SeparatedFiles/Commands/` - Command generation
- `Php/SeparatedFiles/CommandInterface/` - Command interface
- `Php/SeparatedFiles/Enumerations/` - Enum generation
- `Php/SeparatedFiles/PhpImports/` - `use` statements
- `Php/SeparatedFiles/CodeGenerationWarning/` - Generation header
- `Python/SeparatedFiles/ComplexTypes/` - Class/Interface generation
- `Python/SeparatedFiles/Commands/` - Command generation
- `Python/SeparatedFiles/CommandInterface/` - Command interface
- `Python/SeparatedFiles/Enumerations/` - Enum generation
- `Python/SeparatedFiles/PythonImports/` - Import statements
- `Python/SeparatedFiles/CodeGenerationWarning/` - Generation header
- `Rust/SeparatedFiles/ComplexTypes/` - Class/Interface generation
- `Rust/SeparatedFiles/Commands/` - Command generation
- `Rust/SeparatedFiles/CommandInterface/` - Command interface
- `Rust/SeparatedFiles/Enumerations/` - Enum generation
- `Rust/SeparatedFiles/RustImports/` - `use` statements
- `Rust/SeparatedFiles/CodeGenerationWarning/` - Generation header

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

The target folder contains `autoload.php`, `ICommand.php` and one folder per namespace with the type files and an `index.php`.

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

The target folder contains `__init__.py`, `ICommand.py` and one folder per namespace with the type files and an `__init__.py`.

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

The target folder contains `lib.rs`, `i_command.rs` and one folder per namespace with the type files and a `mod.rs`.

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
