# TypeScript

TypeScript-Ausgabe von ATK.TypeForge. Der Generator erzeugt `interface`- und `enum`-Deklarationen, Commands mit `$type` und einen frameworkspezifischen Command Processor für Angular.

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

## Command Processor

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

### Einrichtung in Angular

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

### Command in einer Komponente ausführen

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
- `TypeScript/SeparatedFiles/ComplexTypes/` - Class/Interface Generierung
- `TypeScript/SeparatedFiles/Commands/` - Command-Generierung
- `TypeScript/SeparatedFiles/CommandInterface/` - Command-Interface
- `TypeScript/SeparatedFiles/Enumerations/` - Enum-Generierung
- `TypeScript/SeparatedFiles/TypeScriptImports/` - Import-Statements
- `TypeScript/SeparatedFiles/CodeGenerationWarning/` - Generierungs-Header
- `TypeScript/CommandProcessor/Angular/` - Angular Command Processor (`webCommandProcessor.ts`, `base.http.ts`, `config.ts`)
