using ATK.TypeForge.Rendering;
using static Xunit.Assert;

namespace ATK.TypeForge.Tests
{
    public class PythonTypeNameResolverTests
    {
        private readonly PythonTypeNameResolver resolver = new();

        [Fact]
        public void Resolve_SimpleTypes_Works()
        {
            True(this.resolver.Resolve(typeof(int)) == "int");
            True(this.resolver.Resolve(typeof(long)) == "int");
            True(this.resolver.Resolve(typeof(byte)) == "int");
            True(this.resolver.Resolve(typeof(float)) == "float");
            True(this.resolver.Resolve(typeof(decimal)) == "float");
            True(this.resolver.Resolve(typeof(bool)) == "bool");
            True(this.resolver.Resolve(typeof(string)) == "str");
            True(this.resolver.Resolve(typeof(char)) == "str");
            True(this.resolver.Resolve(typeof(Guid)) == "str");
            True(this.resolver.Resolve(typeof(DateTime)) == "str");
            True(this.resolver.Resolve(typeof(DateOnly)) == "str");
            True(this.resolver.Resolve(typeof(TimeSpan)) == "str");
            True(this.resolver.Resolve(typeof(DateTimeOffset)) == "str");
            True(this.resolver.Resolve(typeof(object)) == "Any");
        }

        [Fact]
        public void Resolve_NullableTypes_Works()
        {
            True(this.resolver.Resolve(typeof(int?)) == "int | None");
            True(this.resolver.Resolve(typeof(bool?)) == "bool | None");
            True(this.resolver.Resolve(typeof(DateTimeOffset?)) == "str | None");
        }

        [Fact]
        public void Resolve_Collections_Works()
        {
            True(this.resolver.Resolve(typeof(int[])) == "list[int]");
            True(this.resolver.Resolve(typeof(object[])) == "list[Any]");
            True(this.resolver.Resolve(typeof(List<string>)) == "list[str]");
            True(this.resolver.Resolve(typeof(IEnumerable<User>)) == "list[User]");
            True(this.resolver.Resolve(typeof(Dictionary<string, int>)) == "dict[str, int]");
        }

        [Fact]
        public void Resolve_GenericTypes_Works()
        {
            True(this.resolver.Resolve(typeof(PaginationResponse<User>)) == "PaginationResponse[User]");
            True(this.resolver.Resolve(typeof(PaginationResponse<>)) == "PaginationResponse");
            True(this.resolver.Resolve(typeof(ICommand<bool>)) == "ICommand[bool]");
            True(this.resolver.Resolve(typeof(ICommand<>)) == "ICommand");
        }

        [Fact]
        public void ResolveDocType_Collections_Works()
        {
            True(this.resolver.ResolveDocType(typeof(List<User>)) == "list[User]");
            True(this.resolver.ResolveDocType(typeof(IEnumerable<User>)) == "list[User]");
            True(this.resolver.ResolveDocType(typeof(object[])) == "list[Any]");
            True(this.resolver.ResolveDocType(typeof(Dictionary<string, int>)) == "dict[str, int]");
        }

        [Fact]
        public void ResolveDocType_GenericTypes_Works()
        {
            True(this.resolver.ResolveDocType(typeof(PaginationResponse<User>)) == "PaginationResponse[User]");
            True(this.resolver.ResolveDocType(typeof(ICommand<bool>)) == "ICommand[bool]");
            True(this.resolver.ResolveDocType(typeof(ICommand<IEnumerable<FoundUsers>>)) == "ICommand[list[FoundUsers]]");
            True(this.resolver.ResolveDocType(typeof(PaginationResponse<>)) == "PaginationResponse[T]");
        }

        [Fact]
        public void ResolveDocType_NullableTypes_Works()
        {
            True(this.resolver.ResolveDocType(typeof(int?)) == "int | None");
            True(this.resolver.ResolveDocType(typeof(DateTimeOffset?)) == "str | None");
        }
    }
}
