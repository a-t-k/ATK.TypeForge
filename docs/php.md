# PHP

PHP output of ATK.TypeForge. The generator produces classes, interfaces, enums and commands with `$type` and a command processor with `ext-curl` or an optional PSR-18 client.

PHP 8.4 or newer is required because interfaces declare typed properties via property hooks.

## Type Mapping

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

## Command Processor for PHP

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

## API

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

## Templates

T4 Text Templates in `Templates/`:
- `Php/SeparatedFiles/ComplexTypes/` - Class/Interface generation
- `Php/SeparatedFiles/Commands/` - Command generation
- `Php/SeparatedFiles/CommandInterface/` - Command interface
- `Php/SeparatedFiles/Enumerations/` - Enum generation
- `Php/SeparatedFiles/PhpImports/` - `use` statements
- `Php/SeparatedFiles/CodeGenerationWarning/` - Generation header
