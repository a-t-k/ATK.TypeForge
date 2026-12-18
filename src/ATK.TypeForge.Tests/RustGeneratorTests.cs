using ATK.TypeForge.Models;
using CollisionFreeNamespaceWithCollisionTypeNames;
using static Xunit.Assert;

namespace ATK.TypeForge.Tests
{
    public class RustGeneratorTests
    {
        [Fact]
        public void GenerateWithOneFileGeneratorWorks()
        {
            var generator = new Generator()
                .Rust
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
            Contains("use serde::{Deserialize, Serialize};", transformedText);
            Contains("use serde_repr::{Deserialize_repr, Serialize_repr};", transformedText);
            Contains("pub trait ICommand<T> {}", transformedText);
            Contains("pub enum UserRoles {", transformedText);
            Contains("User = 0,", transformedText);
            Contains("pub struct ChangeUserRoleRequestCommand {", transformedText);
            Contains("// implements ICommand<bool>", transformedText);
            Contains("impl ICommand<bool> for ChangeUserRoleRequestCommand {}", transformedText);
            Contains("#[serde(rename = \"$type\")]", transformedText);
            Contains("pub type_name: String,", transformedText);
            Contains("pub fn to_json(&self) -> String {", transformedText);
            Contains("Simple command to get users. Can be filtered and paged.", transformedText);
            DoesNotContain("use crate::", transformedText);
        }

        [Fact]
        public void GenerateWithOneFileGenerator_MapsTypesCorrectly()
        {
            var generator = new Generator()
                .Rust
                .OneFile()
                .SetRequestCommandInterfaceNameForGeneratedCommands("ICommand")
                .SetInterfaceFilter(typeof(IRequestCommand))
                .SetReturnTypeOfCommands(typeof(ICommand<>))
                .AddRangeOfCommandTypesToGenerate(typeof(UserRoles).Assembly.ExportedTypes)
                .AddRangeOfExtraTypesToGenerate(typeof(UserRoles).Assembly.ExportedTypes)
                .GenerateMetadata()
                .GenerateString();

            string? transformedText = generator.TransformedText;

            Contains("pub user_id: Option<String>,", transformedText);
            Contains("pub new_role: Option<UserRoles>,", transformedText);
            Contains("pub skip: Option<i32>,", transformedText);
            Contains("pub items: Vec<T>,", transformedText);
            Contains("pub trait IEntity {", transformedText);
            Contains("pub struct PaginationResponse<T> {", transformedText);
        }

        [Fact]
        public void GenerateWithSeparatedFilesGeneratorWorks()
        {
            string outputDirectory = "test";
            var generator = new Generator()
                .Rust
                .SeparatedFiles()
                .SetRequestCommandInterfaceNameForGeneratedCommands("ICommand")
                .SetInterfaceFilter(typeof(IRequestCommand))
                .SetReturnTypeOfCommands(typeof(ICommand<>))
                .AddRangeOfCommandTypesToGenerate(typeof(UserRoles).Assembly.ExportedTypes)
                .GenerateMetadata()
                .Generate([typeof(ICommand<>), typeof(IRequestCommand)])
                .Build(outputDirectory);

            True(generator.BuildFiles.All(f => f.Path.EndsWith(".rs")));
            Contains(generator.BuildFiles, f => f.Path.EndsWith("i_command.rs"));
            Contains(generator.BuildFiles, f => f.Path.EndsWith("user_roles.rs"));
            Contains(generator.BuildFiles, f => f.Path.EndsWith("change_user_role_request_command.rs"));
            Contains(generator.BuildFiles, f => f.Path.EndsWith("mod.rs"));
            Contains(generator.BuildFiles, f => f.Path.EndsWith("lib.rs"));
        }

        [Fact]
        public void GenerateWithSeparatedFilesGenerator_ContainsImports()
        {
            string outputDirectory = "test";
            var generator = new Generator()
                .Rust
                .SeparatedFiles()
                .SetRequestCommandInterfaceNameForGeneratedCommands("ICommand")
                .SetInterfaceFilter(typeof(IRequestCommand))
                .SetReturnTypeOfCommands(typeof(ICommand<>))
                .AddRangeOfCommandTypesToGenerate(typeof(UserRoles).Assembly.ExportedTypes)
                .GenerateMetadata()
                .Generate([typeof(ICommand<>), typeof(IRequestCommand)])
                .Build(outputDirectory);

            string command = generator.BuildFiles
                .Single(f => f.Path.EndsWith("change_user_role_request_command.rs")).Content;
            Contains("Auto-generated from C# code", command);
            Contains("use crate::i_command::ICommand;", command);
            Contains("use crate::atk::type_forge::tests::user_roles::UserRoles;", command);

            string userRoles = generator.BuildFiles.Single(f => f.Path.EndsWith("user_roles.rs")).Content;
            Contains("pub enum UserRoles {", userRoles);
        }

        [Fact]
        public void GenerateWithSeparatedFilesGeneratorWorksAndGenerateCollisionFreeNames()
        {
            string outputDirectory = "test";
            var generator = new Generator()
                .Rust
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

            Contains(generator.BuildFiles, f => f.Path.EndsWith("user_roles_4.rs"));
            Contains(generator.BuildFiles, f =>
                f.BuildFiLeType == BuildFiLeType.FolderExportFile && f.Content.Contains("pub use user_roles_4::UserRoles;"));
        }

        [Fact]
        public void GenerateWithSeparatedFilesGenerator_FolderExportAndIndexUseModules()
        {
            string outputDirectory = "test";
            var generator = new Generator()
                .Rust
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
            Contains("pub mod user_roles;", folderExport);
            Contains("pub use user_roles::UserRoles;", folderExport);

            string index = generator.BuildFiles.Single(f => f.BuildFiLeType == BuildFiLeType.IndexFile).Content;
            Contains("pub mod i_command;", index);
            Contains("pub use i_command::ICommand;", index);
            Contains("pub mod atk;", index);
        }
    }
}
