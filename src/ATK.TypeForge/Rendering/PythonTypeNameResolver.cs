using System;
using System.Collections.Generic;
using System.Linq;
using ATK.TypeForge.Tools;

namespace ATK.TypeForge.Rendering
{
    public class PythonTypeNameResolver : ITypeNameResolver
    {
        private static readonly HashSet<Type> intTypes =
        [
            typeof(sbyte), typeof(byte), typeof(short), typeof(ushort), typeof(int), typeof(uint),
            typeof(long), typeof(ulong)
        ];

        private static readonly HashSet<Type> floatTypes =
        [
            typeof(float), typeof(double), typeof(decimal)
        ];

        private static readonly HashSet<Type> stringTypes =
        [
            typeof(char), typeof(string), typeof(Guid), typeof(DateTime),
            typeof(DateOnly), typeof(TimeSpan), typeof(DateTimeOffset)
        ];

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
                if (generateNullableTypesAsType || inner.EndsWith("| None", StringComparison.Ordinal))
                {
                    return inner;
                }

                return inner + " | None";
            }

            if (type.IsArray)
            {
                return "list[" + this.ResolveInternal(type.GetElementType(), generateNullableTypesAsType,
                    replaceTypeNameWithThisName, includeGenericParameterNames) + "]";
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
                    return $"{definitionName}[{definitionArgs}]";
                }

                if (type.GetGenericTypeDefinition() == typeof(Dictionary<,>)
                    || type.GetGenericTypeDefinition() == typeof(IDictionary<,>)
                    || type.GetGenericTypeDefinition() == typeof(IReadOnlyDictionary<,>))
                {
                    var dictionaryArgs = type.GetGenericArguments();
                    return "dict[" + this.ResolveInternal(dictionaryArgs[0], generateNullableTypesAsType,
                        replaceTypeNameWithThisName, includeGenericParameterNames) + ", "
                        + this.ResolveInternal(dictionaryArgs[1], generateNullableTypesAsType,
                            replaceTypeNameWithThisName, includeGenericParameterNames) + "]";
                }

                if (type.IsIEnumerableOfT())
                {
                    return "list[" + this.ResolveInternal(type.GetGenericArguments()[0], generateNullableTypesAsType,
                        replaceTypeNameWithThisName, includeGenericParameterNames) + "]";
                }

                string genericName = string.IsNullOrWhiteSpace(replaceTypeNameWithThisName)
                    ? GetNameFromGenericName(type)
                    : replaceTypeNameWithThisName;
                string genericArgs = string.Join(", ", type.GetGenericArguments().Select(a =>
                    this.ResolveInternal(a, generateNullableTypesAsType, null, includeGenericParameterNames)));
                return $"{genericName}[{genericArgs}]";
            }

            if (intTypes.Contains(type))
            {
                return "int";
            }

            if (floatTypes.Contains(type))
            {
                return "float";
            }

            if (stringTypes.Contains(type))
            {
                return "str";
            }

            if (type == typeof(bool))
            {
                return "bool";
            }

            if (type == typeof(object))
            {
                return "Any";
            }

            return string.IsNullOrWhiteSpace(replaceTypeNameWithThisName)
                ? type.Name
                : replaceTypeNameWithThisName;
        }

        private static string GetNameFromGenericName(Type type) =>
            type.Name.Substring(0, type.Name.IndexOf("`", StringComparison.Ordinal));
    }
}
