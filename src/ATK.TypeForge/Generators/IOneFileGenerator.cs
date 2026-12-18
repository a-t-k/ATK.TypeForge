using System;
using System.Collections.Generic;
using System.IO;

namespace ATK.TypeForge.Generators
{
    public interface IOneFileGenerator
    {
        IOneFileGenerator SetRequestCommandInterfaceNameForGeneratedCommands(string requestCommandInterfaceName);

        IOneFileGenerator SetInterfaceFilter(Type interfaceFilterTypeParameter);

        IOneFileGenerator SetReturnTypeOfCommands(Type returnTypeOfCommandsParameter);

        IOneFileGenerator AddRangeOfCommandTypesToGenerate(IEnumerable<Type> commandTypesToGenerateParameter);

        IOneFileGenerator AddRangeOfExtraTypesToGenerate(IEnumerable<Type> extraTypesToGenerateParameter);

        IOneFileGeneratorWithMetaData GenerateMetadata();
    }

    public interface IOneFileGeneratorWithMetaData
    {
        string TransformedText { get; }

        IOneFileGeneratorWithMetaData GenerateString();

        IOneFileGeneratorWithMetaData Save(DirectoryInfo directory, string fileName);

        BuildedZipFile ToZip(string fileName);
    }
}
