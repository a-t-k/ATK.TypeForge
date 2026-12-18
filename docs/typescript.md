# TypeScript

TypeScript output of ATK.TypeForge. The generator produces `interface` and `enum` declarations, commands with `$type` and a framework specific command processor for Angular.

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

## Command Processor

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

### Angular setup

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

### Executing a command in a component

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

## Templates

T4 Text Templates in `Templates/`:
- `TypeScript/SeparatedFiles/ComplexTypes/` - Class/Interface generation
- `TypeScript/SeparatedFiles/Commands/` - Command generation
- `TypeScript/SeparatedFiles/CommandInterface/` - Command interface
- `TypeScript/SeparatedFiles/Enumerations/` - Enum generation
- `TypeScript/SeparatedFiles/TypeScriptImports/` - Import statements
- `TypeScript/SeparatedFiles/CodeGenerationWarning/` - Generation header
- `TypeScript/CommandProcessor/Angular/` - Angular command processor (`webCommandProcessor.ts`, `base.http.ts`, `config.ts`)
