using System.Collections.Generic;
using System.IO;
using System.Linq;
using ATK.TypeForge.Models;
using ATK.TypeForge.Rendering;

namespace ATK.TypeForge.Generators
{
    public class SeparatedFilesGeneratorWithRenderedTypes : ISeparatedFilesGeneratorWithRenderedTypes
    {
        private readonly List<FileMetadata> fileMetadata;
        private readonly ILanguageRenderer renderer;

        public SeparatedFilesGeneratorWithRenderedTypes(List<FileMetadata> fileMetadata, ILanguageRenderer renderer)
        {
            this.fileMetadata = fileMetadata;
            this.renderer = renderer;
        }

        public BuildedSeparatedFiles Build(string outputDirectory)
        {
            PreventNameCollision(this.fileMetadata, this.renderer.FileExtension);

            var buildFiles = new List<BuildFile>();
            var groups =
                this.fileMetadata.GroupBy(f => Path.Combine(outputDirectory, Path.Combine(f.FilePath.Split("/"))))
                    .ToArray();

            foreach (var group in groups)
            {
                string directoryPath = group.Key;
                bool isRootGroup = string.IsNullOrWhiteSpace(group.First().FilePath);
                bool folderExportIsIndex = this.renderer.FolderExportFileName == this.renderer.IndexFileName;
                if (!(isRootGroup && folderExportIsIndex))
                {
                    string folderExportPath = Path.Combine(directoryPath,
                        this.renderer.FolderExportFileName + this.renderer.FileExtension);
                    string folderExportContent = this.renderer.RenderFolderExport(group.ToList());
                    buildFiles.Add(new BuildFile
                    {
                        BuildFiLeType = BuildFiLeType.FolderExportFile, Path = folderExportPath,
                        Content = folderExportContent
                    });
                }
                foreach (var fileMetadataFromGroup in group)
                {
                    buildFiles.Add(new BuildFile
                    {
                        BuildFiLeType = BuildFiLeType.GeneratedSource,
                        Path = Path.Combine(directoryPath, fileMetadataFromGroup.FileName),
                        Content = fileMetadataFromGroup.TransformedText
                    });
                }
            }

            var rootFiles = this.fileMetadata
                .Where(f => string.IsNullOrWhiteSpace(f.FilePath))
                .ToList();
            string indexContent = this.renderer.RenderIndex(groups.Select(g => g.First().FilePath), rootFiles);
            buildFiles.Add(new BuildFile
            {
                BuildFiLeType = BuildFiLeType.IndexFile,
                Path = Path.Combine(outputDirectory, this.renderer.IndexFileName + this.renderer.FileExtension),
                Content = indexContent
            });

            return new BuildedSeparatedFiles(buildFiles, outputDirectory, groups, this.renderer.FileEncoding);
        }

        /// <summary>
        /// Prevent name collisions by appending a counter to files with the same name.
        /// </summary>
        internal static void PreventNameCollision(List<FileMetadata> fileMetadata, string fileExtension)
        {
            // TODO: Generate better unique names, e.g., based on namespace or folder structure.
            // TODO: Logging can be added to inform about name changes.
            var sameNameGroups = fileMetadata.GroupBy(x => x.Name);
            foreach (var sameNameGroup in sameNameGroups)
            {
                if (sameNameGroup.Count() > 1)
                {
                    int counter = 0;
                    foreach (var fileMetadataFromGroup in sameNameGroup)
                    {
                        if (counter > 0)
                        {
                            string newName = $"{fileMetadataFromGroup.Name}_{counter}";
                            while (fileMetadata.Any(x => x.Name == newName))
                            {
                                counter++;
                                newName = $"{fileMetadataFromGroup.Name}_{counter}";
                            }

                            fileMetadataFromGroup.Name = newName;
                            fileMetadataFromGroup.FileName = $"{newName}{fileExtension}";
                        }

                        counter++;
                    }
                }
            }
        }
    }
}
