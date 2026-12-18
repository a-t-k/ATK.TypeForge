using ATK.TypeForge.Generators;
using ATK.TypeForge.Models;
using ATK.TypeForge.Sample.Contracts;

namespace ATK.TypeForge.Sample;

public class RustGenerationTests
{
    private static BuildedSeparatedFiles GenerateSeparatedFiles(string outputDirectory) =>
        new Generator()
            .Rust
            .SeparatedFiles()
            .SetRequestCommandInterfaceNameForGeneratedCommands("ICommand")
            .SetInterfaceFilter(typeof(IRequestCommand))
            .SetReturnTypeOfCommands(typeof(ICommand<>))
            .AddRangeOfCommandTypesToGenerate(typeof(IRequestCommand).Assembly.ExportedTypes)
            .GenerateMetadata()
            .Generate([typeof(ICommand<>), typeof(IRequestCommand)])
            .Build(outputDirectory);

    private static string GenerateOneFile() =>
        new Generator()
            .Rust
            .OneFile()
            .SetRequestCommandInterfaceNameForGeneratedCommands("ICommand")
            .SetInterfaceFilter(typeof(IRequestCommand))
            .SetReturnTypeOfCommands(typeof(ICommand<>))
            .AddRangeOfCommandTypesToGenerate(typeof(IRequestCommand).Assembly.ExportedTypes)
            .AddRangeOfExtraTypesToGenerate(typeof(IRequestCommand).Assembly.ExportedTypes)
            .GenerateMetadata()
            .GenerateString()
            .TransformedText;

    [Fact]
    public void SeparatedFiles_GeneratesAllTypes()
    {
        var result = GenerateSeparatedFiles("test");

        Assert.Contains(result.BuildFiles, f => f.Path.EndsWith("change_user_role_request_command.rs"));
        Assert.Contains(result.BuildFiles, f => f.Path.EndsWith("get_users_request_command.rs"));
        Assert.Contains(result.BuildFiles, f => f.Path.EndsWith("create_order_request_command.rs"));
        Assert.Contains(result.BuildFiles, f => f.Path.EndsWith("user_role.rs"));
        Assert.Contains(result.BuildFiles, f => f.Path.EndsWith("user.rs"));
        Assert.Contains(result.BuildFiles, f => f.Path.EndsWith("address.rs"));
        Assert.Contains(result.BuildFiles, f => f.Path.EndsWith("money.rs"));
        Assert.Contains(result.BuildFiles, f => f.Path.EndsWith("order_line.rs"));
        Assert.Contains(result.BuildFiles, f => f.Path.EndsWith("order_summary.rs"));
        Assert.Contains(result.BuildFiles, f => f.Path.EndsWith("pagination_response.rs"));
        Assert.Contains(result.BuildFiles, f => f.Path.EndsWith("i_entity.rs"));
        Assert.Contains(result.BuildFiles, f => f.Path.EndsWith("i_command.rs"));
        Assert.Contains(result.BuildFiles, f => f.Path.EndsWith("mod.rs"));
        Assert.Contains(result.BuildFiles, f => f.Path.EndsWith("lib.rs"));
    }

    [Fact]
    public void SeparatedFiles_MapsTypesCorrectly()
    {
        var result = GenerateSeparatedFiles("test");

        string createOrder = result.BuildFiles
            .Single(f => f.Path.EndsWith("create_order_request_command.rs")).Content;
        Assert.Contains("pub customer_id: Option<String>,", createOrder);
        Assert.Contains("pub delivery_date: Option<String>,", createOrder);
        Assert.Contains("pub lines: Option<Vec<OrderLine>>,", createOrder);
        Assert.Contains("pub metadata: Option<HashMap<String, String>>,", createOrder);
        Assert.Contains("// implements ICommand<OrderSummary>", createOrder);

        string orderSummary = result.BuildFiles
            .Single(f => f.Path.EndsWith("order_summary.rs")).Content;
        Assert.Contains("pub created_at: String,", orderSummary);
        Assert.Contains("pub processing_time: String,", orderSummary);
        Assert.Contains("pub payload: Vec<serde_json::Value>,", orderSummary);
        Assert.Contains("pub total: Money,", orderSummary);

        string user = result.BuildFiles.Single(f => f.Path.EndsWith("user.rs")).Content;
        Assert.Contains("pub struct User {", user);
        Assert.Contains("pub id: i64,", user);
        Assert.Contains("pub name: Option<String>,", user);
        Assert.Contains("pub role: UserRole,", user);
        Assert.Contains("pub address: Address,", user);
        Assert.Contains("impl IEntity for User {", user);

        string pagination = result.BuildFiles
            .Single(f => f.Path.EndsWith("pagination_response.rs")).Content;
        Assert.Contains("pub struct PaginationResponse<T> {", pagination);
        Assert.Contains("pub items: Vec<T>,", pagination);

        string userRole = result.BuildFiles.Single(f => f.Path.EndsWith("user_role.rs")).Content;
        Assert.Contains("#[repr(i32)]", userRole);
        Assert.Contains("pub enum UserRole {", userRole);
        Assert.Contains("Support = 2,", userRole);
    }

    [Fact]
    public void SeparatedFiles_GeneratesResolvableImports()
    {
        var result = GenerateSeparatedFiles("test");

        string createOrder = result.BuildFiles
            .Single(f => f.Path.EndsWith("create_order_request_command.rs")).Content;
        Assert.Contains("use crate::i_command::ICommand;", createOrder);
        Assert.Contains("use crate::atk::type_forge::sample::contracts::order_line::OrderLine;", createOrder);
        Assert.Contains("use crate::atk::type_forge::sample::contracts::order_summary::OrderSummary;", createOrder);

        string user = result.BuildFiles.Single(f => f.Path.EndsWith("user.rs")).Content;
        Assert.Contains("use crate::atk::type_forge::sample::contracts::i_entity::IEntity;", user);
        Assert.Contains("use crate::atk::type_forge::sample::contracts::user_role::UserRole;", user);
    }

    [Fact]
    public void OneFile_GeneratesAllTypes()
    {
        string generated = GenerateOneFile();

        Assert.Contains("Auto-generated from C# code", generated);
        Assert.Contains("use serde::{Deserialize, Serialize};", generated);
        Assert.Contains("use serde_repr::{Deserialize_repr, Serialize_repr};", generated);
        Assert.Contains("pub trait ICommand<T> {}", generated);
        Assert.Contains("pub enum UserRole {", generated);
        Assert.Contains("pub struct ChangeUserRoleRequestCommand {", generated);
        Assert.Contains("// implements ICommand<bool>", generated);
        Assert.Contains("impl ICommand<bool> for ChangeUserRoleRequestCommand {}", generated);
        Assert.Contains("pub type_name: String,", generated);
        Assert.Contains("pub fn to_json(&self) -> String {", generated);
        Assert.Contains("// implements ICommand<Vec<FoundUsers>>", generated);
        Assert.Contains("// implements ICommand<OrderSummary>", generated);
        Assert.Contains("pub trait IEntity {", generated);
        Assert.Contains("pub trait IRequestCommand {", generated);
        Assert.Contains("pub struct User {", generated);
        Assert.Contains("pub struct Address {", generated);
        Assert.Contains("pub struct Money {", generated);
        Assert.Contains("pub struct OrderLine {", generated);
        Assert.Contains("pub struct OrderSummary {", generated);
        Assert.Contains("pub struct PaginationResponse<T> {", generated);
        Assert.Contains("pub metadata: Option<HashMap<String, String>>,", generated);
        Assert.Contains("pub payload: Vec<serde_json::Value>,", generated);
        Assert.DoesNotContain("use crate::", generated);
    }

    [Fact]
    public void OneFile_ContainsDocumentation()
    {
        string generated = GenerateOneFile();

        Assert.Contains("/// Changes the role of a user.", generated);
        Assert.Contains("/// Returns a paged list of users.", generated);
        Assert.Contains("/// Postal address as value type.", generated);
    }

    [Fact]
    public void SeparatedFiles_WithRustCommandProcessor_GeneratesFileInRoot()
    {
        var result = new Generator()
            .Rust
            .SeparatedFiles()
            .SetRequestCommandInterfaceNameForGeneratedCommands("ICommand")
            .SetInterfaceFilter(typeof(IRequestCommand))
            .SetReturnTypeOfCommands(typeof(ICommand<>))
            .AddRangeOfCommandTypesToGenerate(typeof(IRequestCommand).Assembly.ExportedTypes)
            .AddCommandProcessor()
            .Rust()
            .GenerateMetadata()
            .Generate([typeof(ICommand<>), typeof(IRequestCommand)])
            .Build("test");

        var commandProcessor = result.BuildFiles
            .Single(f => f.Path.EndsWith("web_command_processor.rs"));
        Assert.Equal(BuildFiLeType.CommandProcessor, commandProcessor.BuildFiLeType);
        Assert.Contains("pub struct WebCommandProcessor {", commandProcessor.Content);
        Assert.Contains("pub enum WebCommandException {", commandProcessor.Content);
        Assert.Contains("pub fn execute<T, C>(&self, command: &C) -> Result<T, WebCommandException>", commandProcessor.Content);
        Assert.Contains("pub async fn execute_async<T, C>(&self, command: &C) -> Result<T, WebCommandException>", commandProcessor.Content);
        Assert.Contains("reqwest::blocking::Client::new()", commandProcessor.Content);
        Assert.Contains("use crate::i_command::ICommand;", commandProcessor.Content);

        var index = result.BuildFiles.Single(f => f.BuildFiLeType == BuildFiLeType.IndexFile);
        Assert.Contains("pub mod web_command_processor;", index.Content);
        Assert.Contains("pub use web_command_processor::WebCommandProcessor;", index.Content);
    }

    [Fact]
    public void SeparatedFiles_WithoutCommandProcessor_GeneratesNoCommandProcessorFiles()
    {
        var result = GenerateSeparatedFiles("test");

        Assert.DoesNotContain(result.BuildFiles, f => f.Path.EndsWith("web_command_processor.rs"));
        Assert.DoesNotContain(result.BuildFiles, f => f.BuildFiLeType == BuildFiLeType.CommandProcessor);
    }

    [Fact]
    public void Save_WritesGeneratedFilesToDisk()
    {
        string outputDirectory = Path.Combine(Path.GetTempPath(), "ATK.TypeForge.Sample", Guid.NewGuid().ToString("N"));
        try
        {
            GenerateSeparatedFiles(outputDirectory).Save(true);

            Assert.True(File.Exists(Path.Combine(outputDirectory, "lib.rs")));
            Assert.True(File.Exists(Path.Combine(outputDirectory, "i_command.rs")));
            Assert.True(File.Exists(Path.Combine(outputDirectory,
                "atk", "type_forge", "sample", "contracts", "mod.rs")));
            Assert.True(File.Exists(Path.Combine(outputDirectory,
                "atk", "type_forge", "sample", "contracts", "user.rs")));
            Assert.True(File.Exists(Path.Combine(outputDirectory,
                "atk", "type_forge", "mod.rs")));

            var oneFile = new Generator()
                .Rust
                .OneFile()
                .SetRequestCommandInterfaceNameForGeneratedCommands("ICommand")
                .SetInterfaceFilter(typeof(IRequestCommand))
                .SetReturnTypeOfCommands(typeof(ICommand<>))
                .AddRangeOfCommandTypesToGenerate(typeof(IRequestCommand).Assembly.ExportedTypes)
                .AddRangeOfExtraTypesToGenerate(typeof(IRequestCommand).Assembly.ExportedTypes)
                .GenerateMetadata()
                .GenerateString()
                .Save(new DirectoryInfo(outputDirectory), "all-in-one.rs");

            Assert.True(File.Exists(Path.Combine(outputDirectory, "all-in-one.rs")));
            Assert.Contains("pub struct User {", oneFile.TransformedText);
        }
        finally
        {
            if (Directory.Exists(outputDirectory))
            {
                Directory.Delete(outputDirectory, true);
            }
        }
    }
}
