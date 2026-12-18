using System;
using System.Collections.Generic;
using System.Linq;
using ATK.TypeForge.Tools;

namespace ATK.TypeForge.Rendering
{
    public class PhpTypeNameResolver : ITypeNameResolver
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
            string replaceTypeNameWithThisName = null)
        {
            if (type is null)
            {
                return string.Empty;
            }

            if (type.IsGenericParameter)
            {
                return "mixed";
            }

            if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Nullable<>))
            {
                var underlying = Nullable.GetUnderlyingType(type);
                string inner = Resolve(underlying, generateNullableTypesAsType, replaceTypeNameWithThisName);
                if (inner == "mixed" || inner.StartsWith("?"))
                {
                    return inner;
                }

                return generateNullableTypesAsType ? inner : "?" + inner;
            }

            if (type.IsArray)
            {
                return "array";
            }

            if (type.IsGenericType)
            {
                if (type.IsGenericTypeDefinition)
                {
                    return string.IsNullOrWhiteSpace(replaceTypeNameWithThisName)
                        ? GetNameFromGenericName(type)
                        : replaceTypeNameWithThisName;
                }

                if (type.GetGenericTypeDefinition() == typeof(Dictionary<,>)
                    || type.GetGenericTypeDefinition() == typeof(IDictionary<,>)
                    || type.GetGenericTypeDefinition() == typeof(IReadOnlyDictionary<,>)
                    || type.IsIEnumerableOfT())
                {
                    return "array";
                }

                return string.IsNullOrWhiteSpace(replaceTypeNameWithThisName)
                    ? GetNameFromGenericName(type)
                    : replaceTypeNameWithThisName;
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
                return "string";
            }

            if (type == typeof(bool))
            {
                return "bool";
            }

            if (type == typeof(object))
            {
                return "mixed";
            }

            return string.IsNullOrWhiteSpace(replaceTypeNameWithThisName)
                ? type.Name
                : replaceTypeNameWithThisName;
        }

        public string ResolveDocType(Type type, bool generateNullableTypesAsType = false,
            string replaceTypeNameWithThisName = null)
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
                string inner = ResolveDocType(underlying, generateNullableTypesAsType, replaceTypeNameWithThisName);
                if (inner == "mixed" || inner.EndsWith("|null", StringComparison.Ordinal))
                {
                    return inner;
                }

                return inner + "|null";
            }

            if (type.IsArray)
            {
                return ResolveDocType(type.GetElementType(), generateNullableTypesAsType,
                    replaceTypeNameWithThisName) + "[]";
            }

            if (type.IsGenericType)
            {
                if (type.IsGenericTypeDefinition)
                {
                    string definitionName = string.IsNullOrWhiteSpace(replaceTypeNameWithThisName)
                        ? GetNameFromGenericName(type)
                        : replaceTypeNameWithThisName;
                    string definitionArgs = string.Join(", ", type.GetGenericArguments().Select(a => a.Name));
                    return $"{definitionName}<{definitionArgs}>";
                }

                if (type.GetGenericTypeDefinition() == typeof(Dictionary<,>)
                    || type.GetGenericTypeDefinition() == typeof(IDictionary<,>)
                    || type.GetGenericTypeDefinition() == typeof(IReadOnlyDictionary<,>))
                {
                    var dictionaryArgs = type.GetGenericArguments();
                    return $"array<{ResolveDocType(dictionaryArgs[0])}, {ResolveDocType(dictionaryArgs[1])}>";
                }

                if (type.IsIEnumerableOfT())
                {
                    return ResolveDocType(type.GetGenericArguments()[0]) + "[]";
                }

                string genericName = string.IsNullOrWhiteSpace(replaceTypeNameWithThisName)
                    ? GetNameFromGenericName(type)
                    : replaceTypeNameWithThisName;
                string genericArgs = string.Join(", ", type.GetGenericArguments().Select(a => ResolveDocType(a)));
                return $"{genericName}<{genericArgs}>";
            }

            return Resolve(type, generateNullableTypesAsType, replaceTypeNameWithThisName);
        }

        private static string GetNameFromGenericName(Type type) =>
            type.Name.Substring(0, type.Name.IndexOf("`", StringComparison.Ordinal));
    }
}
