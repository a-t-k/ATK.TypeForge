using ATK.TypeForge.Generators;
using ATK.TypeForge.Models;
using ATK.TypeForge.Sample.Contracts;

namespace ATK.TypeForge.Sample;

public class TypeScriptGenerationTests
{
    private static BuildedSeparatedFiles GenerateSeparatedFiles(string outputDirectory) =>
        new Generator()
            .TypeScript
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
            .TypeScript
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

        Assert.Contains(result.BuildFiles, f => f.Path.EndsWith("ChangeUserRoleRequestCommand.ts"));
        Assert.Contains(result.BuildFiles, f => f.Path.EndsWith("GetUsersRequestCommand.ts"));
        Assert.Contains(result.BuildFiles, f => f.Path.EndsWith("CreateOrderRequestCommand.ts"));
        Assert.Contains(result.BuildFiles, f => f.Path.EndsWith("UserRole.ts"));
        Assert.Contains(result.BuildFiles, f => f.Path.EndsWith("User.ts"));
        Assert.Contains(result.BuildFiles, f => f.Path.EndsWith("Address.ts"));
        Assert.Contains(result.BuildFiles, f => f.Path.EndsWith("Money.ts"));
        Assert.Contains(result.BuildFiles, f => f.Path.EndsWith("OrderLine.ts"));
        Assert.Contains(result.BuildFiles, f => f.Path.EndsWith("OrderSummary.ts"));
        Assert.Contains(result.BuildFiles, f => f.Path.EndsWith("PaginationResponse.ts"));
        Assert.Contains(result.BuildFiles, f => f.Path.EndsWith("IEntity.ts"));
        Assert.Contains(result.BuildFiles, f => f.Path.EndsWith("ICommand.ts"));
        Assert.Contains(result.BuildFiles, f => f.Path.EndsWith("api.ts"));
        Assert.Contains(result.BuildFiles, f => f.Path.EndsWith("index.ts"));
    }

    [Fact]
    public void SeparatedFiles_MapsTypesCorrectly()
    {
        var result = GenerateSeparatedFiles("test");

        string createOrder = result.BuildFiles
            .Single(f => f.Path.EndsWith("CreateOrderRequestCommand.ts")).Content;
        Assert.Contains("customerId?: string;", createOrder);
        Assert.Contains("deliveryDate?: string;", createOrder);
        Assert.Contains("lines?: OrderLine[];", createOrder);
        Assert.Contains("metadata?: { [key: string]: string };", createOrder);
        Assert.Contains("implements ICommand<OrderSummary>", createOrder);

        string orderSummary = result.BuildFiles
            .Single(f => f.Path.EndsWith("OrderSummary.ts")).Content;
        Assert.Contains("createdAt: string;", orderSummary);
        Assert.Contains("processingTime: string;", orderSummary);
        Assert.Contains("payload: any[];", orderSummary);
        Assert.Contains("total: Money;", orderSummary);

        string user = result.BuildFiles.Single(f => f.Path.EndsWith("User.ts")).Content;
        Assert.Contains("export interface User extends IEntity", user);
        Assert.Contains("role: UserRole;", user);
        Assert.Contains("address: Address;", user);

        string pagination = result.BuildFiles
            .Single(f => f.Path.EndsWith("PaginationResponse.ts")).Content;
        Assert.Contains("export interface PaginationResponse<T>", pagination);
        Assert.Contains("items: T[];", pagination);

        string userRole = result.BuildFiles.Single(f => f.Path.EndsWith("UserRole.ts")).Content;
        Assert.Contains("export enum UserRole", userRole);
        Assert.Contains("Support = 2,", userRole);
    }

    [Fact]
    public void SeparatedFiles_GeneratesResolvableImports()
    {
        var result = GenerateSeparatedFiles("test");

        string createOrder = result.BuildFiles
            .Single(f => f.Path.EndsWith("CreateOrderRequestCommand.ts")).Content;
        Assert.Contains("import { OrderSummary } from", createOrder);
        Assert.Contains("import { OrderLine } from", createOrder);
        Assert.Contains("import { ICommand } from", createOrder);

        string user = result.BuildFiles.Single(f => f.Path.EndsWith("User.ts")).Content;
        Assert.Contains("import { IEntity } from", user);
        Assert.Contains("import { UserRole } from", user);
        Assert.Contains("import { Address } from", user);
    }

    [Fact]
    public void OneFile_GeneratesAllTypes()
    {
        string generated = GenerateOneFile();

        Assert.Contains("export interface ICommand<T>{ _?: T}", generated);
        Assert.Contains("export enum UserRole", generated);
        Assert.Contains("export class ChangeUserRoleRequestCommand implements ICommand<boolean>", generated);
        Assert.Contains("export class GetUsersRequestCommand implements ICommand<FoundUsers[]>", generated);
        Assert.Contains("export class CreateOrderRequestCommand implements ICommand<OrderSummary>", generated);
        Assert.Contains("export interface IEntity", generated);
        Assert.Contains("export interface IRequestCommand", generated);
        Assert.Contains("export interface User extends IEntity", generated);
        Assert.Contains("export interface Address", generated);
        Assert.Contains("export interface Money", generated);
        Assert.Contains("export interface OrderLine", generated);
        Assert.Contains("export interface OrderSummary extends IEntity", generated);
        Assert.Contains("export interface PaginationResponse<T>", generated);
        Assert.Contains("metadata?: { [key: string]: string };", generated);
        Assert.Contains("payload: any[];", generated);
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
    public void SeparatedFiles_WithAngularCommandProcessor_GeneratesFilesInRoot()
    {
        var result = new Generator()
            .TypeScript
            .SeparatedFiles()
            .SetRequestCommandInterfaceNameForGeneratedCommands("ICommand")
            .SetInterfaceFilter(typeof(IRequestCommand))
            .SetReturnTypeOfCommands(typeof(ICommand<>))
            .AddRangeOfCommandTypesToGenerate(typeof(IRequestCommand).Assembly.ExportedTypes)
            .AddCommandProcessor()
            .Angular()
            .GenerateMetadata()
            .Generate([typeof(ICommand<>), typeof(IRequestCommand)])
            .Build("test");

        var commandProcessor = result.BuildFiles
            .Single(f => f.Path.EndsWith("webCommandProcessor.ts"));
        Assert.Equal(BuildFiLeType.CommandProcessor, commandProcessor.BuildFiLeType);
        Assert.Contains("export class WebCommandProcessor extends BaseHttp", commandProcessor.Content);
        Assert.Contains("import { ICommand } from './ICommand';", commandProcessor.Content);
        Assert.Contains("import { AppConfig } from './config';", commandProcessor.Content);
        Assert.Contains("import { BaseHttp } from './base.http';", commandProcessor.Content);
        Assert.Contains("async executeAsync<T>(command: ICommand<T>): Promise<T>", commandProcessor.Content);
        Assert.Contains("execute<TResult>(command: ICommand<TResult>): Observable<TResult>", commandProcessor.Content);

        var baseHttp = result.BuildFiles.Single(f => f.Path.EndsWith("base.http.ts"));
        Assert.Contains("export class BaseHttp", baseHttp.Content);

        var config = result.BuildFiles.Single(f => f.Path.EndsWith("config.ts"));
        Assert.Contains("export interface AppSettings {", config.Content);
        Assert.Contains("commandUrl: string;", config.Content);
        Assert.Contains("export class AppConfig", config.Content);
        Assert.Contains("provideAppConfig", config.Content);
        Assert.DoesNotContain("environment", config.Content);

        var index = result.BuildFiles.Single(f => f.BuildFiLeType == BuildFiLeType.IndexFile);
        Assert.Contains("export * from \"./webCommandProcessor\";", index.Content);
        Assert.Contains("export * from \"./base.http\";", index.Content);
        Assert.Contains("export * from \"./config\";", index.Content);

        var api = result.BuildFiles.Single(f => f.Path == Path.Combine("test", "api.ts"));
        Assert.DoesNotContain("webCommandProcessor", api.Content);
    }

    [Fact]
    public void SeparatedFiles_WithReactCommandProcessor_GeneratesFilesInRoot()
    {
        var result = new Generator()
            .TypeScript
            .SeparatedFiles()
            .SetRequestCommandInterfaceNameForGeneratedCommands("ICommand")
            .SetInterfaceFilter(typeof(IRequestCommand))
            .SetReturnTypeOfCommands(typeof(ICommand<>))
            .AddRangeOfCommandTypesToGenerate(typeof(IRequestCommand).Assembly.ExportedTypes)
            .AddCommandProcessor()
            .React()
            .GenerateMetadata()
            .Generate([typeof(ICommand<>), typeof(IRequestCommand)])
            .Build("test");

        var commandProcessor = result.BuildFiles
            .Single(f => f.Path.EndsWith("webCommandProcessor.ts"));
        Assert.Equal(BuildFiLeType.CommandProcessor, commandProcessor.BuildFiLeType);
        Assert.Contains("export class WebCommandProcessor {", commandProcessor.Content);
        Assert.Contains("import { ICommand } from './ICommand';", commandProcessor.Content);
        Assert.Contains("import { getCommandUrl } from './config';", commandProcessor.Content);
        Assert.Contains("async executeAsync<T>(command: ICommand<T>): Promise<T>", commandProcessor.Content);
        Assert.Contains("execute<TResult>(command: ICommand<TResult>): Promise<TResult>", commandProcessor.Content);
        Assert.Contains("export interface WebCommandHttpClient {", commandProcessor.Content);
        Assert.Contains("export interface WebCommandError extends Error {", commandProcessor.Content);
        Assert.DoesNotContain("WebCommandException", commandProcessor.Content);

        var config = result.BuildFiles.Single(f => f.Path.EndsWith("config.ts"));
        Assert.Contains("export interface CommandSettings {", config.Content);
        Assert.Contains("export function configureCommands(", config.Content);
        Assert.Contains("export function getCommandUrl(): string", config.Content);
        Assert.Contains("export async function loadCommandConfig(", config.Content);
        Assert.DoesNotContain("environment", config.Content);

        var hook = result.BuildFiles.Single(f => f.Path.EndsWith("useWebCommand.ts"));
        Assert.Contains("export function CommandProvider(", hook.Content);
        Assert.Contains("export function useWebCommandProcessor(): WebCommandProcessor", hook.Content);
        Assert.Contains("export function useWebCommand()", hook.Content);

        var index = result.BuildFiles.Single(f => f.BuildFiLeType == BuildFiLeType.IndexFile);
        Assert.Contains("export * from \"./webCommandProcessor\";", index.Content);
        Assert.Contains("export * from \"./config\";", index.Content);
        Assert.Contains("export * from \"./useWebCommand\";", index.Content);

        var api = result.BuildFiles.Single(f => f.Path == Path.Combine("test", "api.ts"));
        Assert.DoesNotContain("webCommandProcessor", api.Content);
    }

    [Fact]
    public void SeparatedFiles_WithoutCommandProcessor_GeneratesNoCommandProcessorFiles()
    {
        var result = GenerateSeparatedFiles("test");

        Assert.DoesNotContain(result.BuildFiles, f => f.Path.EndsWith("webCommandProcessor.ts"));
        Assert.DoesNotContain(result.BuildFiles, f => f.BuildFiLeType == BuildFiLeType.CommandProcessor);
    }

    [Fact]
    public void Save_WritesGeneratedFilesToDisk()
    {
        string outputDirectory = Path.Combine(Path.GetTempPath(), "ATK.TypeForge.Sample", Guid.NewGuid().ToString("N"));
        try
        {
            GenerateSeparatedFiles(outputDirectory).Save(true);

            Assert.True(File.Exists(Path.Combine(outputDirectory, "index.ts")));
            Assert.True(File.Exists(Path.Combine(outputDirectory, "api.ts")));
            Assert.True(File.Exists(Path.Combine(outputDirectory, "ICommand.ts")));
            Assert.True(File.Exists(Path.Combine(outputDirectory,
                "ATK", "TypeForge", "Sample", "Contracts", "api.ts")));
            Assert.True(File.Exists(Path.Combine(outputDirectory,
                "ATK", "TypeForge", "Sample", "Contracts", "User.ts")));

            var oneFile = new Generator()
                .TypeScript
                .OneFile()
                .SetRequestCommandInterfaceNameForGeneratedCommands("ICommand")
                .SetInterfaceFilter(typeof(IRequestCommand))
                .SetReturnTypeOfCommands(typeof(ICommand<>))
                .AddRangeOfCommandTypesToGenerate(typeof(IRequestCommand).Assembly.ExportedTypes)
                .AddRangeOfExtraTypesToGenerate(typeof(IRequestCommand).Assembly.ExportedTypes)
                .GenerateMetadata()
                .GenerateString()
                .Save(new DirectoryInfo(outputDirectory), "all-in-one.ts");

            Assert.True(File.Exists(Path.Combine(outputDirectory, "all-in-one.ts")));
            Assert.Contains("export interface User extends IEntity", oneFile.TransformedText);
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
