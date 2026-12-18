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

        /// <summary>
        /// When false, the root folder gets no folder export file, only the index file.
        /// </summary>
        bool GeneratesFolderExportForRootFolder => true;

        /// <summary>
        /// When true, folders without own types get a folder export file too, so that nested
        /// module trees can be declared.
        /// </summary>
        bool RequiresFolderExportForIntermediateFolders => false;

        ITypeNameResolver TypeNameResolver { get; }

        /// <summary>
        /// Maps a type name to the file name without extension.
        /// </summary>
        string GetFileName(string typeName) => typeName;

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

        string RenderFolderExport(IEnumerable<FileMetadata> files, IEnumerable<string> subFolderPaths) =>
            this.RenderFolderExport(files);

        string RenderIndex(IEnumerable<string> folderPaths, IEnumerable<FileMetadata> rootFiles);
    }
}
