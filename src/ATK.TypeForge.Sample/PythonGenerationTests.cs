using ATK.TypeForge.Generators;
using ATK.TypeForge.Models;
using ATK.TypeForge.Sample.Contracts;

namespace ATK.TypeForge.Sample;

public class PythonGenerationTests
{
    private static BuildedSeparatedFiles GenerateSeparatedFiles(string outputDirectory) =>
        new Generator()
            .Python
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
            .Python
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

        Assert.Contains(result.BuildFiles, f => f.Path.EndsWith("ChangeUserRoleRequestCommand.py"));
        Assert.Contains(result.BuildFiles, f => f.Path.EndsWith("GetUsersRequestCommand.py"));
        Assert.Contains(result.BuildFiles, f => f.Path.EndsWith("CreateOrderRequestCommand.py"));
        Assert.Contains(result.BuildFiles, f => f.Path.EndsWith("UserRole.py"));
        Assert.Contains(result.BuildFiles, f => f.Path.EndsWith("User.py"));
        Assert.Contains(result.BuildFiles, f => f.Path.EndsWith("Address.py"));
        Assert.Contains(result.BuildFiles, f => f.Path.EndsWith("Money.py"));
        Assert.Contains(result.BuildFiles, f => f.Path.EndsWith("OrderLine.py"));
        Assert.Contains(result.BuildFiles, f => f.Path.EndsWith("OrderSummary.py"));
        Assert.Contains(result.BuildFiles, f => f.Path.EndsWith("PaginationResponse.py"));
        Assert.Contains(result.BuildFiles, f => f.Path.EndsWith("IEntity.py"));
        Assert.Contains(result.BuildFiles, f => f.Path.EndsWith("ICommand.py"));
        Assert.Contains(result.BuildFiles, f => f.Path.EndsWith("__init__.py"));
    }

    [Fact]
    public void SeparatedFiles_MapsTypesCorrectly()
    {
        var result = GenerateSeparatedFiles("test");

        string createOrder = result.BuildFiles
            .Single(f => f.Path.EndsWith("CreateOrderRequestCommand.py")).Content;
        Assert.Contains("customer_id: str | None = None", createOrder);
        Assert.Contains("delivery_date: str | None = None", createOrder);
        Assert.Contains("lines: list[OrderLine] | None = None", createOrder);
        Assert.Contains("metadata: dict[str, str] | None = None", createOrder);
        Assert.Contains("# implements ICommand[OrderSummary]", createOrder);

        string orderSummary = result.BuildFiles
            .Single(f => f.Path.EndsWith("OrderSummary.py")).Content;
        Assert.Contains("created_at: str", orderSummary);
        Assert.Contains("processing_time: str", orderSummary);
        Assert.Contains("payload: list[Any] = field(default_factory=list)", orderSummary);
        Assert.Contains("total: Money", orderSummary);

        string user = result.BuildFiles.Single(f => f.Path.EndsWith("User.py")).Content;
        Assert.Contains("class User(IEntity):", user);
        Assert.Contains("role: UserRole", user);
        Assert.Contains("address: Address", user);

        string pagination = result.BuildFiles
            .Single(f => f.Path.EndsWith("PaginationResponse.py")).Content;
        Assert.Contains("T = TypeVar(\"T\")", pagination);
        Assert.Contains("class PaginationResponse(Generic[T]):", pagination);
        Assert.Contains("items: list[T] = field(default_factory=list)", pagination);

        string userRole = result.BuildFiles.Single(f => f.Path.EndsWith("UserRole.py")).Content;
        Assert.Contains("class UserRole(IntEnum):", userRole);
        Assert.Contains("Support = 2", userRole);
    }

    [Fact]
    public void SeparatedFiles_GeneratesResolvableImports()
    {
        var result = GenerateSeparatedFiles("test");

        string createOrder = result.BuildFiles
            .Single(f => f.Path.EndsWith("CreateOrderRequestCommand.py")).Content;
        Assert.Contains("from .....ICommand import ICommand", createOrder);
        Assert.Contains("from .OrderLine import OrderLine", createOrder);
        Assert.Contains("from .OrderSummary import OrderSummary", createOrder);

        string user = result.BuildFiles.Single(f => f.Path.EndsWith("User.py")).Content;
        Assert.Contains("from .IEntity import IEntity", user);
        Assert.Contains("from .UserRole import UserRole", user);
    }

    [Fact]
    public void OneFile_GeneratesAllTypes()
    {
        string generated = GenerateOneFile();

        Assert.Contains("Auto-generated from C# code", generated);
        Assert.Contains("from __future__ import annotations", generated);
        Assert.Contains("class ICommand(Protocol[T]):", generated);
        Assert.Contains("class UserRole(IntEnum):", generated);
        Assert.Contains("class ChangeUserRoleRequestCommand(ICommand):", generated);
        Assert.Contains("# implements ICommand[bool]", generated);
        Assert.Contains("type: str = \"ATK.TypeForge.Sample.Contracts.ChangeUserRoleRequestCommand, ATK.TypeForge.Sample\"", generated);
        Assert.Contains("def to_dict(self) -> dict[str, Any]:", generated);
        Assert.Contains("# implements ICommand[list[FoundUsers]]", generated);
        Assert.Contains("# implements ICommand[OrderSummary]", generated);
        Assert.Contains("class IEntity(Protocol):", generated);
        Assert.Contains("class IRequestCommand(Protocol):", generated);
        Assert.Contains("class User(IEntity):", generated);
        Assert.Contains("class Address:", generated);
        Assert.Contains("class Money:", generated);
        Assert.Contains("class OrderLine:", generated);
        Assert.Contains("class OrderSummary(IEntity):", generated);
        Assert.Contains("class PaginationResponse(Generic[T]):", generated);
        Assert.Contains("metadata: dict[str, str] | None = None", generated);
        Assert.Contains("payload: list[Any] = field(default_factory=list)", generated);
    }

    [Fact]
    public void OneFile_ContainsDocumentation()
    {
        string generated = GenerateOneFile();

        Assert.Contains("Changes the role of a user.", generated);
        Assert.Contains("Returns a paged list of users.", generated);
        Assert.Contains("Postal address as value type.", generated);
    }

    [Fact]
    public void SeparatedFiles_WithPythonCommandProcessor_GeneratesFileInRoot()
    {
        var result = new Generator()
            .Python
            .SeparatedFiles()
            .SetRequestCommandInterfaceNameForGeneratedCommands("ICommand")
            .SetInterfaceFilter(typeof(IRequestCommand))
            .SetReturnTypeOfCommands(typeof(ICommand<>))
            .AddRangeOfCommandTypesToGenerate(typeof(IRequestCommand).Assembly.ExportedTypes)
            .AddCommandProcessor()
            .Python()
            .GenerateMetadata()
            .Generate([typeof(ICommand<>), typeof(IRequestCommand)])
            .Build("test");

        var commandProcessor = result.BuildFiles
            .Single(f => f.Path.EndsWith("WebCommandProcessor.py"));
        Assert.Equal(BuildFiLeType.CommandProcessor, commandProcessor.BuildFiLeType);
        Assert.Contains("class WebCommandProcessor:", commandProcessor.Content);
        Assert.Contains("def execute(self, command: ICommand[TResult]) -> TResult:", commandProcessor.Content);
        Assert.Contains("async def execute_async(self, command: ICommand[TResult]) -> TResult:", commandProcessor.Content);
        Assert.Contains("urllib.request.Request(", commandProcessor.Content);
        Assert.Contains("class WebCommandException(Exception):", commandProcessor.Content);

        var index = result.BuildFiles.Single(f => f.Path == Path.Combine("test", "__init__.py"));
        Assert.Contains("from .WebCommandProcessor import WebCommandProcessor", index.Content);
    }

    [Fact]
    public void SeparatedFiles_WithoutCommandProcessor_GeneratesNoCommandProcessorFiles()
    {
        var result = GenerateSeparatedFiles("test");

        Assert.DoesNotContain(result.BuildFiles, f => f.Path.EndsWith("WebCommandProcessor.py"));
        Assert.DoesNotContain(result.BuildFiles, f => f.BuildFiLeType == BuildFiLeType.CommandProcessor);
    }

    [Fact]
    public void Save_WritesGeneratedFilesToDisk()
    {
        string outputDirectory = Path.Combine(Path.GetTempPath(), "ATK.TypeForge.Sample", Guid.NewGuid().ToString("N"));
        try
        {
            GenerateSeparatedFiles(outputDirectory).Save(true);

            Assert.True(File.Exists(Path.Combine(outputDirectory, "__init__.py")));
            Assert.True(File.Exists(Path.Combine(outputDirectory, "ICommand.py")));
            Assert.True(File.Exists(Path.Combine(outputDirectory,
                "atk", "typeforge", "sample", "contracts", "__init__.py")));
            Assert.True(File.Exists(Path.Combine(outputDirectory,
                "atk", "typeforge", "sample", "contracts", "User.py")));

            var oneFile = new Generator()
                .Python
                .OneFile()
                .SetRequestCommandInterfaceNameForGeneratedCommands("ICommand")
                .SetInterfaceFilter(typeof(IRequestCommand))
                .SetReturnTypeOfCommands(typeof(ICommand<>))
                .AddRangeOfCommandTypesToGenerate(typeof(IRequestCommand).Assembly.ExportedTypes)
                .AddRangeOfExtraTypesToGenerate(typeof(IRequestCommand).Assembly.ExportedTypes)
                .GenerateMetadata()
                .GenerateString()
                .Save(new DirectoryInfo(outputDirectory), "all-in-one.py");

            Assert.True(File.Exists(Path.Combine(outputDirectory, "all-in-one.py")));
            Assert.Contains("class User(IEntity):", oneFile.TransformedText);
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
