using ATK.TypeForge.Models;
using CollisionFreeNamespaceWithCollisionTypeNames;
using static Xunit.Assert;

namespace ATK.TypeForge.Tests
{
    public class PythonGeneratorTests
    {
        [Fact]
        public void GenerateWithOneFileGeneratorWorks()
        {
            var generator = new Generator()
                .Python
                .OneFile()
                .SetRequestCommandInterfaceNameForGeneratedCommands("ICommand")
                .SetInterfaceFilter(typeof(IRequestCommand))
                .SetReturnTypeOfCommands(typeof(ICommand<>))
                .AddRangeOfCommandTypesToGenerate(typeof(UserRoles).Assembly.ExportedTypes)
                .AddRangeOfExtraTypesToGenerate(typeof(UserRoles).Assembly.ExportedTypes)
                .GenerateMetadata()
                .GenerateString();

            string? transformedText = generator.TransformedText;

            Contains("Auto-generated from C# code", transformedText);
            Contains("from __future__ import annotations", transformedText);
            Contains("class ICommand(Protocol[T]):", transformedText);
            Contains("class UserRoles(IntEnum):", transformedText);
            Contains("User = 0", transformedText);
            Contains("@dataclass(slots=True, kw_only=True)", transformedText);
            Contains("class ChangeUserRoleRequestCommand(ICommand):", transformedText);
            Contains("# implements ICommand[bool]", transformedText);
            Contains("type: str = \"ATK.TypeForge.Tests.ChangeUserRoleRequestCommand, ATK.TypeForge.Tests\"", transformedText);
            Contains("def to_dict(self) -> dict[str, Any]:", transformedText);
            Contains("return {\"$type\": self.type} | data", transformedText);
            Contains("Simple command to get users. Can be filtered and paged.", transformedText);
        }

        [Fact]
        public void GenerateWithOneFileGenerator_MapsTypesCorrectly()
        {
            var generator = new Generator()
                .Python
                .OneFile()
                .SetRequestCommandInterfaceNameForGeneratedCommands("ICommand")
                .SetInterfaceFilter(typeof(IRequestCommand))
                .SetReturnTypeOfCommands(typeof(ICommand<>))
                .AddRangeOfCommandTypesToGenerate(typeof(UserRoles).Assembly.ExportedTypes)
                .AddRangeOfExtraTypesToGenerate(typeof(UserRoles).Assembly.ExportedTypes)
                .GenerateMetadata()
                .GenerateString();

            string? transformedText = generator.TransformedText;

            Contains("user_id: str | None = None", transformedText);
            Contains("new_role: UserRoles | None = None", transformedText);
            Contains("skip: int | None = None", transformedText);
            Contains("items: list[T]", transformedText);
            Contains("class IEntity(Protocol):", transformedText);
            Contains("class PaginationResponse(Generic[T]):", transformedText);
        }

        [Fact]
        public void GenerateWithSeparatedFilesGeneratorWorks()
        {
            string outputDirectory = "test";
            var generator = new Generator()
                .Python
                .SeparatedFiles()
                .SetRequestCommandInterfaceNameForGeneratedCommands("ICommand")
                .SetInterfaceFilter(typeof(IRequestCommand))
                .SetReturnTypeOfCommands(typeof(ICommand<>))
                .AddRangeOfCommandTypesToGenerate(typeof(UserRoles).Assembly.ExportedTypes)
                .GenerateMetadata()
                .Generate([typeof(ICommand<>), typeof(IRequestCommand)])
                .Build(outputDirectory);

            True(generator.BuildFiles.All(f => f.Path.EndsWith(".py")));
            True(generator.BuildFiles.Count(f => f.Path.EndsWith("__init__.py")) == 2);
            Contains(generator.BuildFiles, f => f.Path.EndsWith("ICommand.py"));
            Contains(generator.BuildFiles, f => f.Path.EndsWith("UserRoles.py"));
            Contains(generator.BuildFiles, f => f.Path.EndsWith("ChangeUserRoleRequestCommand.py"));
        }

        [Fact]
        public void GenerateWithSeparatedFilesGenerator_ContainsImports()
        {
            string outputDirectory = "test";
            var generator = new Generator()
                .Python
                .SeparatedFiles()
                .SetRequestCommandInterfaceNameForGeneratedCommands("ICommand")
                .SetInterfaceFilter(typeof(IRequestCommand))
                .SetReturnTypeOfCommands(typeof(ICommand<>))
                .AddRangeOfCommandTypesToGenerate(typeof(UserRoles).Assembly.ExportedTypes)
                .GenerateMetadata()
                .Generate([typeof(ICommand<>), typeof(IRequestCommand)])
                .Build(outputDirectory);

            string command = generator.BuildFiles
                .Single(f => f.Path.EndsWith("ChangeUserRoleRequestCommand.py")).Content;
            Contains("from __future__ import annotations", command);
            Contains("from ....ICommand import ICommand", command);
            Contains("from .UserRoles import UserRoles", command);
            Contains("Auto-generated from C# code", command);

            string userRoles = generator.BuildFiles.Single(f => f.Path.EndsWith("UserRoles.py")).Content;
            Contains("class UserRoles(IntEnum):", userRoles);
        }

        [Fact]
        public void GenerateWithSeparatedFilesGeneratorWorksAndGenerateCollisionFreeNames()
        {
            string outputDirectory = "test";
            var generator = new Generator()
                .Python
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

            Contains(generator.BuildFiles, f => f.Path.EndsWith("UserRoles_4.py"));
            Contains(generator.BuildFiles, f =>
                f.BuildFiLeType == BuildFiLeType.FolderExportFile && f.Content.Contains("from .UserRoles_4 import UserRoles"));
        }

        [Fact]
        public void GenerateWithSeparatedFilesGenerator_FolderExportAndIndexUseImports()
        {
            string outputDirectory = "test";
            var generator = new Generator()
                .Python
                .SeparatedFiles()
                .SetRequestCommandInterfaceNameForGeneratedCommands("ICommand")
                .SetInterfaceFilter(typeof(IRequestCommand))
                .SetReturnTypeOfCommands(typeof(ICommand<>))
                .AddRangeOfCommandTypesToGenerate(typeof(UserRoles).Assembly.ExportedTypes)
                .GenerateMetadata()
                .Generate([typeof(ICommand<>), typeof(IRequestCommand)])
                .Build(outputDirectory);

            string folderExport = generator.BuildFiles
                .First(f => f.BuildFiLeType == BuildFiLeType.FolderExportFile && f.Path.Contains("atk")).Content;
            Contains("from .UserRoles import UserRoles", folderExport);

            string index = generator.BuildFiles.Single(f => f.BuildFiLeType == BuildFiLeType.IndexFile).Content;
            Contains("from .ICommand import ICommand", index);
            Contains("from .atk.typeforge.tests import *", index);
        }
    }
}
