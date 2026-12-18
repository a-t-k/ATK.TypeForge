using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using ATK.TypeForge.Models;
using ATK.TypeForge.Templates.TypeScript.CommandProcessor.Angular;
using ATK.TypeForge.Templates.TypeScript.CommandProcessor.React;
using AngularWebCommandProcessor = ATK.TypeForge.Templates.TypeScript.CommandProcessor.Angular.WebCommandProcessor;
using ReactWebCommandProcessor = ATK.TypeForge.Templates.TypeScript.CommandProcessor.React.WebCommandProcessor;
using ReactConfig = ATK.TypeForge.Templates.TypeScript.CommandProcessor.React.Config;
using ATK.TypeForge.Templates.TypeScript.SeparatedFiles.CodeGenerationWarning;
using ATK.TypeForge.Templates.TypeScript.SeparatedFiles.CommandInterface;
using ATK.TypeForge.Templates.TypeScript.SeparatedFiles.Commands;
using ATK.TypeForge.Templates.TypeScript.SeparatedFiles.ComplexTypes;
using ATK.TypeForge.Templates.TypeScript.SeparatedFiles.Enumerations;
using ATK.TypeForge.Templates.TypeScript.SeparatedFiles.TypeScriptImports;

namespace ATK.TypeForge.Rendering
{
    public class TypeScriptRenderer : ILanguageRenderer
    {
        public string FileExtension => ".ts";

        public Encoding FileEncoding => Encoding.UTF8;

        public string FolderExportFileName => "api";

        public string IndexFileName => "index";

        public ITypeNameResolver TypeNameResolver { get; } = new TypeScriptTypeNameResolver();

        public string RenderFileHeader() => string.Empty;

        public string RenderWarning() => new CodeGenerationWarning().TransformText();

        public string RenderNamespace(GeneratorType type) => string.Empty;

        public string RenderNamespacePath(string namespaceName) =>
            namespaceName?.Replace('.', '/') ?? string.Empty;

        public string RenderCommandInterface(string interfaceName) =>
            new CommandInterface { RequestCommandInterfaceName = interfaceName }.TransformText().Trim();

        public string RenderEnum(GeneratorType type) =>
            new EnumTypeScriptGenerator { TypeToGenerate = type }.TransformText().Trim();

        public string RenderCommand(GeneratorType type) =>
            new CommandTypeScriptGenerator { TypeToGenerate = type }.TransformText().Trim();

        public string RenderClass(GeneratorType type) =>
            new ComplexTypeScriptGenerator { TypeToGenerate = type }.TransformText().Trim();

        public string RenderInterface(GeneratorType type) =>
            new ComplexTypeScriptGenerator { TypeToGenerate = type }.TransformText().Trim();

        public string RenderImports(IEnumerable<ImportDependency> dependencies) =>
            new TypeScriptImports { Dependencies = dependencies.ToList() }.TransformText();

        public string RenderFolderExport(IEnumerable<FileMetadata> files)
        {
            var exports = new List<string>();

            foreach (var file in files.Where(f => f.FileMetadataType != FileMetadataType.CommandProcessor))
            {
                string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(file.FileName);
                string exportType = file.Name == fileNameWithoutExtension
                    ? "*"
                    : $"{{ {fileNameWithoutExtension} as {file.Name} }}";

                exports.Add($"""
                             export {exportType} from "./{fileNameWithoutExtension}";
                             """);
            }

            return string.Join("\n", exports);
        }

        public string RenderIndex(IEnumerable<string> folderPaths, IEnumerable<FileMetadata> rootFiles)
        {
            var exports = new List<string>();
            foreach (string folderPath in folderPaths)
            {
                string path = string.IsNullOrWhiteSpace(folderPath)
                    ? this.FolderExportFileName
                    : folderPath + "/" + this.FolderExportFileName;

                exports.Add($"""
                             export * from "./{path}";
                             """);
            }

            foreach (var file in rootFiles.Where(f => f.FileMetadataType == FileMetadataType.CommandProcessor))
            {
                string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(file.FileName);
                exports.Add($"""
                             export * from "./{fileNameWithoutExtension}";
                             """);
            }

            return string.Join("\n", exports);
        }

        public bool SupportsCommandProcessor => true;

        public IEnumerable<CommandProcessorFile> RenderCommandProcessor(CommandProcessorOptions options,
            string requestCommandInterfaceName)
        {
            if (options.Framework == CommandProcessorFramework.Angular)
            {
                return
                [
                    new CommandProcessorFile
                    {
                        FileName = "webCommandProcessor.ts",
                        Content = new AngularWebCommandProcessor { RequestCommandInterfaceName = requestCommandInterfaceName }
                            .TransformText()
                    },
                    new CommandProcessorFile
                    {
                        FileName = "base.http.ts",
                        Content = new BaseHttp().TransformText()
                    },
                    new CommandProcessorFile
                    {
                        FileName = "config.ts",
                        Content = new AppConfig().TransformText()
                    }
                ];
            }

            if (options.Framework == CommandProcessorFramework.React)
            {
                return
                [
                    new CommandProcessorFile
                    {
                        FileName = "webCommandProcessor.ts",
                        Content = new ReactWebCommandProcessor { RequestCommandInterfaceName = requestCommandInterfaceName }
                            .TransformText()
                    },
                    new CommandProcessorFile
                    {
                        FileName = "config.ts",
                        Content = new ReactConfig().TransformText()
                    },
                    new CommandProcessorFile
                    {
                        FileName = "useWebCommand.ts",
                        Content = new UseWebCommand { RequestCommandInterfaceName = requestCommandInterfaceName }
                            .TransformText()
                    }
                ];
            }

            return [];
        }
    }
}
