using System;
using System.Collections.Generic;
using System.Reflection;

namespace ATK.TypeForge.Rendering
{
    /// <summary>
    /// Collects the properties of a type including the inherited ones, because Rust has no struct inheritance.
    /// </summary>
    public static class RustMemberResolver
    {
        public static List<(string Name, string TypeName)> GetAllMembers(Type type) =>
            GetAllMembers(type, null);

        private static List<(string Name, string TypeName)> GetAllMembers(Type type,
            Dictionary<string, string> substitutions)
        {
            var result = new List<(string Name, string TypeName)>();
            if (type == null)
            {
                return result;
            }

            if (type.IsInterface)
            {
                foreach (var baseInterface in type.GetInterfaces())
                {
                    result.AddRange(GetAllMembers(baseInterface, substitutions));
                }
            }
            else
            {
                var baseType = type.BaseType;
                if (baseType != null && baseType != typeof(object) && baseType != typeof(ValueType))
                {
                    var baseSubstitutions = new Dictionary<string, string>();
                    if (baseType.IsGenericType)
                    {
                        var args = baseType.GetGenericArguments();
                        var definitionArgs = baseType.GetGenericTypeDefinition().GetGenericArguments();
                        for (int i = 0; i < definitionArgs.Length && i < args.Length; i++)
                        {
                            baseSubstitutions[definitionArgs[i].Name] = ResolveTypeName(args[i], substitutions);
                        }
                    }

                    result.AddRange(GetAllMembers(baseType, baseSubstitutions));
                }
            }

            var nullabilityContext = new NullabilityInfoContext();
            foreach (var property in type.GetProperties(BindingFlags.Public | BindingFlags.Instance |
                                                        BindingFlags.DeclaredOnly))
            {
                var nullability = nullabilityContext.Create(property);
                bool isNullable = nullability.ReadState == NullabilityState.Nullable
                                  || nullability.WriteState == NullabilityState.Nullable;
                string typeName = ResolveTypeName(property.PropertyType, substitutions);
                if (isNullable && !typeName.StartsWith("Option<", StringComparison.Ordinal))
                {
                    typeName = "Option<" + typeName + ">";
                }

                result.Add((property.Name, typeName));
            }

            return result;
        }

        private static string ResolveTypeName(Type type, Dictionary<string, string> substitutions)
        {
            if (type.IsGenericParameter && substitutions != null &&
                substitutions.TryGetValue(type.Name, out string mapped))
            {
                return mapped;
            }

            return new RustTypeNameResolver().Resolve(type);
        }
    }
}
