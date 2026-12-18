# TypeScript

TypeScript output of ATK.TypeForge. The generator produces `interface` and `enum` declarations, commands with `$type` and a framework specific command processor for Angular and React.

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

## Command Processor for Angular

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
- The command URL is read at runtime from a configuration in Angular; the generator does not decide an environment. `provideAppConfig(url)` loads the JSON file during app initialization (`provideAppInitializer`), the default URL is `assets/config.json`.
- The configuration file contains `{ "commandUrl": "..." }`; the value can also be set directly with `AppConfig.set({ commandUrl: '...' })`.
- `provideAppConfig('assets/config.json')`, `BaseHttp`, `WebCommandProcessor` and `{ provide: Window, useValue: window }` are registered in `app.config.ts`.
- `AddCommandProcessor()` throws `NotSupportedException` for renderers without command processor support.

### Setup

The generated files are placed in a folder of choice, for example `src/app/modules/shared/services/commands/ui`. The command URL is configured at runtime, so the same build runs against different backends.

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

## Command Processor for React

In `SeparatedFiles` mode the TypeScript generator can deliver a React command processor in the root folder next to `ICommand.ts` and `api.ts`. The files are generated as `BuildFile` with `BuildFiLeType.CommandProcessor` and are exported by the root `index.ts`.

```csharp
var builtFiles = generator
    .TypeScript
    .SeparatedFiles()
    .SetInterfaceFilter(typeof(IRequestCommand))
    .SetReturnTypeOfCommands(typeof(ICommand<>))
    .SetRequestCommandInterfaceNameForGeneratedCommands("ICommand")
    .AddRangeOfCommandTypesToGenerate(commandTypes)
    .AddCommandProcessor()
    .React()
    .GenerateMetadata()
    .Generate([typeof(ICommand<>), typeof(IRequestCommand)])
    .Build("output");
```

`AddCommandProcessor().React()` delivers three files:

| File | Content |
|---|---|
| `webCommandProcessor.ts` | `WebCommandProcessor` with `execute`, `executeAsync`, `executeAsyncBackend`, `init`, `doDownload`, `b64toBlob` and `fileToBase64`, `WebCommandHttpClient` and `WebCommandError` |
| `config.ts` | `CommandSettings` with `commandUrl`, `configureCommands(next)`, `getCommandUrl()` and `loadCommandConfig(url)` |
| `useWebCommand.ts` | `CommandProvider`, `useWebCommandProcessor()` and `useWebCommand()` with `executeAsync`, `loading` and `error` |

- The command interface name in `webCommandProcessor.ts` and `useWebCommand.ts` follows `SetRequestCommandInterfaceNameForGeneratedCommands`.
- Without a client `executeAsync` uses `fetch`; the constructor accepts an optional `WebCommandHttpClient` with `post(url, body, headers)`.
- The command URL is read at runtime from `configureCommands(...)`, `loadCommandConfig(url)` or the `CommandProvider` context; the generator does not decide an environment.
- Errors are `Error` instances with `status` and `body`; the interface `WebCommandError` extends `Error`. There is no `WebCommandException` class.
- `AddCommandProcessor()` throws `NotSupportedException` for renderers without command processor support.

### Setup

The generated files are placed in a folder of choice, for example `src/commands/ui`. The command URL is configured at runtime, so the same build runs against different backends.

`src/main.tsx`:

```tsx
import { configureCommands } from './commands/ui';

configureCommands({ commandUrl: 'http://localhost:5100/commands/' });
```

Or loaded from a JSON file before the app renders:

```tsx
import { loadCommandConfig } from './commands/ui';

await loadCommandConfig('/config.json');
```

Or provided through the context:

```tsx
import { CommandProvider } from './commands/ui';

<CommandProvider commandUrl="http://localhost:5100/commands/">
  <App />
</CommandProvider>
```

### Executing a command in a component

```tsx
import { useState } from 'react';
import {
  ChangeUserRoleRequestCommand,
  UserRole,
  WebCommandProcessor,
} from './commands/ui';

const processor = new WebCommandProcessor();

export function UserRoleButton() {
  const [error, setError] = useState<string | null>(null);

  async function changeRole() {
    const command = processor.init(ChangeUserRoleRequestCommand, {
      userId: 'u1',
      newRole: UserRole.Admin,
    });

    try {
      const result = await processor.executeAsync<boolean>(command);
      if (!result) {
        setError('The role could not be changed.');
      }
    } catch (e) {
      setError(e instanceof Error ? e.message : 'Unknown error');
    }
  }

  return (
    <>
      <button type="button" onClick={changeRole}>Make admin</button>
      {error && <p role="alert">{error}</p>}
    </>
  );
}
```

With the hook:

```tsx
import { useWebCommand } from './commands/ui';

const { executeAsync, loading, error } = useWebCommand();
```

`init` creates the command instance and sets `$type`; `executeAsync` sends `JSON.stringify(command)` to the command URL and resolves with the return type of the command (`boolean` here). The request body contains `$type` as the first field, so the C# model binder can deserialize the command.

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
- `TypeScript/CommandProcessor/React/` - React command processor (`webCommandProcessor.ts`, `config.ts`, `useWebCommand.ts`)
