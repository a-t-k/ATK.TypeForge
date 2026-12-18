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
        public void AddCommandProcessor_OnPhp_ThrowsNotSupportedException()
        {
            var generator = new Generator()
                .Php
                .SeparatedFiles();

            Assert.Throws<NotSupportedException>(() => generator.AddCommandProcessor());
        }

        [Fact]
        public void AddCommandProcessor_OnPython_ThrowsNotSupportedException()
        {
            var generator = new Generator()
                .Python
                .SeparatedFiles();

            Assert.Throws<NotSupportedException>(() => generator.AddCommandProcessor());
        }

        [Fact]
        public void AddCommandProcessor_OnRust_ThrowsNotSupportedException()
        {
            var generator = new Generator()
                .Rust
                .SeparatedFiles();

            Assert.Throws<NotSupportedException>(() => generator.AddCommandProcessor());
        }
    }
}
