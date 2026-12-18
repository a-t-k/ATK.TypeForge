using System.Collections.Generic;
using System.Text;
using ATK.TypeForge.Models;

namespace ATK.TypeForge.Rendering
{
    public interface ILanguageRenderer
    {
        string FileExtension { get; }

        Encoding FileEncoding { get; }

        string FolderExportFileName { get; }

        string IndexFileName { get; }

        ITypeNameResolver TypeNameResolver { get; }

        string RenderFileHeader();

        string RenderWarning();

        string RenderNamespace(GeneratorType type);

        string RenderNamespacePath(string namespaceName);

        string RenderCommandInterface(string interfaceName);

        string RenderEnum(GeneratorType type);

        string RenderCommand(GeneratorType type);

        string RenderClass(GeneratorType type);

        string RenderInterface(GeneratorType type);

        string RenderImports(IEnumerable<ImportDependency> dependencies);

        string RenderFolderExport(IEnumerable<FileMetadata> files);

        string RenderIndex(IEnumerable<string> folderPaths, IEnumerable<FileMetadata> rootFiles);
    }
}
