using ATK.TypeForge.Models;

namespace ATK.TypeForge.Tests
{
    public class CommandProcessorTests
    {
        [Fact]
        public void AddCommandProcessor_Angular_AddsFilesToRootFolder()
        {
            var result = new Generator()
                .TypeScript
                .SeparatedFiles()
                .SetRequestCommandInterfaceNameForGeneratedCommands("ICommand")
                .SetInterfaceFilter(typeof(IRequestCommand))
                .SetReturnTypeOfCommands(typeof(ICommand<>))
                .AddRangeOfCommandTypesToGenerate([typeof(ChangeUserRoleRequestCommand)])
                .AddCommandProcessor()
                .Angular()
                .GenerateMetadata()
                .Generate([typeof(ICommand<>), typeof(IRequestCommand)])
                .Build("test");

            Assert.Contains(result.BuildFiles, f =>
                f.BuildFiLeType == BuildFiLeType.CommandProcessor && f.Path.EndsWith("webCommandProcessor.ts"));
            Assert.Contains(result.BuildFiles, f =>
                f.BuildFiLeType == BuildFiLeType.CommandProcessor && f.Path.EndsWith("base.http.ts"));
            Assert.Contains(result.BuildFiles, f =>
                f.BuildFiLeType == BuildFiLeType.CommandProcessor && f.Path.EndsWith("config.ts"));
        }

        [Fact]
        public void AddCommandProcessor_UsesConfiguredInterfaceName()
        {
            var result = new Generator()
                .TypeScript
                .SeparatedFiles()
                .SetRequestCommandInterfaceNameForGeneratedCommands("IMyCommand")
                .SetInterfaceFilter(typeof(IRequestCommand))
                .SetReturnTypeOfCommands(typeof(ICommand<>))
                .AddRangeOfCommandTypesToGenerate([typeof(ChangeUserRoleRequestCommand)])
                .AddCommandProcessor()
                .Angular()
                .GenerateMetadata()
                .Generate([typeof(ICommand<>), typeof(IRequestCommand)])
                .Build("test");

            string commandProcessor = result.BuildFiles
                .Single(f => f.Path.EndsWith("webCommandProcessor.ts")).Content;
            Assert.Contains("import { IMyCommand } from './IMyCommand';", commandProcessor);
            Assert.Contains("async executeAsync<T>(command: IMyCommand<T>): Promise<T>", commandProcessor);
        }

        [Fact]
        public void AddCommandProcessor_ConfigReadsCommandUrlAtRuntime()
        {
            var result = new Generator()
                .TypeScript
                .SeparatedFiles()
                .SetRequestCommandInterfaceNameForGeneratedCommands("ICommand")
                .SetInterfaceFilter(typeof(IRequestCommand))
                .SetReturnTypeOfCommands(typeof(ICommand<>))
                .AddRangeOfCommandTypesToGenerate([typeof(ChangeUserRoleRequestCommand)])
                .AddCommandProcessor()
                .Angular()
                .GenerateMetadata()
                .Generate([typeof(ICommand<>), typeof(IRequestCommand)])
                .Build("test");

            string config = result.BuildFiles.Single(f => f.Path.EndsWith("config.ts")).Content;
            Assert.Contains("export interface AppSettings {", config);
            Assert.Contains("commandUrl: string;", config);
            Assert.Contains("export class AppConfig {", config);
            Assert.Contains("async load(url: string): Promise<void>", config);
            Assert.Contains("export function provideAppConfig(url = 'assets/config.json')", config);
            Assert.DoesNotContain("environment", config);
        }

        [Fact]
        public void AddCommandProcessor_React_AddsFilesToRootFolder()
        {
            var result = new Generator()
                .TypeScript
                .SeparatedFiles()
                .SetRequestCommandInterfaceNameForGeneratedCommands("ICommand")
                .SetInterfaceFilter(typeof(IRequestCommand))
                .SetReturnTypeOfCommands(typeof(ICommand<>))
                .AddRangeOfCommandTypesToGenerate([typeof(ChangeUserRoleRequestCommand)])
                .AddCommandProcessor()
                .React()
                .GenerateMetadata()
                .Generate([typeof(ICommand<>), typeof(IRequestCommand)])
                .Build("test");

            Assert.Contains(result.BuildFiles, f =>
                f.BuildFiLeType == BuildFiLeType.CommandProcessor && f.Path.EndsWith("webCommandProcessor.ts"));
            Assert.Contains(result.BuildFiles, f =>
                f.BuildFiLeType == BuildFiLeType.CommandProcessor && f.Path.EndsWith("config.ts"));
            Assert.Contains(result.BuildFiles, f =>
                f.BuildFiLeType == BuildFiLeType.CommandProcessor && f.Path.EndsWith("useWebCommand.ts"));
            Assert.DoesNotContain(result.BuildFiles, f => f.Path.EndsWith("base.http.ts"));
        }

        [Fact]
        public void AddCommandProcessor_React_UsesConfiguredInterfaceName()
        {
            var result = new Generator()
                .TypeScript
                .SeparatedFiles()
                .SetRequestCommandInterfaceNameForGeneratedCommands("IMyCommand")
                .SetInterfaceFilter(typeof(IRequestCommand))
                .SetReturnTypeOfCommands(typeof(ICommand<>))
                .AddRangeOfCommandTypesToGenerate([typeof(ChangeUserRoleRequestCommand)])
                .AddCommandProcessor()
                .React()
                .GenerateMetadata()
                .Generate([typeof(ICommand<>), typeof(IRequestCommand)])
                .Build("test");

            string commandProcessor = result.BuildFiles
                .Single(f => f.Path.EndsWith("webCommandProcessor.ts")).Content;
            Assert.Contains("import { IMyCommand } from './IMyCommand';", commandProcessor);
            Assert.Contains("async executeAsync<T>(command: IMyCommand<T>): Promise<T>", commandProcessor);

            string hook = result.BuildFiles
                .Single(f => f.Path.EndsWith("useWebCommand.ts")).Content;
            Assert.Contains("import { IMyCommand } from './IMyCommand';", hook);
            Assert.Contains("async function executeAsync<T>(command: IMyCommand<T>): Promise<T | undefined>", hook);
        }

        [Fact]
        public void AddCommandProcessor_React_ConfigSupportsModuleAndProvider()
        {
            var result = new Generator()
                .TypeScript
                .SeparatedFiles()
                .SetRequestCommandInterfaceNameForGeneratedCommands("ICommand")
                .SetInterfaceFilter(typeof(IRequestCommand))
                .SetReturnTypeOfCommands(typeof(ICommand<>))
                .AddRangeOfCommandTypesToGenerate([typeof(ChangeUserRoleRequestCommand)])
                .AddCommandProcessor()
                .React()
                .GenerateMetadata()
                .Generate([typeof(ICommand<>), typeof(IRequestCommand)])
                .Build("test");

            string config = result.BuildFiles.Single(f => f.Path.EndsWith("config.ts")).Content;
            Assert.Contains("export interface CommandSettings {", config);
            Assert.Contains("commandUrl: string;", config);
            Assert.Contains("export function configureCommands(next: Partial<CommandSettings>): void", config);
            Assert.Contains("export function getCommandUrl(): string", config);
            Assert.Contains("export async function loadCommandConfig(url = 'assets/config.json'): Promise<void>", config);
            Assert.DoesNotContain("environment", config);

            string hook = result.BuildFiles.Single(f => f.Path.EndsWith("useWebCommand.ts")).Content;
            Assert.Contains("export function CommandProvider(", hook);
            Assert.Contains("export function useWebCommandProcessor(): WebCommandProcessor", hook);
            Assert.Contains("export function useWebCommand()", hook);
        }

        [Fact]
        public void AddCommandProcessor_React_UsesFetchByDefaultAndOptionalClient()
        {
            var result = new Generator()
                .TypeScript
                .SeparatedFiles()
                .SetRequestCommandInterfaceNameForGeneratedCommands("ICommand")
                .SetInterfaceFilter(typeof(IRequestCommand))
                .SetReturnTypeOfCommands(typeof(ICommand<>))
                .AddRangeOfCommandTypesToGenerate([typeof(ChangeUserRoleRequestCommand)])
                .AddCommandProcessor()
                .React()
                .GenerateMetadata()
                .Generate([typeof(ICommand<>), typeof(IRequestCommand)])
                .Build("test");

            string commandProcessor = result.BuildFiles
                .Single(f => f.Path.EndsWith("webCommandProcessor.ts")).Content;
            Assert.Contains("export interface WebCommandHttpClient {", commandProcessor);
            Assert.Contains("constructor(httpClient?: WebCommandHttpClient)", commandProcessor);
            Assert.Contains("await fetch(url, { method: 'POST', headers, body })", commandProcessor);
            Assert.Contains("this.httpClient.post(url, body, headers)", commandProcessor);
            Assert.Contains("export interface WebCommandError extends Error {", commandProcessor);
            Assert.Contains("error.status = status;", commandProcessor);
            Assert.Contains("error.body = text;", commandProcessor);
            Assert.DoesNotContain("WebCommandException", commandProcessor);
        }

        [Fact]
        public void AddCommandProcessor_React_IndexExportsCommandProcessorFiles()
        {
            var result = new Generator()
                .TypeScript
                .SeparatedFiles()
                .SetRequestCommandInterfaceNameForGeneratedCommands("ICommand")
                .SetInterfaceFilter(typeof(IRequestCommand))
                .SetReturnTypeOfCommands(typeof(ICommand<>))
                .AddRangeOfCommandTypesToGenerate([typeof(ChangeUserRoleRequestCommand)])
                .AddCommandProcessor()
                .React()
                .GenerateMetadata()
                .Generate([typeof(ICommand<>), typeof(IRequestCommand)])
                .Build("test");

            string index = result.BuildFiles
                .Single(f => f.Path == Path.Combine("test", "index.ts")).Content;
            Assert.Contains("export * from \"./webCommandProcessor\";", index);
            Assert.Contains("export * from \"./config\";", index);
            Assert.Contains("export * from \"./useWebCommand\";", index);
        }

        [Fact]
        public void AddCommandProcessor_Php_AddsFilesToRootFolder()
        {
            var result = new Generator()
                .Php
                .SeparatedFiles()
                .SetRequestCommandInterfaceNameForGeneratedCommands("ICommand")
                .SetInterfaceFilter(typeof(IRequestCommand))
                .SetReturnTypeOfCommands(typeof(ICommand<>))
                .AddRangeOfCommandTypesToGenerate([typeof(ChangeUserRoleRequestCommand)])
                .AddCommandProcessor()
                .Php()
                .GenerateMetadata()
                .Generate([typeof(ICommand<>), typeof(IRequestCommand)])
                .Build("test");

            Assert.Contains(result.BuildFiles, f =>
                f.BuildFiLeType == BuildFiLeType.CommandProcessor && f.Path.EndsWith("WebCommandProcessor.php"));
            Assert.Contains(result.BuildFiles, f =>
                f.BuildFiLeType == BuildFiLeType.CommandProcessor && f.Path.EndsWith("WebCommandException.php"));
        }

        [Fact]
        public void AddCommandProcessor_Php_UsesConfiguredInterfaceName()
        {
            var result = new Generator()
                .Php
                .SeparatedFiles()
                .SetRequestCommandInterfaceNameForGeneratedCommands("IMyCommand")
                .SetInterfaceFilter(typeof(IRequestCommand))
                .SetReturnTypeOfCommands(typeof(ICommand<>))
                .AddRangeOfCommandTypesToGenerate([typeof(ChangeUserRoleRequestCommand)])
                .AddCommandProcessor()
                .Php()
                .GenerateMetadata()
                .Generate([typeof(ICommand<>), typeof(IRequestCommand)])
                .Build("test");

            string commandProcessor = result.BuildFiles
                .Single(f => f.Path.EndsWith("WebCommandProcessor.php")).Content;
            Assert.Contains("public function execute(IMyCommand $command): mixed", commandProcessor);
            Assert.Contains("@param IMyCommand<TResult> $command", commandProcessor);
        }

        [Fact]
        public void AddCommandProcessor_Php_UsesCurlByDefaultAndPsr18Optionally()
        {
            var result = new Generator()
                .Php
                .SeparatedFiles()
                .SetRequestCommandInterfaceNameForGeneratedCommands("ICommand")
                .SetInterfaceFilter(typeof(IRequestCommand))
                .SetReturnTypeOfCommands(typeof(ICommand<>))
                .AddRangeOfCommandTypesToGenerate([typeof(ChangeUserRoleRequestCommand)])
                .AddCommandProcessor()
                .Php()
                .GenerateMetadata()
                .Generate([typeof(ICommand<>), typeof(IRequestCommand)])
                .Build("test");

            string commandProcessor = result.BuildFiles
                .Single(f => f.Path.EndsWith("WebCommandProcessor.php")).Content;
            Assert.Contains("curl_init($this->commandUrl)", commandProcessor);
            Assert.Contains("CURLOPT_POSTFIELDS", commandProcessor);
            Assert.Contains("private readonly ?object $httpClient = null,", commandProcessor);
            Assert.Contains("private function executeWithPsr18(string $body): mixed", commandProcessor);
            Assert.Contains("->sendRequest($request)", commandProcessor);
            Assert.Contains("declare(strict_types=1);", commandProcessor);
        }

        [Fact]
        public void AddCommandProcessor_Php_IndexRequiresCommandProcessorFiles()
        {
            var result = new Generator()
                .Php
                .SeparatedFiles()
                .SetRequestCommandInterfaceNameForGeneratedCommands("ICommand")
                .SetInterfaceFilter(typeof(IRequestCommand))
                .SetReturnTypeOfCommands(typeof(ICommand<>))
                .AddRangeOfCommandTypesToGenerate([typeof(ChangeUserRoleRequestCommand)])
                .AddCommandProcessor()
                .Php()
                .GenerateMetadata()
                .Generate([typeof(ICommand<>), typeof(IRequestCommand)])
                .Build("test");

            string index = result.BuildFiles
                .Single(f => f.Path == Path.Combine("test", "index.php")).Content;
            Assert.Contains("require_once __DIR__ . '/WebCommandProcessor.php';", index);
            Assert.Contains("require_once __DIR__ . '/WebCommandException.php';", index);
        }

        [Fact]
        public void AddCommandProcessor_Python_AddsFileToRootFolder()
        {
            var result = new Generator()
                .Python
                .SeparatedFiles()
                .SetRequestCommandInterfaceNameForGeneratedCommands("ICommand")
                .SetInterfaceFilter(typeof(IRequestCommand))
                .SetReturnTypeOfCommands(typeof(ICommand<>))
                .AddRangeOfCommandTypesToGenerate([typeof(ChangeUserRoleRequestCommand)])
                .AddCommandProcessor()
                .Python()
                .GenerateMetadata()
                .Generate([typeof(ICommand<>), typeof(IRequestCommand)])
                .Build("test");

            Assert.Contains(result.BuildFiles, f =>
                f.BuildFiLeType == BuildFiLeType.CommandProcessor && f.Path.EndsWith("WebCommandProcessor.py"));
        }

        [Fact]
        public void AddCommandProcessor_Python_UsesConfiguredInterfaceName()
        {
            var result = new Generator()
                .Python
                .SeparatedFiles()
                .SetRequestCommandInterfaceNameForGeneratedCommands("IMyCommand")
                .SetInterfaceFilter(typeof(IRequestCommand))
                .SetReturnTypeOfCommands(typeof(ICommand<>))
                .AddRangeOfCommandTypesToGenerate([typeof(ChangeUserRoleRequestCommand)])
                .AddCommandProcessor()
                .Python()
                .GenerateMetadata()
                .Generate([typeof(ICommand<>), typeof(IRequestCommand)])
                .Build("test");

            string commandProcessor = result.BuildFiles
                .Single(f => f.Path.EndsWith("WebCommandProcessor.py")).Content;
            Assert.Contains("from .IMyCommand import IMyCommand", commandProcessor);
            Assert.Contains("def execute(self, command: IMyCommand[TResult]) -> TResult:", commandProcessor);
        }

        [Fact]
        public void AddCommandProcessor_Python_UsesUrllibByDefaultAndOptionalClient()
        {
            var result = new Generator()
                .Python
                .SeparatedFiles()
                .SetRequestCommandInterfaceNameForGeneratedCommands("ICommand")
                .SetInterfaceFilter(typeof(IRequestCommand))
                .SetReturnTypeOfCommands(typeof(ICommand<>))
                .AddRangeOfCommandTypesToGenerate([typeof(ChangeUserRoleRequestCommand)])
                .AddCommandProcessor()
                .Python()
                .GenerateMetadata()
                .Generate([typeof(ICommand<>), typeof(IRequestCommand)])
                .Build("test");

            string commandProcessor = result.BuildFiles
                .Single(f => f.Path.EndsWith("WebCommandProcessor.py")).Content;
            Assert.Contains("import urllib.request", commandProcessor);
            Assert.Contains("urllib.request.Request(", commandProcessor);
            Assert.Contains("http_client: HttpClient | AsyncHttpClient | None = None", commandProcessor);
            Assert.Contains("async def execute_async(self, command: ICommand[TResult]) -> TResult:", commandProcessor);
            Assert.Contains("class WebCommandException(Exception):", commandProcessor);
            Assert.Contains("json.dumps(command.to_dict())", commandProcessor);
        }

        [Fact]
        public void AddCommandProcessor_Python_IndexExportsCommandProcessor()
        {
            var result = new Generator()
                .Python
                .SeparatedFiles()
                .SetRequestCommandInterfaceNameForGeneratedCommands("ICommand")
                .SetInterfaceFilter(typeof(IRequestCommand))
                .SetReturnTypeOfCommands(typeof(ICommand<>))
                .AddRangeOfCommandTypesToGenerate([typeof(ChangeUserRoleRequestCommand)])
                .AddCommandProcessor()
                .Python()
                .GenerateMetadata()
                .Generate([typeof(ICommand<>), typeof(IRequestCommand)])
                .Build("test");

            string index = result.BuildFiles
                .Single(f => f.Path == Path.Combine("test", "__init__.py")).Content;
            Assert.Contains("from .WebCommandProcessor import WebCommandProcessor", index);
        }

        [Fact]
        public void AddCommandProcessor_Rust_AddsFileToRootFolder()
        {
            var result = new Generator()
                .Rust
                .SeparatedFiles()
                .SetRequestCommandInterfaceNameForGeneratedCommands("ICommand")
                .SetInterfaceFilter(typeof(IRequestCommand))
                .SetReturnTypeOfCommands(typeof(ICommand<>))
                .AddRangeOfCommandTypesToGenerate([typeof(ChangeUserRoleRequestCommand)])
                .AddCommandProcessor()
                .Rust()
                .GenerateMetadata()
                .Generate([typeof(ICommand<>), typeof(IRequestCommand)])
                .Build("test");

            Assert.Contains(result.BuildFiles, f =>
                f.BuildFiLeType == BuildFiLeType.CommandProcessor && f.Path.EndsWith("web_command_processor.rs"));
        }

        [Fact]
        public void AddCommandProcessor_Rust_UsesConfiguredInterfaceName()
        {
            var result = new Generator()
                .Rust
                .SeparatedFiles()
                .SetRequestCommandInterfaceNameForGeneratedCommands("IMyCommand")
                .SetInterfaceFilter(typeof(IRequestCommand))
                .SetReturnTypeOfCommands(typeof(ICommand<>))
                .AddRangeOfCommandTypesToGenerate([typeof(ChangeUserRoleRequestCommand)])
                .AddCommandProcessor()
                .Rust()
                .GenerateMetadata()
                .Generate([typeof(ICommand<>), typeof(IRequestCommand)])
                .Build("test");

            string commandProcessor = result.BuildFiles
                .Single(f => f.Path.EndsWith("web_command_processor.rs")).Content;
            Assert.Contains("use crate::i_my_command::IMyCommand;", commandProcessor);
            Assert.Contains("C: IMyCommand<T> + Serialize,", commandProcessor);
        }

        [Fact]
        public void AddCommandProcessor_Rust_UsesReqwestAndResult()
        {
            var result = new Generator()
                .Rust
                .SeparatedFiles()
                .SetRequestCommandInterfaceNameForGeneratedCommands("ICommand")
                .SetInterfaceFilter(typeof(IRequestCommand))
                .SetReturnTypeOfCommands(typeof(ICommand<>))
                .AddRangeOfCommandTypesToGenerate([typeof(ChangeUserRoleRequestCommand)])
                .AddCommandProcessor()
                .Rust()
                .GenerateMetadata()
                .Generate([typeof(ICommand<>), typeof(IRequestCommand)])
                .Build("test");

            string commandProcessor = result.BuildFiles
                .Single(f => f.Path.EndsWith("web_command_processor.rs")).Content;
            Assert.Contains("pub enum WebCommandException {", commandProcessor);
            Assert.Contains("impl std::error::Error for WebCommandException {}", commandProcessor);
            Assert.Contains("pub fn execute<T, C>(&self, command: &C) -> Result<T, WebCommandException>", commandProcessor);
            Assert.Contains("pub async fn execute_async<T, C>(&self, command: &C) -> Result<T, WebCommandException>", commandProcessor);
            Assert.Contains("reqwest::blocking::Client::new()", commandProcessor);
            Assert.Contains("reqwest::Client::new()", commandProcessor);
            Assert.Contains("serde_json::to_string(command)", commandProcessor);
        }

        [Fact]
        public void AddCommandProcessor_Rust_IndexExportsCommandProcessorType()
        {
            var result = new Generator()
                .Rust
                .SeparatedFiles()
                .SetRequestCommandInterfaceNameForGeneratedCommands("ICommand")
                .SetInterfaceFilter(typeof(IRequestCommand))
                .SetReturnTypeOfCommands(typeof(ICommand<>))
                .AddRangeOfCommandTypesToGenerate([typeof(ChangeUserRoleRequestCommand)])
                .AddCommandProcessor()
                .Rust()
                .GenerateMetadata()
                .Generate([typeof(ICommand<>), typeof(IRequestCommand)])
                .Build("test");

            string index = result.BuildFiles
                .Single(f => f.BuildFiLeType == BuildFiLeType.IndexFile).Content;
            Assert.Contains("pub mod web_command_processor;", index);
            Assert.Contains("pub use web_command_processor::WebCommandProcessor;", index);
        }
    }
}
