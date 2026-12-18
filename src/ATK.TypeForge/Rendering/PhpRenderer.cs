using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using ATK.TypeForge.Models;
using ATK.TypeForge.Templates.Php.CommandProcessor.Php;
using ATK.TypeForge.Templates.Php.SeparatedFiles.CodeGenerationWarning;
using ATK.TypeForge.Templates.Php.SeparatedFiles.CommandInterface;
using ATK.TypeForge.Templates.Php.SeparatedFiles.Commands;
using ATK.TypeForge.Templates.Php.SeparatedFiles.ComplexTypes;
using ATK.TypeForge.Templates.Php.SeparatedFiles.Enumerations;
using ATK.TypeForge.Templates.Php.SeparatedFiles.PhpImports;

namespace ATK.TypeForge.Rendering
{
    public class PhpRenderer : ILanguageRenderer
    {
        public string FileExtension => ".php";

        public Encoding FileEncoding => new UTF8Encoding(false);

        public string FolderExportFileName => "index";

        public string IndexFileName => "autoload";

        public ITypeNameResolver TypeNameResolver { get; } = new PhpTypeNameResolver();

        public string RenderFileHeader() => "<?php\n\ndeclare(strict_types=1);\n\n";

        public string RenderWarning() => new CodeGenerationWarning().TransformText();

        public string RenderNamespace(GeneratorType type)
        {
            string ns = type?.Type?.Namespace;
            if (string.IsNullOrWhiteSpace(ns))
            {
                return string.Empty;
            }

            return $"namespace {ns.Replace('.', '\\')};\n\n";
        }

        public string RenderNamespacePath(string namespaceName) =>
            namespaceName?.Replace('.', '/') ?? string.Empty;

        public string RenderCommandInterface(string interfaceName) =>
            new CommandInterface { RequestCommandInterfaceName = interfaceName }.TransformText().Trim();

        public string RenderEnum(GeneratorType type) =>
            new EnumPhpGenerator { TypeToGenerate = type }.TransformText().Trim();

        public string RenderCommand(GeneratorType type) =>
            new CommandPhpGenerator { TypeToGenerate = type }.TransformText().Trim();

        public string RenderClass(GeneratorType type) =>
            new ComplexTypePhpGenerator { TypeToGenerate = type }.TransformText().Trim();

        public string RenderInterface(GeneratorType type) =>
            new ComplexTypePhpGenerator { TypeToGenerate = type }.TransformText().Trim();

        public string RenderImports(IEnumerable<ImportDependency> dependencies) =>
            new PhpImports { Dependencies = dependencies.ToList() }.TransformText();

        public string RenderFolderExport(IEnumerable<FileMetadata> files)
        {
            var fileList = files.ToList();
            var filesByType = fileList
                .Where(f => f.Type != null)
                .GroupBy(f => f.Type)
                .ToDictionary(g => g.Key, g => g.First());

            var ordered = new List<FileMetadata>();
            var visited = new HashSet<Type>();

            bool TryGetFile(Type type, out FileMetadata file)
            {
                if (filesByType.TryGetValue(type, out file))
                {
                    return true;
                }

                if (type.IsGenericType && filesByType.TryGetValue(type.GetGenericTypeDefinition(), out file))
                {
                    return true;
                }

                file = null;
                return false;
            }

            void Visit(FileMetadata file)
            {
                if (file.Type != null && !visited.Add(file.Type))
                {
                    return;
                }

                if (file.Type != null)
                {
                    var baseType = file.Type.BaseType;
                    if (baseType != null && TryGetFile(baseType, out var baseFile))
                    {
                        Visit(baseFile);
                    }

                    foreach (var iface in file.Type.GetInterfaces())
                    {
                        if (TryGetFile(iface, out var interfaceFile))
                        {
                            Visit(interfaceFile);
                        }
                    }
                }

                ordered.Add(file);
            }

            foreach (var file in fileList)
            {
                Visit(file);
            }

            var requires = ordered.Select(file => $"require_once __DIR__ . '/{file.FileName}';");
            return this.RenderFileHeader() + this.RenderWarning() + string.Join("\n", requires) + "\n";
        }

        public string RenderIndex(IEnumerable<string> folderPaths, IEnumerable<FileMetadata> rootFiles)
        {
            var requires = new List<string>();
            foreach (string folderPath in folderPaths)
            {
                string normalized = (folderPath ?? string.Empty).Replace('\\', '/').Trim('/');
                string path = string.IsNullOrWhiteSpace(normalized)
                    ? this.FolderExportFileName + this.FileExtension
                    : normalized + "/" + this.FolderExportFileName + this.FileExtension;

                requires.Add($"require_once __DIR__ . '/{path}';");
            }

            return this.RenderFileHeader() + this.RenderWarning() + string.Join("\n", requires) + "\n";
        }

        public bool SupportsCommandProcessor => true;

        public IEnumerable<CommandProcessorFile> RenderCommandProcessor(CommandProcessorOptions options,
            string requestCommandInterfaceName)
        {
            if (options.Framework != CommandProcessorFramework.Php)
            {
                return [];
            }

            return
            [
                new CommandProcessorFile
                {
                    FileName = "WebCommandProcessor.php",
                    Content = new WebCommandProcessor { RequestCommandInterfaceName = requestCommandInterfaceName }
                        .TransformText()
                },
                new CommandProcessorFile
                {
                    FileName = "WebCommandException.php",
                    Content = new WebCommandException().TransformText()
                }
            ];
        }
    }
}
