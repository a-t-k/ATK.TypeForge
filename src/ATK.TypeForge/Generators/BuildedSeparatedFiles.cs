using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using ATK.TypeForge.Models;
using ATK.TypeForge.Tools;

namespace ATK.TypeForge.Generators
{
    public class BuildedSeparatedFiles
    {
        public List<BuildFile> BuildFiles { get; }
        private IGrouping<string, FileMetadata>[] Groups { get; }
        private readonly string outputDirectory;
        private readonly TypeFileGenerator typeFileGenerator;
        private readonly Encoding fileEncoding;

        public BuildedSeparatedFiles(List<BuildFile> buildFiles, string outputDirectory,
            IGrouping<string, FileMetadata>[] groups, Encoding fileEncoding = null)
        {
            this.BuildFiles = buildFiles;
            this.Groups = groups;
            this.outputDirectory = outputDirectory;
            this.typeFileGenerator = new TypeFileGenerator();
            this.fileEncoding = fileEncoding ?? Encoding.UTF8;
        }

        public void Save(bool clearDestinationFolder = false)
        {
            if (clearDestinationFolder && Directory.Exists(this.outputDirectory))
            {
                Directory.Delete(this.outputDirectory, true);
            }

            foreach (var buildFile in this.BuildFiles)
            {
                string directory = Path.GetDirectoryName(buildFile.Path);
                if (!string.IsNullOrWhiteSpace(directory))
                {
                    this.typeFileGenerator.CreateDirectoryIfNotExist(directory);
                }
            }

            foreach (var buildFile in this.BuildFiles)
            {
                File.WriteAllText(buildFile.Path, buildFile.Content, this.fileEncoding);
            }
        }

        public BuildedZipFile ToZip()
        {
            var entries = this.BuildFiles.Select(buildFile =>
            {
                string entryName = Path.GetRelativePath(this.outputDirectory, buildFile.Path)
                    .Replace('\\', '/');
                return (entryName, buildFile.Content);
            });

            return new BuildedZipFile(entries, this.fileEncoding);
        }
    }
}
