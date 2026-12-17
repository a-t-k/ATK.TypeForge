using System;

namespace ATK.TypeForge.Rendering
{
    public interface ITypeNameResolver
    {
        string Resolve(Type type, bool generateNullableTypesAsType = false,
            string replaceTypeNameWithThisName = null);
    }
}
