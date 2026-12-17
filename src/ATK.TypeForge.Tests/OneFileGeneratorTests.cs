namespace ATK.TypeForge.Tests
{
    public class OneFileGeneratorTests
    {
        [Fact]
        public void GenerateWithOneFileGeneratorWorks()
        {
            var generator = new Generator()
                .TypeScript()
                .OneFile()
                .SetRequestCommandInterfaceNameForGeneratedCommands("ICommand")
                .SetInterfaceFilter(typeof(IRequestCommand))
                .SetReturnTypeOfCommands(typeof(ICommand<>))
                .AddRangeOfCommandTypesToGenerate(typeof(UserRoles).Assembly.ExportedTypes)
                .AddRangeOfExtraTypesToGenerate(typeof(UserRoles).Assembly.ExportedTypes)
                .GenerateMetadata()
                .GenerateString();

            string? transformedText = generator.TransformedText;

            bool enumExists = transformedText.Contains("export enum UserRoles");
            bool classExists =
                transformedText.Contains("export class ChangeUserRoleRequestCommand implements ICommand<boolean>");
            bool requestCommandInterfaceExists = transformedText.Contains("export interface ICommand<T>{ _?: T}");
            bool genericTypePropertyHasFullName = transformedText.Contains("users: PaginationResponse<User>;");
            bool documentationOfGetUserRequestCommand =
                transformedText.Contains("Simple command to get users. Can be filtered and paged.");

            Assert.True(enumExists);
            Assert.True(classExists);
            Assert.True(requestCommandInterfaceExists);
            Assert.True(genericTypePropertyHasFullName);
            Assert.True(documentationOfGetUserRequestCommand);
        }

        [Fact]
        public void GenerateWithOneFileGenerator_RendersInterfaces()
        {
            var generator = new Generator()
                .TypeScript()
                .OneFile()
                .SetRequestCommandInterfaceNameForGeneratedCommands("ICommand")
                .SetInterfaceFilter(typeof(IRequestCommand))
                .SetReturnTypeOfCommands(typeof(ICommand<>))
                .AddRangeOfCommandTypesToGenerate(typeof(UserRoles).Assembly.ExportedTypes)
                .AddRangeOfExtraTypesToGenerate(typeof(UserRoles).Assembly.ExportedTypes)
                .GenerateMetadata()
                .GenerateString();

            string? transformedText = generator.TransformedText;

            Assert.Contains("export interface IEntity", transformedText);
            Assert.Contains("export interface IRequestCommand", transformedText);
        }

        [Fact]
        public void TwoGeneratorsWithDifferentInterfaceNames_DoNotInterfere()
        {
            var first = new Generator()
                .TypeScript()
                .OneFile()
                .SetRequestCommandInterfaceNameForGeneratedCommands("IFirstCommand")
                .SetInterfaceFilter(typeof(IRequestCommand))
                .SetReturnTypeOfCommands(typeof(ICommand<>))
                .AddRangeOfCommandTypesToGenerate([typeof(ChangeUserRoleRequestCommand)])
                .GenerateMetadata()
                .GenerateString().TransformedText;

            var second = new Generator()
                .TypeScript()
                .OneFile()
                .SetRequestCommandInterfaceNameForGeneratedCommands("ISecondCommand")
                .SetInterfaceFilter(typeof(IRequestCommand))
                .SetReturnTypeOfCommands(typeof(ICommand<>))
                .AddRangeOfCommandTypesToGenerate([typeof(ChangeUserRoleRequestCommand)])
                .GenerateMetadata()
                .GenerateString().TransformedText;

            Assert.Contains("export interface IFirstCommand<T>", first);
            Assert.Contains("implements IFirstCommand<boolean>", first);
            Assert.Contains("export interface ISecondCommand<T>", second);
            Assert.Contains("implements ISecondCommand<boolean>", second);
        }
    }
}
