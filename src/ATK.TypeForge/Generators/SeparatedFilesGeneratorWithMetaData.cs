using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ATK.TypeForge.Models;
using ATK.TypeForge.Rendering;
using ATK.TypeForge.Tools;

namespace ATK.TypeForge.Generators
{
    public class SeparatedFilesGeneratorWithMetaData(
        GeneratorType[] metadata,
        TypeFileGenerator typeFileGenerator,
        string requestCommandInterfaceName,
        ILanguageRenderer renderer,
        CommandProcessorOptions commandProcessorOptions = null) : ISeparatedFilesGeneratorWithMetaData
    {
        public ISeparatedFilesGeneratorWithRenderedTypes Generate(List<Type> ignoredCustomerTypes = null)
        {
            string generatedWarning = renderer.RenderWarning();
            string fileHeader = renderer.RenderFileHeader();

            string generatedCommandInterface = renderer.RenderCommandInterface(requestCommandInterfaceName);
            var commandInterfaceFileToSave = new FileMetadata
            {
                FileMetadataType = FileMetadataType.CommandInterface,
                TransformedText = fileHeader + generatedWarning + generatedCommandInterface,
                FilePath = Path.Combine(""),
                FileName = this.GetFileName(requestCommandInterfaceName),
                Name = requestCommandInterfaceName,
                Type = null
            };

            var generatedEnumerations = metadata.Where(x => x.Kind == GeneratorTypeKind.Enum).Select(e =>
            {
                string enumGenerated = renderer.RenderEnum(e);
                string enumName = e.Name;
                return new FileMetadata
                {
                    FileMetadataType = FileMetadataType.Enumeration,
                    TransformedText = fileHeader + renderer.RenderNamespace(e) + generatedWarning + enumGenerated,
                    FilePath = Path.Combine(renderer.RenderNamespacePath(e.Type.Namespace)),
                    FileName = this.GetFileName(enumName),
                    Type = e.Type,
                    Name = enumName
                };
            }).ToArray();

            var generatedCommands = metadata.Where(x => x.Kind == GeneratorTypeKind.CommandClass).Select(c =>
            {
                string name = typeFileGenerator.GetFileNameFromType(c.Type);
                return new FileMetadata
                {
                    FileMetadataType = FileMetadataType.Command,
                    FilePath = Path.Combine(renderer.RenderNamespacePath(c.Type.Namespace)),
                    FileName = this.GetFileName(name),
                    Type = c.Type,
                    Name = name
                };
            }).ToArray();

            var generatedUsedTypes = metadata
                .Where(x => x.Kind is GeneratorTypeKind.Class or GeneratorTypeKind.Interface).Select(c =>
                {
                    string name = typeFileGenerator.GetFileNameFromType(c.Type);
                    return new FileMetadata
                    {
                        FileMetadataType = FileMetadataType.UsedType,
                        Name = name,
                        FilePath = Path.Combine(renderer.RenderNamespacePath(c.Type.Namespace)),
                        FileName = this.GetFileName(name),
                        Type = c.Type
                    };
                }).ToArray();

            var allGeneratedFiles = new List<FileMetadata> { commandInterfaceFileToSave };
            allGeneratedFiles.AddRange(generatedEnumerations);
            allGeneratedFiles.AddRange(generatedCommands);
            allGeneratedFiles.AddRange(generatedUsedTypes);

            if (commandProcessorOptions != null)
            {
                foreach (var commandProcessorFile in renderer.RenderCommandProcessor(commandProcessorOptions,
                             requestCommandInterfaceName))
                {
                    allGeneratedFiles.Add(new FileMetadata
                    {
                        FileMetadataType = FileMetadataType.CommandProcessor,
                        FilePath = Path.Combine(""),
                        FileName = commandProcessorFile.FileName,
                        Name = string.IsNullOrWhiteSpace(commandProcessorFile.TypeName)
                            ? Path.GetFileNameWithoutExtension(commandProcessorFile.FileName)
                            : commandProcessorFile.TypeName,
                        TransformedText = commandProcessorFile.Content,
                        Type = null
                    });
                }
            }

            SeparatedFilesGeneratorWithRenderedTypes.PreventNameCollision(allGeneratedFiles, renderer);

            var filesByType = allGeneratedFiles
                .Where(f => f.Type != null)
                .GroupBy(f => f.Type)
                .ToDictionary(g => g.Key, g => g.First());

            foreach (var command in metadata.Where(x => x.Kind == GeneratorTypeKind.CommandClass))
            {
                var file = filesByType[command.Type];
                string commandGenerated = renderer.RenderCommand(command);
                var dependencies = new TypeDependencyResolver(ignoredCustomerTypes).GetDependencies(command.Type, false);

                var result = dependencies.Select(d => new ImportDependency
                {
                    Name = GetImportName(d.Type),
                    Path = typeFileGenerator.GenerateRelativePath(command.Type.Namespace)
                           + typeFileGenerator.NamespacePath(d.Type)
                           + "/"
                           + GetImportFileName(d.Type, filesByType),
                    Namespace = d.Type.Namespace,
                    CurrentNamespace = command.Type.Namespace,
                    ModuleName = GetImportFileName(d.Type, filesByType),
                    IsSameNamespace = d.Type.Namespace == command.Type.Namespace
                }).ToList();
                result.Add(new ImportDependency
                {
                    Name = requestCommandInterfaceName,
                    Path = typeFileGenerator.GenerateRelativePath(command.Type.Namespace)
                           + Path.GetFileNameWithoutExtension(commandInterfaceFileToSave.FileName),
                    Namespace = string.Empty,
                    CurrentNamespace = command.Type.Namespace,
                    ModuleName = Path.GetFileNameWithoutExtension(commandInterfaceFileToSave.FileName),
                    IsSameNamespace = string.IsNullOrEmpty(command.Type.Namespace)
                });

                string importsGenerated = renderer.RenderImports(result);
                file.TransformedText = fileHeader + renderer.RenderNamespace(command) + generatedWarning
                                       + importsGenerated + commandGenerated;
            }

            foreach (var usedType in metadata.Where(x => x.Kind is GeneratorTypeKind.Class or GeneratorTypeKind.Interface))
            {
                var file = filesByType[usedType.Type];
                string generatedType = usedType.Kind == GeneratorTypeKind.Interface
                    ? renderer.RenderInterface(usedType)
                    : renderer.RenderClass(usedType);
                var dependencies = new TypeDependencyResolver(ignoredCustomerTypes).GetDependencies(usedType.Type, false);

                var result = dependencies.Select(d => new ImportDependency
                {
                    Name = GetImportName(d.Type),
                    Path = typeFileGenerator.GenerateRelativePath(usedType.Type.Namespace)
                           + typeFileGenerator.NamespacePath(d.Type)
                           + "/"
                           + GetImportFileName(d.Type, filesByType),
                    Namespace = d.Type.Namespace,
                    CurrentNamespace = usedType.Type.Namespace,
                    ModuleName = GetImportFileName(d.Type, filesByType),
                    IsSameNamespace = d.Type.Namespace == usedType.Type.Namespace
                });

                string importsGenerated = renderer.RenderImports(result.ToList());
                file.TransformedText = fileHeader + renderer.RenderNamespace(usedType) + generatedWarning
                                       + importsGenerated + generatedType;
            }

            return new SeparatedFilesGeneratorWithRenderedTypes(allGeneratedFiles, renderer);
        }

        private static string GetImportName(Type type) =>
            new TypeFileGenerator().GetFileNameFromType(type);

        private static string GetImportFileName(Type type, Dictionary<Type, FileMetadata> filesByType) =>
            filesByType.TryGetValue(type, out var file)
                ? Path.GetFileNameWithoutExtension(file.FileName)
                : new TypeFileGenerator().GetFileNameFromType(type);

        private string GetFileName(string name) => $"{renderer.GetFileName(name)}{renderer.FileExtension}";
    }
}
