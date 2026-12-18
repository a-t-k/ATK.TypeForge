using System;
using ATK.TypeForge.Tools;

namespace ATK.TypeForge.Rendering
{
    public class TypeScriptTypeNameResolver : ITypeNameResolver
    {
        public string Resolve(Type type, bool generateNullableTypesAsType = false,
            string replaceTypeNameWithThisName = null) =>
            TypeNameResolver.Resolve(type, generateNullableTypesAsType, replaceTypeNameWithThisName);

        public string ResolveDocType(Type type, bool generateNullableTypesAsType = false,
            string replaceTypeNameWithThisName = null) =>
            TypeNameResolver.Resolve(type, generateNullableTypesAsType, replaceTypeNameWithThisName);
    }
}
