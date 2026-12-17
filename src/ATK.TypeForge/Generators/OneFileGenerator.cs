using System;
using System.Collections.Generic;
using System.Linq;
using ATK.TypeForge.Models;
using ATK.TypeForge.Rendering;
using ATK.TypeForge.Tools;

namespace ATK.TypeForge.Generators
{
    public class OneFileGenerator : IOneFileGenerator
    {
        private readonly List<Type> commandTypesToGenerate = [];
        private readonly List<Type> extraTypesToGenerate = [];
        private readonly ILanguageRenderer renderer;

        private Type interfaceFilterType;
        private Type returnTypeOfCommands;
        private string requestCommandInterfaceName = "ICommand";

        public OneFileGenerator(ILanguageRenderer renderer)
        {
            this.renderer = renderer;
        }

        /// <summary>
        /// Set interface name for commands in a target language.
        /// All generated commands will implement it.
        /// </summary>
        public IOneFileGenerator SetRequestCommandInterfaceNameForGeneratedCommands(
            string requestCommandInterfaceName)
        {
            this.requestCommandInterfaceName = requestCommandInterfaceName?.Trim() ?? "ICommand";
            return this;
        }

        /// <summary>
        /// Set filter of interface.
        /// When interface filter is set, all types will be filtered by interface filter
        /// to get only this types with this interface for generation.
        /// </summary>
        public IOneFileGenerator SetInterfaceFilter(Type interfaceFilterTypeParameter)
        {
            this.interfaceFilterType = interfaceFilterTypeParameter;
            return this;
        }

        /// <summary>
        /// Command has a return type, so it will be set here.
        /// </summary>
        public IOneFileGenerator SetReturnTypeOfCommands(Type returnTypeOfCommandsParameter)
        {
            this.returnTypeOfCommands = returnTypeOfCommandsParameter;
            return this;
        }

        /// <summary>
        /// Add command types to collection that will be generated.
        /// </summary>
        public IOneFileGenerator AddRangeOfCommandTypesToGenerate(
            IEnumerable<Type> commandTypesToGenerateParameter)
        {
            var typesToGenerate = commandTypesToGenerateParameter.Where(t => !t.IsAbstract)
                .Where(t => t.GetInterfaces().Contains(this.interfaceFilterType) && t.IsClass);
            this.commandTypesToGenerate.AddRange(typesToGenerate);
            return this;
        }

        /// <summary>
        /// Add extra types to collection that will be generated.
        /// </summary>
        public IOneFileGenerator AddRangeOfExtraTypesToGenerate(IEnumerable<Type> extraTypesToGenerateParameter)
        {
            this.extraTypesToGenerate.AddRange(extraTypesToGenerateParameter);
            return this;
        }

        public IOneFileGeneratorWithMetaData GenerateMetadata()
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

            var distinctMetadata = typesMetadata.GroupBy(x => x.Type).Select(x => x.First()).ToArray();
            return new OneFileGeneratorWithMetaData(distinctMetadata, this.requestCommandInterfaceName,
                this.renderer);
        }
    }
}
