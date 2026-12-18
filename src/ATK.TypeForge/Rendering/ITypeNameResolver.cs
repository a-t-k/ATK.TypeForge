using System;

namespace ATK.TypeForge.Rendering
{
    public interface ITypeNameResolver
    {
        string Resolve(Type type, bool generateNullableTypesAsType = false,
            string replaceTypeNameWithThisName = null);

        string ResolveDocType(Type type, bool generateNullableTypesAsType = false,
            string replaceTypeNameWithThisName = null) =>
            Resolve(type, generateNullableTypesAsType, replaceTypeNameWithThisName);
    }
}
