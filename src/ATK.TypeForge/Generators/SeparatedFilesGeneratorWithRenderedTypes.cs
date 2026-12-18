using System;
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
            PreventNameCollision(this.fileMetadata, this.renderer);

            var buildFiles = new List<BuildFile>();
            var groups =
                this.fileMetadata.GroupBy(f => Path.Combine(outputDirectory, Path.Combine(f.FilePath.Split("/"))))
                    .ToArray();

            var foldersWithFiles = this.fileMetadata
                .Select(f => NormalizeFolder(f.FilePath))
                .Where(p => !string.IsNullOrWhiteSpace(p))
                .Distinct()
                .ToList();

            var allFolders = new HashSet<string>();
            foreach (string folder in foldersWithFiles)
            {
                var segments = folder.Split('/');
                for (int i = 1; i <= segments.Length; i++)
                {
                    allFolders.Add(string.Join("/", segments.Take(i)));
                }
            }

            foreach (var group in groups)
            {
                string directoryPath = group.Key;
                string relativeFolder = NormalizeFolder(group.First().FilePath);
                bool isRootGroup = string.IsNullOrWhiteSpace(relativeFolder);
                bool folderExportIsIndex = this.renderer.FolderExportFileName == this.renderer.IndexFileName;
                bool skipFolderExport = isRootGroup &&
                                        (folderExportIsIndex || !this.renderer.GeneratesFolderExportForRootFolder);
                if (!skipFolderExport)
                {
                    string folderExportPath = Path.Combine(directoryPath,
                        this.renderer.FolderExportFileName + this.renderer.FileExtension);
                    var subFolders = GetDirectSubFolders(relativeFolder, allFolders);
                    string folderExportContent = this.renderer.RenderFolderExport(group.ToList(), subFolders);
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
                        BuildFiLeType = fileMetadataFromGroup.FileMetadataType == FileMetadataType.CommandProcessor
                            ? BuildFiLeType.CommandProcessor
                            : BuildFiLeType.GeneratedSource,
                        Path = Path.Combine(directoryPath, fileMetadataFromGroup.FileName),
                        Content = fileMetadataFromGroup.TransformedText
                    });
                }
            }

            if (this.renderer.RequiresFolderExportForIntermediateFolders)
            {
                foreach (string folder in allFolders.Where(f => !foldersWithFiles.Contains(f)))
                {
                    string directoryPath = Path.Combine(outputDirectory, Path.Combine(folder.Split('/')));
                    var subFolders = GetDirectSubFolders(folder, allFolders);
                    string folderExportContent = this.renderer.RenderFolderExport([], subFolders);
                    buildFiles.Add(new BuildFile
                    {
                        BuildFiLeType = BuildFiLeType.FolderExportFile,
                        Path = Path.Combine(directoryPath,
                            this.renderer.FolderExportFileName + this.renderer.FileExtension),
                        Content = folderExportContent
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

        private static string NormalizeFolder(string path) =>
            (path ?? string.Empty).Replace('\\', '/').Trim('/');

        private static List<string> GetDirectSubFolders(string folder, HashSet<string> allFolders)
        {
            string prefix = string.IsNullOrWhiteSpace(folder) ? string.Empty : folder + "/";
            return allFolders
                .Where(f => f.StartsWith(prefix, StringComparison.Ordinal) && f.Length > prefix.Length)
                .Select(f => f.Substring(prefix.Length))
                .Where(rest => !rest.Contains('/'))
                .OrderBy(f => f, StringComparer.Ordinal)
                .ToList();
        }

        /// <summary>
        /// Prevent name collisions by appending a counter to files with the same name.
        /// </summary>
        internal static void PreventNameCollision(List<FileMetadata> fileMetadata, ILanguageRenderer renderer)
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
                            fileMetadataFromGroup.FileName =
                                $"{renderer.GetFileName(newName)}{renderer.FileExtension}";
                        }

                        counter++;
                    }
                }
            }
        }
    }
}
