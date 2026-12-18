using ATK.TypeForge.Models;
using CollisionFreeNamespaceWithCollisionTypeNames;
using static Xunit.Assert;

namespace ATK.TypeForge.Tests
{
    public class PhpGeneratorTests
    {
        [Fact]
        public void GenerateWithOneFileGeneratorWorks()
        {
            var generator = new Generator()
                .Php
                .OneFile()
                .SetRequestCommandInterfaceNameForGeneratedCommands("ICommand")
                .SetInterfaceFilter(typeof(IRequestCommand))
                .SetReturnTypeOfCommands(typeof(ICommand<>))
                .AddRangeOfCommandTypesToGenerate(typeof(UserRoles).Assembly.ExportedTypes)
                .AddRangeOfExtraTypesToGenerate(typeof(UserRoles).Assembly.ExportedTypes)
                .GenerateMetadata()
                .GenerateString();

            string? transformedText = generator.TransformedText;

            StartsWith("<?php", transformedText);
            Contains("declare(strict_types=1);", transformedText);
            Contains("interface ICommand", transformedText);
            Contains("@template T", transformedText);
            Contains("enum UserRoles: int", transformedText);
            Contains("class ChangeUserRoleRequestCommand implements ICommand, \\JsonSerializable", transformedText);
            Contains("@implements ICommand<bool>", transformedText);
            Contains("public string $type = \"ATK.TypeForge.Tests.ChangeUserRoleRequestCommand, ATK.TypeForge.Tests\";", transformedText);
            Contains("public function jsonSerialize(): array", transformedText);
            Contains("return ['$type' => $this->type] + $data;", transformedText);
            Contains("Simple command to get users. Can be filtered and paged.", transformedText);
            Contains("Auto-generated from C# code", transformedText);
        }

        [Fact]
        public void GenerateWithOneFileGenerator_MapsTypesCorrectly()
        {
            var generator = new Generator()
                .Php
                .OneFile()
                .SetRequestCommandInterfaceNameForGeneratedCommands("ICommand")
                .SetInterfaceFilter(typeof(IRequestCommand))
                .SetReturnTypeOfCommands(typeof(ICommand<>))
                .AddRangeOfCommandTypesToGenerate(typeof(UserRoles).Assembly.ExportedTypes)
                .AddRangeOfExtraTypesToGenerate(typeof(UserRoles).Assembly.ExportedTypes)
                .GenerateMetadata()
                .GenerateString();

            string? transformedText = generator.TransformedText;

            Contains("public ?string $userId = null;", transformedText);
            Contains("public ?UserRoles $newRole = null;", transformedText);
            Contains("public ?int $skip = null;", transformedText);
            Contains("public array $items = [];", transformedText);
            Contains("@var T[]", transformedText);
            Contains("interface IEntity", transformedText);
            Contains("class PaginationResponse", transformedText);
        }

        [Fact]
        public void GenerateWithSeparatedFilesGeneratorWorks()
        {
            string outputDirectory = "test";
            var generator = new Generator()
                .Php
                .SeparatedFiles()
                .SetRequestCommandInterfaceNameForGeneratedCommands("ICommand")
                .SetInterfaceFilter(typeof(IRequestCommand))
                .SetReturnTypeOfCommands(typeof(ICommand<>))
                .AddRangeOfCommandTypesToGenerate(typeof(UserRoles).Assembly.ExportedTypes)
                .GenerateMetadata()
                .Generate([typeof(ICommand<>), typeof(IRequestCommand)])
                .Build(outputDirectory);

            True(generator.BuildFiles.All(f => f.Path.EndsWith(".php")));
            True(generator.BuildFiles.Count(f => f.Path.EndsWith("index.php")) == 2);
            True(generator.BuildFiles.Count(f => f.Path.EndsWith("autoload.php")) == 1);
            Contains(generator.BuildFiles, f => f.Path.EndsWith("ICommand.php"));
            Contains(generator.BuildFiles, f => f.Path.EndsWith("UserRoles.php"));
            Contains(generator.BuildFiles, f => f.Path.EndsWith("ChangeUserRoleRequestCommand.php"));
        }

        [Fact]
        public void GenerateWithSeparatedFilesGenerator_ContainsNamespaceAndImports()
        {
            string outputDirectory = "test";
            var generator = new Generator()
                .Php
                .SeparatedFiles()
                .SetRequestCommandInterfaceNameForGeneratedCommands("ICommand")
                .SetInterfaceFilter(typeof(IRequestCommand))
                .SetReturnTypeOfCommands(typeof(ICommand<>))
                .AddRangeOfCommandTypesToGenerate(typeof(UserRoles).Assembly.ExportedTypes)
                .GenerateMetadata()
                .Generate([typeof(ICommand<>), typeof(IRequestCommand)])
                .Build(outputDirectory);

            string command = generator.BuildFiles
                .Single(f => f.Path.EndsWith("ChangeUserRoleRequestCommand.php")).Content;
            StartsWith("<?php", command);
            Contains("declare(strict_types=1);", command);
            Contains("namespace ATK\\TypeForge\\Tests;", command);
            Contains("use ICommand;", command);
            DoesNotContain("use ATK\\TypeForge\\Tests\\UserRoles;", command);
            Contains("Auto-generated from C# code", command);

            string userRoles = generator.BuildFiles.Single(f => f.Path.EndsWith("UserRoles.php")).Content;
            Contains("namespace ATK\\TypeForge\\Tests;", userRoles);
            Contains("enum UserRoles: int", userRoles);
        }

        [Fact]
        public void GenerateWithSeparatedFilesGeneratorWorksAndGenerateCollisionFreeNames()
        {
            string outputDirectory = "test";
            var generator = new Generator()
                .Php
                .SeparatedFiles()
                .SetRequestCommandInterfaceNameForGeneratedCommands("ICommand")
                .SetInterfaceFilter(typeof(IRequestCommand))
                .SetReturnTypeOfCommands(typeof(ICommand<>))
                .AddRangeOfCommandTypesToGenerate(typeof(UserRoles).Assembly.ExportedTypes)
                .AddRangeOfExtraTypesToGenerate(typeof(UserRoles).Assembly.ExportedTypes)
                .AddRangeOfExtraTypesToGenerate(typeof(NameSpaceForNameCollision.UserRoles).Assembly.ExportedTypes)
                .AddRangeOfExtraTypesToGenerate(typeof(UserRoles_1).Assembly.ExportedTypes)
                .AddRangeOfExtraTypesToGenerate([typeof(ClassWithoutReferences.ClassWithoutReferences)])
                .GenerateMetadata()
                .Generate([typeof(ICommand<>), typeof(IRequestCommand)])
                .Build(outputDirectory);

            Contains(generator.BuildFiles, f => f.Path.EndsWith("UserRoles_4.php"));
            Contains(generator.BuildFiles, f =>
                f.BuildFiLeType == BuildFiLeType.FolderExportFile && f.Content.Contains("UserRoles_4.php"));
        }

        [Fact]
        public void GenerateWithSeparatedFilesGenerator_FolderExportAndIndexUseRequireOnce()
        {
            string outputDirectory = "test";
            var generator = new Generator()
                .Php
                .SeparatedFiles()
                .SetRequestCommandInterfaceNameForGeneratedCommands("ICommand")
                .SetInterfaceFilter(typeof(IRequestCommand))
                .SetReturnTypeOfCommands(typeof(ICommand<>))
                .AddRangeOfCommandTypesToGenerate(typeof(UserRoles).Assembly.ExportedTypes)
                .GenerateMetadata()
                .Generate([typeof(ICommand<>), typeof(IRequestCommand)])
                .Build(outputDirectory);

            string folderExport = generator.BuildFiles
                .First(f => f.BuildFiLeType == BuildFiLeType.FolderExportFile && f.Path.Contains("ATK")).Content;
            Contains("require_once __DIR__ . '/UserRoles.php';", folderExport);

            string index = generator.BuildFiles.Single(f => f.BuildFiLeType == BuildFiLeType.IndexFile).Content;
            Contains("require_once __DIR__ . '/ATK/TypeForge/Tests/index.php';", index);
        }
    }
}
