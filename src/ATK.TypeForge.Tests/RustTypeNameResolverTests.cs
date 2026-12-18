using ATK.TypeForge.Rendering;
using static Xunit.Assert;

namespace ATK.TypeForge.Tests
{
    public class RustTypeNameResolverTests
    {
        private readonly RustTypeNameResolver resolver = new();

        [Fact]
        public void Resolve_SimpleTypes_Works()
        {
            True(this.resolver.Resolve(typeof(sbyte)) == "i8");
            True(this.resolver.Resolve(typeof(byte)) == "u8");
            True(this.resolver.Resolve(typeof(short)) == "i16");
            True(this.resolver.Resolve(typeof(ushort)) == "u16");
            True(this.resolver.Resolve(typeof(int)) == "i32");
            True(this.resolver.Resolve(typeof(uint)) == "u32");
            True(this.resolver.Resolve(typeof(long)) == "i64");
            True(this.resolver.Resolve(typeof(ulong)) == "u64");
            True(this.resolver.Resolve(typeof(float)) == "f32");
            True(this.resolver.Resolve(typeof(double)) == "f64");
            True(this.resolver.Resolve(typeof(decimal)) == "f64");
            True(this.resolver.Resolve(typeof(bool)) == "bool");
            True(this.resolver.Resolve(typeof(string)) == "String");
            True(this.resolver.Resolve(typeof(char)) == "String");
            True(this.resolver.Resolve(typeof(Guid)) == "String");
            True(this.resolver.Resolve(typeof(DateTime)) == "String");
            True(this.resolver.Resolve(typeof(DateOnly)) == "String");
            True(this.resolver.Resolve(typeof(TimeSpan)) == "String");
            True(this.resolver.Resolve(typeof(DateTimeOffset)) == "String");
            True(this.resolver.Resolve(typeof(object)) == "serde_json::Value");
        }

        [Fact]
        public void Resolve_NullableTypes_Works()
        {
            True(this.resolver.Resolve(typeof(int?)) == "Option<i32>");
            True(this.resolver.Resolve(typeof(bool?)) == "Option<bool>");
            True(this.resolver.Resolve(typeof(DateTimeOffset?)) == "Option<String>");
        }

        [Fact]
        public void Resolve_Collections_Works()
        {
            True(this.resolver.Resolve(typeof(int[])) == "Vec<i32>");
            True(this.resolver.Resolve(typeof(object[])) == "Vec<serde_json::Value>");
            True(this.resolver.Resolve(typeof(List<string>)) == "Vec<String>");
            True(this.resolver.Resolve(typeof(IEnumerable<User>)) == "Vec<User>");
            True(this.resolver.Resolve(typeof(Dictionary<string, int>)) == "HashMap<String, i32>");
        }

        [Fact]
        public void Resolve_GenericTypes_Works()
        {
            True(this.resolver.Resolve(typeof(PaginationResponse<User>)) == "PaginationResponse<User>");
            True(this.resolver.Resolve(typeof(PaginationResponse<>)) == "PaginationResponse");
            True(this.resolver.Resolve(typeof(ICommand<bool>)) == "ICommand<bool>");
            True(this.resolver.Resolve(typeof(ICommand<>)) == "ICommand");
        }

        [Fact]
        public void ResolveDocType_Collections_Works()
        {
            True(this.resolver.ResolveDocType(typeof(List<User>)) == "Vec<User>");
            True(this.resolver.ResolveDocType(typeof(IEnumerable<User>)) == "Vec<User>");
            True(this.resolver.ResolveDocType(typeof(object[])) == "Vec<serde_json::Value>");
            True(this.resolver.ResolveDocType(typeof(Dictionary<string, int>)) == "HashMap<String, i32>");
        }

        [Fact]
        public void ResolveDocType_GenericTypes_Works()
        {
            True(this.resolver.ResolveDocType(typeof(PaginationResponse<User>)) == "PaginationResponse<User>");
            True(this.resolver.ResolveDocType(typeof(ICommand<bool>)) == "ICommand<bool>");
            True(this.resolver.ResolveDocType(typeof(ICommand<IEnumerable<FoundUsers>>)) == "ICommand<Vec<FoundUsers>>");
            True(this.resolver.ResolveDocType(typeof(PaginationResponse<>)) == "PaginationResponse<T>");
        }

        [Fact]
        public void ResolveDocType_NullableTypes_Works()
        {
            True(this.resolver.ResolveDocType(typeof(int?)) == "Option<i32>");
            True(this.resolver.ResolveDocType(typeof(DateTimeOffset?)) == "Option<String>");
        }
    }
}
