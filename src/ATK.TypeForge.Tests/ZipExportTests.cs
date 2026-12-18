using System.IO.Compression;
using ATK.TypeForge.Generators;

namespace ATK.TypeForge.Tests
{
    public class ZipExportTests
    {
        private static BuildedSeparatedFiles GenerateSeparatedFiles(string outputDirectory) =>
            new Generator()
                .TypeScript
                .SeparatedFiles()
                .SetRequestCommandInterfaceNameForGeneratedCommands("ICommand")
                .SetInterfaceFilter(typeof(IRequestCommand))
                .SetReturnTypeOfCommands(typeof(ICommand<>))
                .AddRangeOfCommandTypesToGenerate(typeof(UserRoles).Assembly.ExportedTypes)
                .GenerateMetadata()
                .Generate([typeof(ICommand<>), typeof(IRequestCommand)])
                .Build(outputDirectory);

        private static string GenerateOneFile() =>
            new Generator()
                .TypeScript
                .OneFile()
                .SetRequestCommandInterfaceNameForGeneratedCommands("ICommand")
                .SetInterfaceFilter(typeof(IRequestCommand))
                .SetReturnTypeOfCommands(typeof(ICommand<>))
                .AddRangeOfCommandTypesToGenerate(typeof(UserRoles).Assembly.ExportedTypes)
                .AddRangeOfExtraTypesToGenerate(typeof(UserRoles).Assembly.ExportedTypes)
                .GenerateMetadata()
                .GenerateString()
                .TransformedText;

        [Fact]
        public void SeparatedFiles_ToZip_ContainsAllFilesWithRelativePaths()
        {
            var zip = GenerateSeparatedFiles("test").ToZip();

            Assert.Contains("ICommand.ts", zip.EntryNames);
            Assert.Contains("index.ts", zip.EntryNames);
            Assert.Contains("ATK/TypeForge/Tests/UserRoles.ts", zip.EntryNames);
            Assert.Contains("ATK/TypeForge/Tests/api.ts", zip.EntryNames);
            Assert.Contains("ATK/TypeForge/Tests/ChangeUserRoleRequestCommand.ts", zip.EntryNames);
            Assert.DoesNotContain(zip.EntryNames, n => n.StartsWith("test/"));
        }

        [Fact]
        public void SeparatedFiles_ToZip_ContainsFileContent()
        {
            var zip = GenerateSeparatedFiles("test").ToZip();
            using var archive = new ZipArchive(new MemoryStream(zip.ToArray()), ZipArchiveMode.Read);

            var entry = archive.GetEntry("ATK/TypeForge/Tests/UserRoles.ts");
            Assert.NotNull(entry);
            using var reader = new StreamReader(entry!.Open());
            string content = reader.ReadToEnd();
            Assert.Contains("export enum UserRoles", content);
        }

        [Fact]
        public void SeparatedFiles_ToZip_Save_WritesZipFile()
        {
            string zipPath = Path.Combine(Path.GetTempPath(), "ATK.TypeForge.Tests", Guid.NewGuid().ToString("N") + ".zip");
            try
            {
                GenerateSeparatedFiles("test").ToZip().Save(zipPath);

                Assert.True(File.Exists(zipPath));
                using var archive = ZipFile.OpenRead(zipPath);
                Assert.Contains(archive.Entries, e => e.FullName == "ICommand.ts");
                Assert.Contains(archive.Entries, e => e.FullName == "ATK/TypeForge/Tests/UserRoles.ts");
            }
            finally
            {
                if (File.Exists(zipPath))
                {
                    File.Delete(zipPath);
                }
            }
        }

        [Fact]
        public void OneFile_ToZip_ContainsSingleFile()
        {
            var zip = new Generator()
                .TypeScript
                .OneFile()
                .SetRequestCommandInterfaceNameForGeneratedCommands("ICommand")
                .SetInterfaceFilter(typeof(IRequestCommand))
                .SetReturnTypeOfCommands(typeof(ICommand<>))
                .AddRangeOfCommandTypesToGenerate(typeof(UserRoles).Assembly.ExportedTypes)
                .AddRangeOfExtraTypesToGenerate(typeof(UserRoles).Assembly.ExportedTypes)
                .GenerateMetadata()
                .GenerateString()
                .ToZip("api-types.ts");

            Assert.Single(zip.EntryNames);
            Assert.Equal("api-types.ts", zip.EntryNames[0]);

            using var archive = new ZipArchive(new MemoryStream(zip.ToArray()), ZipArchiveMode.Read);
            var entry = archive.GetEntry("api-types.ts");
            Assert.NotNull(entry);
            using var reader = new StreamReader(entry!.Open());
            Assert.Contains("export enum UserRoles", reader.ReadToEnd());
        }

        [Fact]
        public void OneFile_ToZip_Save_WritesZipFile()
        {
            string zipPath = Path.Combine(Path.GetTempPath(), "ATK.TypeForge.Tests", Guid.NewGuid().ToString("N") + ".zip");
            try
            {
                new Generator()
                    .TypeScript
                    .OneFile()
                    .SetRequestCommandInterfaceNameForGeneratedCommands("ICommand")
                    .SetInterfaceFilter(typeof(IRequestCommand))
                    .SetReturnTypeOfCommands(typeof(ICommand<>))
                    .AddRangeOfCommandTypesToGenerate(typeof(UserRoles).Assembly.ExportedTypes)
                    .AddRangeOfExtraTypesToGenerate(typeof(UserRoles).Assembly.ExportedTypes)
                    .GenerateMetadata()
                    .GenerateString()
                    .ToZip("api-types.ts")
                    .Save(zipPath);

                Assert.True(File.Exists(zipPath));
                using var archive = ZipFile.OpenRead(zipPath);
                Assert.Single(archive.Entries);
                Assert.Equal("api-types.ts", archive.Entries[0].FullName);
            }
            finally
            {
                if (File.Exists(zipPath))
                {
                    File.Delete(zipPath);
                }
            }
        }

        [Fact]
        public void Php_SeparatedFiles_ToZip_ContainsPhpFiles()
        {
            var zip = new Generator()
                .Php
                .SeparatedFiles()
                .SetRequestCommandInterfaceNameForGeneratedCommands("ICommand")
                .SetInterfaceFilter(typeof(IRequestCommand))
                .SetReturnTypeOfCommands(typeof(ICommand<>))
                .AddRangeOfCommandTypesToGenerate(typeof(UserRoles).Assembly.ExportedTypes)
                .GenerateMetadata()
                .Generate([typeof(ICommand<>), typeof(IRequestCommand)])
                .Build("test")
                .ToZip();

            Assert.Contains("autoload.php", zip.EntryNames);
            Assert.Contains("ICommand.php", zip.EntryNames);
            Assert.Contains("ATK/TypeForge/Tests/index.php", zip.EntryNames);
            Assert.Contains("ATK/TypeForge/Tests/UserRoles.php", zip.EntryNames);
        }
    }
}
