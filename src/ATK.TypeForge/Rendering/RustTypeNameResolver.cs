using System;
using System.Collections.Generic;
using System.Linq;
using ATK.TypeForge.Tools;

namespace ATK.TypeForge.Rendering
{
    public class RustTypeNameResolver : ITypeNameResolver
    {
        private static readonly Dictionary<Type, string> primitiveTypes = new()
        {
            [typeof(sbyte)] = "i8",
            [typeof(byte)] = "u8",
            [typeof(short)] = "i16",
            [typeof(ushort)] = "u16",
            [typeof(int)] = "i32",
            [typeof(uint)] = "u32",
            [typeof(long)] = "i64",
            [typeof(ulong)] = "u64",
            [typeof(float)] = "f32",
            [typeof(double)] = "f64",
            [typeof(decimal)] = "f64",
            [typeof(bool)] = "bool",
            [typeof(char)] = "String",
            [typeof(string)] = "String",
            [typeof(Guid)] = "String",
            [typeof(DateTime)] = "String",
            [typeof(DateOnly)] = "String",
            [typeof(TimeSpan)] = "String",
            [typeof(DateTimeOffset)] = "String",
            [typeof(object)] = "serde_json::Value",
        };

        public string Resolve(Type type, bool generateNullableTypesAsType = false,
            string replaceTypeNameWithThisName = null) =>
            this.ResolveInternal(type, generateNullableTypesAsType, replaceTypeNameWithThisName, false);

        public string ResolveDocType(Type type, bool generateNullableTypesAsType = false,
            string replaceTypeNameWithThisName = null) =>
            this.ResolveInternal(type, generateNullableTypesAsType, replaceTypeNameWithThisName, true);

        private string ResolveInternal(Type type, bool generateNullableTypesAsType,
            string replaceTypeNameWithThisName, bool includeGenericParameterNames)
        {
            if (type is null)
            {
                return string.Empty;
            }

            if (type.IsGenericParameter)
            {
                return type.Name;
            }

            if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Nullable<>))
            {
                var underlying = Nullable.GetUnderlyingType(type);
                string inner = this.ResolveInternal(underlying, generateNullableTypesAsType,
                    replaceTypeNameWithThisName, includeGenericParameterNames);
                if (generateNullableTypesAsType || inner.StartsWith("Option<", StringComparison.Ordinal))
                {
                    return inner;
                }

                return "Option<" + inner + ">";
            }

            if (type.IsArray)
            {
                return "Vec<" + this.ResolveInternal(type.GetElementType(), generateNullableTypesAsType,
                    replaceTypeNameWithThisName, includeGenericParameterNames) + ">";
            }

            if (type.IsGenericType)
            {
                if (type.IsGenericTypeDefinition)
                {
                    string definitionName = string.IsNullOrWhiteSpace(replaceTypeNameWithThisName)
                        ? GetNameFromGenericName(type)
                        : replaceTypeNameWithThisName;
                    if (!includeGenericParameterNames)
                    {
                        return definitionName;
                    }

                    string definitionArgs = string.Join(", ", type.GetGenericArguments().Select(a => a.Name));
                    return $"{definitionName}<{definitionArgs}>";
                }

                if (type.GetGenericTypeDefinition() == typeof(Dictionary<,>)
                    || type.GetGenericTypeDefinition() == typeof(IDictionary<,>)
                    || type.GetGenericTypeDefinition() == typeof(IReadOnlyDictionary<,>))
                {
                    var dictionaryArgs = type.GetGenericArguments();
                    return "HashMap<" + this.ResolveInternal(dictionaryArgs[0], generateNullableTypesAsType,
                        replaceTypeNameWithThisName, includeGenericParameterNames) + ", "
                        + this.ResolveInternal(dictionaryArgs[1], generateNullableTypesAsType,
                            replaceTypeNameWithThisName, includeGenericParameterNames) + ">";
                }

                if (type.IsIEnumerableOfT())
                {
                    return "Vec<" + this.ResolveInternal(type.GetGenericArguments()[0], generateNullableTypesAsType,
                        replaceTypeNameWithThisName, includeGenericParameterNames) + ">";
                }

                string genericName = string.IsNullOrWhiteSpace(replaceTypeNameWithThisName)
                    ? GetNameFromGenericName(type)
                    : replaceTypeNameWithThisName;
                string genericArgs = string.Join(", ", type.GetGenericArguments().Select(a =>
                    this.ResolveInternal(a, generateNullableTypesAsType, null, includeGenericParameterNames)));
                return $"{genericName}<{genericArgs}>";
            }

            if (primitiveTypes.TryGetValue(type, out string primitive))
            {
                return primitive;
            }

            return string.IsNullOrWhiteSpace(replaceTypeNameWithThisName)
                ? type.Name
                : replaceTypeNameWithThisName;
        }

        private static string GetNameFromGenericName(Type type) =>
            type.Name.Substring(0, type.Name.IndexOf("`", StringComparison.Ordinal));
    }
}
