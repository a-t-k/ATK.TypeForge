# PHP

PHP-Ausgabe von ATK.TypeForge. Der Generator erzeugt Klassen, Interfaces, Enums und Commands mit `$type` und einen Command Processor mit `ext-curl` oder optionalem PSR-18-Client.

PHP 8.4 oder neuer wird vorausgesetzt, weil Interfaces typisierte Eigenschaften über Property Hooks deklarieren.

## Typ-Mapping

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

## Command Processor für PHP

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

Im Zielordner entstehen `autoload.php`, `ICommand.php` und je Namensraum ein Ordner mit den Typdateien und einer `index.php`.

## Templates

T4 Text Templates in `Templates/`:
- `Php/SeparatedFiles/ComplexTypes/` - Class/Interface Generierung
- `Php/SeparatedFiles/Commands/` - Command-Generierung
- `Php/SeparatedFiles/CommandInterface/` - Command-Interface
- `Php/SeparatedFiles/Enumerations/` - Enum-Generierung
- `Php/SeparatedFiles/PhpImports/` - `use`-Statements
- `Php/SeparatedFiles/CodeGenerationWarning/` - Generierungs-Header
