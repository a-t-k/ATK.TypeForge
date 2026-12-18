using System;
using System.Collections.Generic;
using System.Linq;
using ATK.TypeForge.Models;
using ATK.TypeForge.Rendering;
using ATK.TypeForge.Tools;

namespace ATK.TypeForge.Generators
{
    public class SeparatedFilesGenerator : ISeparatedFilesGenerator
    {
        private readonly List<Type> commandTypesToGenerate = [];
        private readonly List<Type> extraTypesToGenerate = [];
        private readonly TypeFileGenerator typeFileGenerator;
        private readonly ILanguageRenderer renderer;

        private Type interfaceFilterType;
        private Type returnTypeOfCommands;
        private string requestCommandInterfaceName = "ICommand";
        private CommandProcessorOptions commandProcessorOptions;

        public SeparatedFilesGenerator(ILanguageRenderer renderer)
        {
            this.renderer = renderer;
            this.typeFileGenerator = new TypeFileGenerator();
        }

        public ISeparatedFilesGenerator SetRequestCommandInterfaceNameForGeneratedCommands(
            string requestCommandInterfaceName)
        {
            this.requestCommandInterfaceName = requestCommandInterfaceName?.Trim() ?? "ICommand";
            return this;
        }

        public ISeparatedFilesGenerator SetInterfaceFilter(Type interfaceFilterTypeParameter)
        {
            this.interfaceFilterType = interfaceFilterTypeParameter;
            return this;
        }

        public ISeparatedFilesGenerator SetReturnTypeOfCommands(Type returnTypeOfCommandsParameter)
        {
            this.returnTypeOfCommands = returnTypeOfCommandsParameter;
            return this;
        }

        public ISeparatedFilesGenerator AddRangeOfCommandTypesToGenerate(
            IEnumerable<Type> commandTypesToGenerateParameter)
        {
            var typesToGenerate = commandTypesToGenerateParameter.Where(t => !t.IsAbstract)
                .Where(t => t.GetInterfaces().Contains(this.interfaceFilterType) && t.IsClass);
            this.commandTypesToGenerate.AddRange(typesToGenerate);
            return this;
        }

        public ISeparatedFilesGenerator AddRangeOfExtraTypesToGenerate(IEnumerable<Type> extraTypesToGenerateParameter)
        {
            this.extraTypesToGenerate.AddRange(extraTypesToGenerateParameter);
            return this;
        }

        public ICommandProcessorSelector AddCommandProcessor()
        {
            if (!this.renderer.SupportsCommandProcessor)
            {
                throw new NotSupportedException(
                    $"The renderer {this.renderer.GetType().Name} does not support a command processor.");
            }

            return new CommandProcessorSelector(this);
        }

        internal ISeparatedFilesGenerator SetCommandProcessorOptions(CommandProcessorOptions options)
        {
            this.commandProcessorOptions = options;
            return this;
        }

        public ISeparatedFilesGeneratorWithMetaData GenerateMetadata()
        {
            var typesMetadata = new List<GeneratorType>();
            var dependencyResolver = new TypeDependencyResolver([this.returnTypeOfCommands, this.interfaceFilterType]);
            var allDependencies =
                dependencyResolver.GetAllDependencies(this.commandTypesToGenerate.Concat(this.extraTypesToGenerate)
                    .ToArray());

            this.extraTypesToGenerate.AddRange(allDependencies.Select(x => x.Value));

            var generatedCommands = MetadataHelper.GetMetadataForCommands(this.commandTypesToGenerate,
                this.interfaceFilterType,
                this.returnTypeOfCommands,
                this.requestCommandInterfaceName,
                this.renderer.TypeNameResolver);

            var extraTypesMetadata = MetadataHelper.GetGeneratorTypesMetadata(this.extraTypesToGenerate,
                this.renderer.TypeNameResolver);

            typesMetadata.AddRange(generatedCommands);
            typesMetadata.AddRange(extraTypesMetadata);

            var distinctMetadata = typesMetadata.GroupBy(x => x.Type.FullName).Select(x => x.First()).ToArray();
            return new SeparatedFilesGeneratorWithMetaData(distinctMetadata, this.typeFileGenerator,
                this.requestCommandInterfaceName, this.renderer, this.commandProcessorOptions);
        }
    }
}
