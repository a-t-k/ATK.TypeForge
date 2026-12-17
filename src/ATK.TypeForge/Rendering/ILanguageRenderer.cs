using System.Collections.Generic;
using ATK.TypeForge.Models;

namespace ATK.TypeForge.Rendering
{
    public interface ILanguageRenderer
    {
        string FileExtension { get; }

        string FolderExportFileName { get; }

        string IndexFileName { get; }

        ITypeNameResolver TypeNameResolver { get; }

        string RenderWarning();

        string RenderCommandInterface(string interfaceName);

        string RenderEnum(GeneratorType type);

        string RenderCommand(GeneratorType type);

        string RenderClass(GeneratorType type);

        string RenderInterface(GeneratorType type);

        string RenderImports(IEnumerable<ImportDependency> dependencies);

        string RenderFolderExport(IEnumerable<FileMetadata> files);

        string RenderIndex(IEnumerable<string> folderPaths);
    }
}
