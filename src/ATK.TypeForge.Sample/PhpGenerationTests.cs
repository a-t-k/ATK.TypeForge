using ATK.TypeForge.Generators;
using ATK.TypeForge.Models;
using ATK.TypeForge.Sample.Contracts;

namespace ATK.TypeForge.Sample;

public class PhpGenerationTests
{
    private static BuildedSeparatedFiles GenerateSeparatedFiles(string outputDirectory) =>
        new Generator()
            .Php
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
            .Php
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

        Assert.Contains(result.BuildFiles, f => f.Path.EndsWith("ChangeUserRoleRequestCommand.php"));
        Assert.Contains(result.BuildFiles, f => f.Path.EndsWith("GetUsersRequestCommand.php"));
        Assert.Contains(result.BuildFiles, f => f.Path.EndsWith("CreateOrderRequestCommand.php"));
        Assert.Contains(result.BuildFiles, f => f.Path.EndsWith("UserRole.php"));
        Assert.Contains(result.BuildFiles, f => f.Path.EndsWith("User.php"));
        Assert.Contains(result.BuildFiles, f => f.Path.EndsWith("Address.php"));
        Assert.Contains(result.BuildFiles, f => f.Path.EndsWith("Money.php"));
        Assert.Contains(result.BuildFiles, f => f.Path.EndsWith("OrderLine.php"));
        Assert.Contains(result.BuildFiles, f => f.Path.EndsWith("OrderSummary.php"));
        Assert.Contains(result.BuildFiles, f => f.Path.EndsWith("PaginationResponse.php"));
        Assert.Contains(result.BuildFiles, f => f.Path.EndsWith("IEntity.php"));
        Assert.Contains(result.BuildFiles, f => f.Path.EndsWith("ICommand.php"));
        Assert.Contains(result.BuildFiles, f => f.Path.EndsWith("index.php"));
        Assert.Contains(result.BuildFiles, f => f.Path.EndsWith("autoload.php"));
    }

    [Fact]
    public void SeparatedFiles_MapsTypesCorrectly()
    {
        var result = GenerateSeparatedFiles("test");

        string createOrder = result.BuildFiles
            .Single(f => f.Path.EndsWith("CreateOrderRequestCommand.php")).Content;
        Assert.Contains("public ?string $customerId = null;", createOrder);
        Assert.Contains("public ?string $deliveryDate = null;", createOrder);
        Assert.Contains("public ?array $lines = null;", createOrder);
        Assert.Contains("public ?array $metadata = null;", createOrder);
        Assert.Contains("@implements ICommand<OrderSummary>", createOrder);

        string orderSummary = result.BuildFiles
            .Single(f => f.Path.EndsWith("OrderSummary.php")).Content;
        Assert.Contains("public string $createdAt;", orderSummary);
        Assert.Contains("public string $processingTime;", orderSummary);
        Assert.Contains("public array $payload = [];", orderSummary);
        Assert.Contains("public Money $total;", orderSummary);

        string user = result.BuildFiles.Single(f => f.Path.EndsWith("User.php")).Content;
        Assert.Contains("class User implements IEntity", user);
        Assert.Contains("public UserRole $role;", user);
        Assert.Contains("public Address $address;", user);

        string pagination = result.BuildFiles
            .Single(f => f.Path.EndsWith("PaginationResponse.php")).Content;
        Assert.Contains("class PaginationResponse", pagination);
        Assert.Contains("@template T", pagination);
        Assert.Contains("public array $items = [];", pagination);

        string userRole = result.BuildFiles.Single(f => f.Path.EndsWith("UserRole.php")).Content;
        Assert.Contains("enum UserRole: int", userRole);
        Assert.Contains("case Support = 2;", userRole);
    }

    [Fact]
    public void SeparatedFiles_GeneratesResolvableImports()
    {
        var result = GenerateSeparatedFiles("test");

        string createOrder = result.BuildFiles
            .Single(f => f.Path.EndsWith("CreateOrderRequestCommand.php")).Content;
        Assert.Contains("use ICommand;", createOrder);
        Assert.Contains("namespace ATK\\TypeForge\\Sample\\Contracts;", createOrder);

        string user = result.BuildFiles.Single(f => f.Path.EndsWith("User.php")).Content;
        Assert.Contains("namespace ATK\\TypeForge\\Sample\\Contracts;", user);
        Assert.DoesNotContain("use ATK\\TypeForge\\Sample\\Contracts\\IEntity;", user);
    }

    [Fact]
    public void OneFile_GeneratesAllTypes()
    {
        string generated = GenerateOneFile();

        Assert.StartsWith("<?php", generated);
        Assert.Contains("declare(strict_types=1);", generated);
        Assert.Contains("interface ICommand", generated);
        Assert.Contains("enum UserRole: int", generated);
        Assert.Contains("class ChangeUserRoleRequestCommand implements ICommand, \\JsonSerializable", generated);
        Assert.Contains("@implements ICommand<bool>", generated);
        Assert.Contains("public string $type = \"ATK.TypeForge.Sample.Contracts.ChangeUserRoleRequestCommand, ATK.TypeForge.Sample\";", generated);
        Assert.Contains("public function jsonSerialize(): array", generated);
        Assert.Contains("@implements ICommand<FoundUsers[]>", generated);
        Assert.Contains("@implements ICommand<OrderSummary>", generated);
        Assert.Contains("interface IEntity", generated);
        Assert.Contains("interface IRequestCommand", generated);
        Assert.Contains("class User implements IEntity", generated);
        Assert.Contains("class Address", generated);
        Assert.Contains("class Money", generated);
        Assert.Contains("class OrderLine", generated);
        Assert.Contains("class OrderSummary implements IEntity", generated);
        Assert.Contains("class PaginationResponse", generated);
        Assert.Contains("public ?array $metadata = null;", generated);
        Assert.Contains("public array $payload = [];", generated);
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
    public void SeparatedFiles_WithPhpCommandProcessor_GeneratesFilesInRoot()
    {
        var result = new Generator()
            .Php
            .SeparatedFiles()
            .SetRequestCommandInterfaceNameForGeneratedCommands("ICommand")
            .SetInterfaceFilter(typeof(IRequestCommand))
            .SetReturnTypeOfCommands(typeof(ICommand<>))
            .AddRangeOfCommandTypesToGenerate(typeof(IRequestCommand).Assembly.ExportedTypes)
            .AddCommandProcessor()
            .Php()
            .GenerateMetadata()
            .Generate([typeof(ICommand<>), typeof(IRequestCommand)])
            .Build("test");

        var commandProcessor = result.BuildFiles
            .Single(f => f.Path.EndsWith("WebCommandProcessor.php"));
        Assert.Equal(BuildFiLeType.CommandProcessor, commandProcessor.BuildFiLeType);
        Assert.Contains("class WebCommandProcessor", commandProcessor.Content);
        Assert.Contains("public function execute(ICommand $command): mixed", commandProcessor.Content);
        Assert.Contains("curl_init($this->commandUrl)", commandProcessor.Content);
        Assert.Contains("private function executeWithPsr18(string $body): mixed", commandProcessor.Content);
        Assert.Contains("declare(strict_types=1);", commandProcessor.Content);

        var exception = result.BuildFiles.Single(f => f.Path.EndsWith("WebCommandException.php"));
        Assert.Equal(BuildFiLeType.CommandProcessor, exception.BuildFiLeType);
        Assert.Contains("class WebCommandException extends \\RuntimeException", exception.Content);
        Assert.Contains("public function getStatus(): int", exception.Content);

        var index = result.BuildFiles.Single(f => f.Path == Path.Combine("test", "index.php"));
        Assert.Contains("require_once __DIR__ . '/WebCommandProcessor.php';", index.Content);
        Assert.Contains("require_once __DIR__ . '/WebCommandException.php';", index.Content);
    }

    [Fact]
    public void SeparatedFiles_WithoutCommandProcessor_GeneratesNoCommandProcessorFiles()
    {
        var result = GenerateSeparatedFiles("test");

        Assert.DoesNotContain(result.BuildFiles, f => f.Path.EndsWith("WebCommandProcessor.php"));
        Assert.DoesNotContain(result.BuildFiles, f => f.BuildFiLeType == BuildFiLeType.CommandProcessor);
    }

    [Fact]
    public void Save_WritesGeneratedFilesToDisk()
    {
        string outputDirectory = Path.Combine(Path.GetTempPath(), "ATK.TypeForge.Sample", Guid.NewGuid().ToString("N"));
        try
        {
            GenerateSeparatedFiles(outputDirectory).Save(true);

            Assert.True(File.Exists(Path.Combine(outputDirectory, "autoload.php")));
            Assert.True(File.Exists(Path.Combine(outputDirectory, "ICommand.php")));
            Assert.True(File.Exists(Path.Combine(outputDirectory,
                "ATK", "TypeForge", "Sample", "Contracts", "index.php")));
            Assert.True(File.Exists(Path.Combine(outputDirectory,
                "ATK", "TypeForge", "Sample", "Contracts", "User.php")));

            var oneFile = new Generator()
                .Php
                .OneFile()
                .SetRequestCommandInterfaceNameForGeneratedCommands("ICommand")
                .SetInterfaceFilter(typeof(IRequestCommand))
                .SetReturnTypeOfCommands(typeof(ICommand<>))
                .AddRangeOfCommandTypesToGenerate(typeof(IRequestCommand).Assembly.ExportedTypes)
                .AddRangeOfExtraTypesToGenerate(typeof(IRequestCommand).Assembly.ExportedTypes)
                .GenerateMetadata()
                .GenerateString()
                .Save(new DirectoryInfo(outputDirectory), "all-in-one.php");

            Assert.True(File.Exists(Path.Combine(outputDirectory, "all-in-one.php")));
            Assert.Contains("class User implements IEntity", oneFile.TransformedText);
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
