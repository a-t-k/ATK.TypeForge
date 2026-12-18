using ATK.TypeForge.Rendering;
using static Xunit.Assert;

namespace ATK.TypeForge.Tests
{
    public class PhpTypeNameResolverTests
    {
        private readonly PhpTypeNameResolver resolver = new();

        [Fact]
        public void Resolve_SimpleTypes_Works()
        {
            True(this.resolver.Resolve(typeof(int)) == "int");
            True(this.resolver.Resolve(typeof(long)) == "int");
            True(this.resolver.Resolve(typeof(byte)) == "int");
            True(this.resolver.Resolve(typeof(float)) == "float");
            True(this.resolver.Resolve(typeof(decimal)) == "float");
            True(this.resolver.Resolve(typeof(bool)) == "bool");
            True(this.resolver.Resolve(typeof(string)) == "string");
            True(this.resolver.Resolve(typeof(char)) == "string");
            True(this.resolver.Resolve(typeof(Guid)) == "string");
            True(this.resolver.Resolve(typeof(DateTime)) == "string");
            True(this.resolver.Resolve(typeof(DateOnly)) == "string");
            True(this.resolver.Resolve(typeof(TimeSpan)) == "string");
            True(this.resolver.Resolve(typeof(DateTimeOffset)) == "string");
            True(this.resolver.Resolve(typeof(object)) == "mixed");
        }

        [Fact]
        public void Resolve_NullableTypes_Works()
        {
            True(this.resolver.Resolve(typeof(int?)) == "?int");
            True(this.resolver.Resolve(typeof(bool?)) == "?bool");
            True(this.resolver.Resolve(typeof(DateTimeOffset?)) == "?string");
        }

        [Fact]
        public void Resolve_Collections_Works()
        {
            True(this.resolver.Resolve(typeof(int[])) == "array");
            True(this.resolver.Resolve(typeof(object[])) == "array");
            True(this.resolver.Resolve(typeof(List<string>)) == "array");
            True(this.resolver.Resolve(typeof(IEnumerable<User>)) == "array");
            True(this.resolver.Resolve(typeof(Dictionary<string, int>)) == "array");
        }

        [Fact]
        public void Resolve_GenericTypes_Works()
        {
            True(this.resolver.Resolve(typeof(PaginationResponse<User>)) == "PaginationResponse");
            True(this.resolver.Resolve(typeof(PaginationResponse<>)) == "PaginationResponse");
            True(this.resolver.Resolve(typeof(ICommand<bool>)) == "ICommand");
            True(this.resolver.Resolve(typeof(ICommand<>)) == "ICommand");
        }

        [Fact]
        public void ResolveDocType_Collections_Works()
        {
            True(this.resolver.ResolveDocType(typeof(List<User>)) == "User[]");
            True(this.resolver.ResolveDocType(typeof(IEnumerable<User>)) == "User[]");
            True(this.resolver.ResolveDocType(typeof(object[])) == "mixed[]");
            True(this.resolver.ResolveDocType(typeof(Dictionary<string, int>)) == "array<string, int>");
        }

        [Fact]
        public void ResolveDocType_GenericTypes_Works()
        {
            True(this.resolver.ResolveDocType(typeof(PaginationResponse<User>)) == "PaginationResponse<User>");
            True(this.resolver.ResolveDocType(typeof(ICommand<bool>)) == "ICommand<bool>");
            True(this.resolver.ResolveDocType(typeof(ICommand<IEnumerable<FoundUsers>>)) == "ICommand<FoundUsers[]>");
        }

        [Fact]
        public void ResolveDocType_NullableTypes_Works()
        {
            True(this.resolver.ResolveDocType(typeof(int?)) == "int|null");
            True(this.resolver.ResolveDocType(typeof(DateTimeOffset?)) == "string|null");
        }
    }
}
