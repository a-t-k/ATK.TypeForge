using ATK.TypeForge.Rendering;
using ATK.TypeForge.Tools.GeneratorTypes;
using static Xunit.Assert;

namespace ATK.TypeForge.Tests
{
    public class InheritanceTests
    {
        [Fact]
        public void Generate_Works()
        {
            var meta = ClassGeneratorType.Get(typeof(MyDerivedTestClass), null, new TypeScriptTypeNameResolver());
            NotNull(meta);
            True(meta.BaseTypeName == "MyBaseClass<MyGenericType>");
            True(meta.Name == "MyDerivedTestClass");
            True(meta.Members.Count() == 2);

            meta = ClassGeneratorType.Get(typeof(MyBaseClass<>), null, new TypeScriptTypeNameResolver());
            NotNull(meta);
            True(meta.BaseTypeName == string.Empty);
            True(meta.Name == "MyBaseClass<T>");
            True(meta.Members.Count() == 1);
        }

        private class MyDerivedTestClass : MyBaseClass<MyGenericType>
        {
            public int Id { get; set; }
            public string Name { get; set; } = string.Empty;
        }

        private class MyBaseClass<T>
        {
            public T Data { get; set; } = default!;
        }

        private class MyGenericType
        {
        }
    }
}
