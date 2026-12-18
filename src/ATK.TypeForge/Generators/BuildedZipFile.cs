using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;

namespace ATK.TypeForge.Generators
{
    public class BuildedZipFile
    {
        private readonly List<(string EntryName, string Content)> entries;
        private readonly Encoding encoding;

        public BuildedZipFile(IEnumerable<(string EntryName, string Content)> entries, Encoding encoding = null)
        {
            this.entries = entries.ToList();
            this.encoding = encoding ?? Encoding.UTF8;
        }

        public IReadOnlyList<string> EntryNames => this.entries.Select(e => e.EntryName).ToList();

        public byte[] ToArray()
        {
            using var memoryStream = new MemoryStream();
            this.WriteTo(memoryStream);
            return memoryStream.ToArray();
        }

        public void Save(string zipFilePath)
        {
            string directory = Path.GetDirectoryName(Path.GetFullPath(zipFilePath));
            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }

            using var fileStream = File.Create(zipFilePath);
            this.WriteTo(fileStream);
        }

        public void Save(Stream stream) => this.WriteTo(stream);

        private void WriteTo(Stream stream)
        {
            using var archive = new ZipArchive(stream, ZipArchiveMode.Create, leaveOpen: true);
            foreach (var (entryName, content) in this.entries)
            {
                var entry = archive.CreateEntry(entryName, CompressionLevel.Optimal);
                using var entryStream = entry.Open();
                using var writer = new StreamWriter(entryStream, this.encoding);
                writer.Write(content);
            }
        }
    }
}
