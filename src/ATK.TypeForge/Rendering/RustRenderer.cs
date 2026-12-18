using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using ATK.TypeForge.Models;
using ATK.TypeForge.Templates.Rust.CommandProcessor.Rust;
using ATK.TypeForge.Templates.Rust.SeparatedFiles.CodeGenerationWarning;
using ATK.TypeForge.Templates.Rust.SeparatedFiles.CommandInterface;
using ATK.TypeForge.Templates.Rust.SeparatedFiles.Commands;
using ATK.TypeForge.Templates.Rust.SeparatedFiles.ComplexTypes;
using ATK.TypeForge.Templates.Rust.SeparatedFiles.Enumerations;
using ATK.TypeForge.Templates.Rust.SeparatedFiles.RustImports;
using ATK.TypeForge.Tools;

namespace ATK.TypeForge.Rendering
{
    public class RustRenderer : ILanguageRenderer
    {
        public string FileExtension => ".rs";

        public Encoding FileEncoding => new UTF8Encoding(false);

        public string FolderExportFileName => "mod";

        public string IndexFileName => "lib";

        public bool GeneratesFolderExportForRootFolder => false;

        public bool RequiresFolderExportForIntermediateFolders => true;

        public ITypeNameResolver TypeNameResolver { get; } = new RustTypeNameResolver();

        public string GetFileName(string typeName) => RustNaming.ToSnakeCase(typeName);

        public string RenderFileHeader() => string.Empty;

        public string RenderWarning() => new CodeGenerationWarning().TransformText().Trim() + "\n";

        public string RenderNamespace(GeneratorType type) => string.Empty;

        public string RenderNamespacePath(string namespaceName) =>
            string.IsNullOrWhiteSpace(namespaceName)
                ? string.Empty
                : string.Join("/", namespaceName.Split('.').Select(RustNaming.ToSnakeCase));

        public string RenderCommandInterface(string interfaceName) =>
            new CommandInterface { RequestCommandInterfaceName = interfaceName }.TransformText().Trim() + "\n";

        public string RenderEnum(GeneratorType type) =>
            new EnumRustGenerator { TypeToGenerate = type }.TransformText().Trim() + "\n";

        public string RenderCommand(GeneratorType type) =>
            new CommandRustGenerator { TypeToGenerate = type }.TransformText().Trim() + "\n";

        public string RenderClass(GeneratorType type) =>
            new ComplexTypeRustGenerator { TypeToGenerate = type }.TransformText().Trim() + "\n";

        public string RenderInterface(GeneratorType type) =>
            new ComplexTypeRustGenerator { TypeToGenerate = type }.TransformText().Trim() + "\n";

        public string RenderImports(IEnumerable<ImportDependency> dependencies)
        {
            string result = new RustImports { Dependencies = dependencies.ToList() }.TransformText().Trim();
            return string.IsNullOrEmpty(result) ? string.Empty : result + "\n\n";
        }

        public string RenderFolderExport(IEnumerable<FileMetadata> files) =>
            this.RenderFolderExport(files, Array.Empty<string>());

        public string RenderFolderExport(IEnumerable<FileMetadata> files, IEnumerable<string> subFolderPaths)
        {
            var typeFileGenerator = new TypeFileGenerator();
            var lines = new List<string>();

            foreach (var file in files)
            {
                string moduleName = Path.GetFileNameWithoutExtension(file.FileName);
                string typeName = file.Type != null
                    ? typeFileGenerator.GetFileNameFromType(file.Type)
                    : file.Name;
                lines.Add($"pub mod {moduleName};");
                lines.Add($"pub use {moduleName}::{typeName};");
            }

            foreach (string subFolder in subFolderPaths)
            {
                string name = subFolder.Split('/').Last();
                lines.Add($"pub mod {name};");
            }

            return this.RenderFolderExportWarning() + "\n" + string.Join("\n", lines) + "\n";
        }

        public string RenderIndex(IEnumerable<string> folderPaths, IEnumerable<FileMetadata> rootFiles)
        {
            var typeFileGenerator = new TypeFileGenerator();
            var lines = new List<string>();

            foreach (var file in rootFiles)
            {
                string moduleName = Path.GetFileNameWithoutExtension(file.FileName);
                string typeName = file.Type != null
                    ? typeFileGenerator.GetFileNameFromType(file.Type)
                    : file.Name;
                lines.Add($"pub mod {moduleName};");
                lines.Add($"pub use {moduleName}::{typeName};");
            }

            var topLevelFolders = folderPaths
                .Select(p => (p ?? string.Empty).Replace('\\', '/').Trim('/'))
                .Where(p => !string.IsNullOrWhiteSpace(p))
                .Select(p => p.Split('/')[0])
                .Distinct();

            foreach (string folder in topLevelFolders)
            {
                lines.Add($"pub mod {folder};");
            }

            return this.RenderFolderExportWarning() + "\n" + string.Join("\n", lines) + "\n";
        }

        public bool SupportsCommandProcessor => true;

        public IEnumerable<CommandProcessorFile> RenderCommandProcessor(CommandProcessorOptions options,
            string requestCommandInterfaceName)
        {
            if (options.Framework != CommandProcessorFramework.Rust)
            {
                return [];
            }

            return
            [
                new CommandProcessorFile
                {
                    FileName = "web_command_processor.rs",
                    TypeName = "WebCommandProcessor",
                    Content = new WebCommandProcessor { RequestCommandInterfaceName = requestCommandInterfaceName }
                        .TransformText()
                }
            ];
        }

        private string RenderFolderExportWarning() =>
            new CodeGenerationWarning { IncludeImports = false }.TransformText().Trim() + "\n";
    }
}
