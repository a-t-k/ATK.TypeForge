using System;
using ATK.TypeForge.Models;

namespace ATK.TypeForge.Tools.GeneratorTypes
{
    public static class InterfaceGeneratorType
    {
        public static GeneratorType Get(Type type, Type returnTypeFilter)
        {
            var generatorType = ClassGeneratorType.Get(type, returnTypeFilter);
            generatorType.Kind = GeneratorTypeKind.Interface;
            generatorType.Type = type;
            generatorType.Documentation = type.GetDocumentation()?.OnlyDocumentationText();
            return generatorType;
        }
    }
}
