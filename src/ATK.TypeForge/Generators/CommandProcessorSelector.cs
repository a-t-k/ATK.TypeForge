using ATK.TypeForge.Models;

namespace ATK.TypeForge.Generators
{
    public class CommandProcessorSelector(SeparatedFilesGenerator generator) : ICommandProcessorSelector
    {
        public ISeparatedFilesGenerator Angular() =>
            generator.SetCommandProcessorOptions(new CommandProcessorOptions
            {
                Framework = CommandProcessorFramework.Angular
            });

        public ISeparatedFilesGenerator React() =>
            generator.SetCommandProcessorOptions(new CommandProcessorOptions
            {
                Framework = CommandProcessorFramework.React
            });

        public ISeparatedFilesGenerator Php() =>
            generator.SetCommandProcessorOptions(new CommandProcessorOptions
            {
                Framework = CommandProcessorFramework.Php
            });

        public ISeparatedFilesGenerator Python() =>
            generator.SetCommandProcessorOptions(new CommandProcessorOptions
            {
                Framework = CommandProcessorFramework.Python
            });

        public ISeparatedFilesGenerator Rust() =>
            generator.SetCommandProcessorOptions(new CommandProcessorOptions
            {
                Framework = CommandProcessorFramework.Rust
            });
    }
}