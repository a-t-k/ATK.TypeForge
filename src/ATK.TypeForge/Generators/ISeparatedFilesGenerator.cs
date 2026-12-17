using System;
using System.Collections.Generic;

namespace ATK.TypeForge.Generators
{
    public interface ISeparatedFilesGenerator
    {
        ISeparatedFilesGenerator SetRequestCommandInterfaceNameForGeneratedCommands(string requestCommandInterfaceName);

        ISeparatedFilesGenerator SetInterfaceFilter(Type interfaceFilterTypeParameter);

        ISeparatedFilesGenerator SetReturnTypeOfCommands(Type returnTypeOfCommandsParameter);

        ISeparatedFilesGenerator AddRangeOfCommandTypesToGenerate(IEnumerable<Type> commandTypesToGenerateParameter);

        ISeparatedFilesGenerator AddRangeOfExtraTypesToGenerate(IEnumerable<Type> extraTypesToGenerateParameter);

        ISeparatedFilesGeneratorWithMetaData GenerateMetadata();
    }

    public interface ISeparatedFilesGeneratorWithMetaData
    {
        ISeparatedFilesGeneratorWithRenderedTypes Generate(List<Type> ignoredCustomerTypes = null);
    }

    public interface ISeparatedFilesGeneratorWithRenderedTypes
    {
        BuildedSeparatedFiles Build(string outputDirectory);
    }
}
