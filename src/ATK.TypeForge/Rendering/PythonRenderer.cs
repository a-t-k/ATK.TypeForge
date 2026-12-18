using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using ATK.TypeForge.Models;
using ATK.TypeForge.Templates.Python.CommandProcessor.Python;
using ATK.TypeForge.Templates.Python.SeparatedFiles.CodeGenerationWarning;
using ATK.TypeForge.Templates.Python.SeparatedFiles.CommandInterface;
using ATK.TypeForge.Templates.Python.SeparatedFiles.Commands;
using ATK.TypeForge.Templates.Python.SeparatedFiles.ComplexTypes;
using ATK.TypeForge.Templates.Python.SeparatedFiles.Enumerations;
using ATK.TypeForge.Templates.Python.SeparatedFiles.PythonImports;
using ATK.TypeForge.Tools;

namespace ATK.TypeForge.Rendering
{
    public class PythonRenderer : ILanguageRenderer
    {
        public string FileExtension => ".py";

        public Encoding FileEncoding => new UTF8Encoding(false);

        public string FolderExportFileName => "__init__";

        public string IndexFileName => "__init__";

        public ITypeNameResolver TypeNameResolver { get; } = new PythonTypeNameResolver();

        public string RenderFileHeader() => string.Empty;

        public string RenderWarning() => new CodeGenerationWarning().TransformText();

        public string RenderNamespace(GeneratorType type) => string.Empty;

        public string RenderNamespacePath(string namespaceName) =>
            namespaceName?.ToLowerInvariant().Replace('.', '/') ?? string.Empty;

        public string RenderCommandInterface(string interfaceName) =>
            new CommandInterface { RequestCommandInterfaceName = interfaceName }.TransformText().Trim() + "\n";

        public string RenderEnum(GeneratorType type) =>
            new EnumPythonGenerator { TypeToGenerate = type }.TransformText().Trim() + "\n";

        public string RenderCommand(GeneratorType type) =>
            new CommandPythonGenerator { TypeToGenerate = type }.TransformText().Trim() + "\n";

        public string RenderClass(GeneratorType type) =>
            new ComplexTypePythonGenerator { TypeToGenerate = type }.TransformText().Trim() + "\n";

        public string RenderInterface(GeneratorType type) =>
            new ComplexTypePythonGenerator { TypeToGenerate = type }.TransformText().Trim() + "\n";

        public string RenderImports(IEnumerable<ImportDependency> dependencies)
        {
            string result = new PythonImports { Dependencies = dependencies.ToList() }.TransformText().Trim();
            return string.IsNullOrEmpty(result) ? string.Empty : result + "\n\n";
        }

        public string RenderFolderExport(IEnumerable<FileMetadata> files)
        {
            var typeFileGenerator = new TypeFileGenerator();
            var imports = new List<string>();

            foreach (var file in files)
            {
                string moduleName = Path.GetFileNameWithoutExtension(file.FileName);
                string className = file.Type != null
                    ? typeFileGenerator.GetFileNameFromType(file.Type)
                    : file.Name;
                imports.Add($"from .{moduleName} import {className}");
            }

            return this.RenderWarning() + string.Join("\n", imports) + "\n";
        }

        public string RenderIndex(IEnumerable<string> folderPaths, IEnumerable<FileMetadata> rootFiles)
        {
            var typeFileGenerator = new TypeFileGenerator();
            var imports = new List<string>();

            foreach (var file in rootFiles)
            {
                string moduleName = Path.GetFileNameWithoutExtension(file.FileName);
                string className = file.Type != null
                    ? typeFileGenerator.GetFileNameFromType(file.Type)
                    : file.Name;
                imports.Add($"from .{moduleName} import {className}");
            }

            foreach (string folderPath in folderPaths)
            {
                string normalized = (folderPath ?? string.Empty).Replace('\\', '/').Trim('/');
                if (string.IsNullOrWhiteSpace(normalized))
                {
                    continue;
                }

                imports.Add($"from .{normalized.Replace('/', '.')} import *");
            }

            return this.RenderWarning() + string.Join("\n", imports) + "\n";
        }

        public bool SupportsCommandProcessor => true;

        public IEnumerable<CommandProcessorFile> RenderCommandProcessor(CommandProcessorOptions options,
            string requestCommandInterfaceName)
        {
            if (options.Framework != CommandProcessorFramework.Python)
            {
                return [];
            }

            return
            [
                new CommandProcessorFile
                {
                    FileName = "WebCommandProcessor.py",
                    Content = new WebCommandProcessor { RequestCommandInterfaceName = requestCommandInterfaceName }
                        .TransformText()
                }
            ];
        }
    }
}
