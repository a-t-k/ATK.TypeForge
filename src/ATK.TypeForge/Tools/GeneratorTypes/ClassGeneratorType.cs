using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using ATK.TypeForge.Models;
using ATK.TypeForge.Rendering;

namespace ATK.TypeForge.Tools.GeneratorTypes
{
    public static class ClassGeneratorType
    {
        public static GeneratorType Get(Type type, Type returnTypeFilter, ITypeNameResolver typeNameResolver)
        {
            string name = typeNameResolver.Resolve(type);
            var generatorType = new GeneratorType
            {
                Name = name,
                Type = type,
                Kind = GeneratorTypeKind.Class,
                ImplementsInterfaceTypeNames = GetInterfaceNames(type, typeNameResolver),
                BaseTypeName = GetBaseName(type, typeNameResolver),
                BaseTypeDocName = GetBaseDocName(type, typeNameResolver),
                Members = GetMember(type, typeNameResolver),
                TypeNameForJsonDeserialization = GetTypeForJsonDeserialization(type),
                Documentation = type.GetDocumentation()?.OnlyDocumentationText()
            };
            return generatorType;
        }

        public static GeneratorType GetCommand(Type type, ITypeNameResolver typeNameResolver,
            Type implementOnlyThisInterfaceWhenExists = null,
            string replaceInterfaceNameWithThisOne = null)
        {
            string name = typeNameResolver.Resolve(type);
            var generatorType = new GeneratorType
            {
                Name = name,
                Type = type,
                Kind = GeneratorTypeKind.CommandClass,
                ImplementsInterfaceTypeNames =
                    GetInterfaceNames(type, typeNameResolver, implementOnlyThisInterfaceWhenExists,
                        replaceInterfaceNameWithThisOne),
                BaseTypeName = GetBaseName(type, typeNameResolver),
                BaseTypeDocName = GetBaseDocName(type, typeNameResolver),
                Members = GetMember(type, typeNameResolver),
                TypeNameForJsonDeserialization = GetTypeForJsonDeserialization(type),
                Documentation = type.GetDocumentation()?.OnlyDocumentationText()
            };

            return generatorType;
        }

        private static string[] GetInterfaceNames(Type type, ITypeNameResolver typeNameResolver,
            Type implementOnlyThisInterfaceWhenExists = null,
            string replaceInterfaceNameWithThisName = null)
        {
            if (implementOnlyThisInterfaceWhenExists is not null)
            {
                var explicitType = type.GetInterfaces().FirstOrDefault(i =>
                {
                    if (i.IsGenericType)
                    {
                        return i.GetGenericTypeDefinition() == implementOnlyThisInterfaceWhenExists;
                    }

                    return i == implementOnlyThisInterfaceWhenExists;
                });

                if (explicitType is not null)
                {
                    string genericNameResult =
                        typeNameResolver.ResolveDocType(explicitType, false, replaceInterfaceNameWithThisName);
                    return [genericNameResult];
                }
            }

            return type.GetInterfaces()
                .Where(i => i.Namespace?.StartsWith("System") != true)
                .Select(i =>
                {
                    if (!i.IsGenericType)
                    {
                        return i.Name;
                    }

                    // name is generic. we get generic types
                    return typeNameResolver.ResolveDocType(i);
                }).ToArray();
        }

        private static string GetBaseName(Type type, ITypeNameResolver typeNameResolver)
        {
            string baseName = string.Empty;
            var baseType = type.BaseType;
            if (baseType != null && baseType != typeof(object) && baseType != typeof(ValueType))
            {
                baseName = typeNameResolver.Resolve(baseType);
            }

            return baseName;
        }

        private static string GetBaseDocName(Type type, ITypeNameResolver typeNameResolver)
        {
            string baseName = string.Empty;
            var baseType = type.BaseType;
            if (baseType != null && baseType != typeof(object) && baseType != typeof(ValueType))
            {
                baseName = typeNameResolver.ResolveDocType(baseType);
            }

            return baseName;
        }

        private static List<GeneratorMember> GetMember(Type type, ITypeNameResolver typeNameResolver)
        {
            var nullabilityContext = new NullabilityInfoContext();
            return type.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
                .Select(p =>
                {
                    var generatorMember = new GeneratorMember { Name = p.Name, Type = p.PropertyType };

                    string propertyGenericTypeName = typeNameResolver.Resolve(p.PropertyType);
                    generatorMember.PropertyTypeName = propertyGenericTypeName;
                    generatorMember.PropertyDocTypeName = typeNameResolver.ResolveDocType(p.PropertyType);

                    var nullability = nullabilityContext.Create(p);
                    generatorMember.IsNullable = nullability.ReadState == NullabilityState.Nullable
                                                 || nullability.WriteState == NullabilityState.Nullable;
                    return generatorMember;
                }).ToList();
        }


        private static string GetTypeForJsonDeserialization(Type type)
        {
            string result = $"{type.Namespace}.{type.Name}, {type.Assembly.GetName().Name}";
            return result;
        }
    }
}
