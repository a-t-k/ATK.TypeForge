using System;
using ATK.TypeForge.Models;
using ATK.TypeForge.Rendering;

namespace ATK.TypeForge.Tools.GeneratorTypes
{
    public static class InterfaceGeneratorType
    {
        public static GeneratorType Get(Type type, Type returnTypeFilter, ITypeNameResolver typeNameResolver)
        {
            var generatorType = ClassGeneratorType.Get(type, returnTypeFilter, typeNameResolver);
            generatorType.Kind = GeneratorTypeKind.Interface;
            generatorType.Type = type;
            generatorType.Documentation = type.GetDocumentation()?.OnlyDocumentationText();
            return generatorType;
        }
    }
}
