using ATK.TypeForge.Rendering;
using ATK.TypeForge.Tools.GeneratorTypes;
using static Xunit.Assert;

namespace ATK.TypeForge.Tests
{
    public class ClassGeneratorTypeTests
    {
        [Fact]
        public void Generate_Works()
        {
            var meta = ClassGeneratorType.Get(typeof(GenerateTestClass), null, Resolver);
            NotNull(meta);
            meta = ClassGeneratorType.Get(typeof(PaginationResponse<>), null, Resolver);
            NotNull(meta);
            meta = ClassGeneratorType.Get(typeof(GetUsersRequestCommand), null, Resolver);
            NotNull(meta);

            // test that interface detection works
            meta = ClassGeneratorType.Get(typeof(GenerateTestClassWithInterface), null, Resolver);
            NotNull(meta);
            True(meta.ImplementsInterfaceTypeNames.Any());
        }

        [Fact]
        public void Generate_Command_Works()
        {
            var meta = ClassGeneratorType.Get(typeof(SaveStrukturelementenOrderInOrgaRequestCommand), null, Resolver);
            NotNull(meta);
            Contains(meta.Members, x => x.PropertyTypeName == "OrderedItem<number>[]");
        }

        [Fact]
        public void Generate_GenericInterface_Works()
        {
            var meta = ClassGeneratorType.Get(typeof(ClassWithGenericInterface), null, Resolver);
            NotNull(meta);
            Contains(meta.ImplementsInterfaceTypeNames, x => x == "IGenericInterface<number>");
        }

        private static readonly ITypeNameResolver Resolver = new TypeScriptTypeNameResolver();

        private class ClassWithGenericInterface : IGenericInterface<int>
        {
        }

        private interface IGenericInterface<T>
        {
        }

        [Fact]
        public void Generate_Struct_Works()
        {
            var meta = ClassGeneratorType.Get(typeof(TestStruct), null, Resolver);
            NotNull(meta);
            True(meta.Kind == ATK.TypeForge.Models.GeneratorTypeKind.Class);
            True(meta.BaseTypeName == string.Empty);
            Contains(meta.Members, x => x.PropertyTypeName == "string");
            Contains(meta.Members, x => x.PropertyTypeName == "number");
        }

        [Fact]
        public void Generate_RecordStruct_Works()
        {
            var meta = ClassGeneratorType.Get(typeof(TestRecordStruct), null, Resolver);
            NotNull(meta);
            True(meta.Kind == ATK.TypeForge.Models.GeneratorTypeKind.Class);
            True(meta.BaseTypeName == string.Empty);
            Contains(meta.Members, x => x.PropertyTypeName == "string");
            Contains(meta.Members, x => x.PropertyTypeName == "number");
        }

        [Fact]
        public void Generate_Record_Works()
        {
            var meta = ClassGeneratorType.Get(typeof(TestRecord), null, Resolver);
            NotNull(meta);
            True(meta.Kind == ATK.TypeForge.Models.GeneratorTypeKind.Class);
            True(meta.BaseTypeName == string.Empty);
            Contains(meta.Members, x => x.PropertyTypeName == "string");
            Contains(meta.Members, x => x.PropertyTypeName == "number");
        }

        private struct TestStruct
        {
            public string Name { get; set; }
            public int Age { get; set; }
        }

        private record struct TestRecordStruct(string Name, int Age);

        private record TestRecord(string Name, int Age);

        private class GenerateTestClass
        {
            public int Id { get; set; }
            public string Name { get; set; } = "";
        }

        private class GenerateTestClassWithInterface : IGenerateTestInterface
        {
            public int Id { get; set; }
            public string Name { get; set; } = "";
        }

        private interface IGenerateTestInterface
        {
        }

        private class SaveStrukturelementenOrderInOrgaRequestCommand : IRequestCommand, ICommand<ApiResponse<bool>>
        {
            public long ParentStrukturElementId { get; }
            public OrderedItem<long>[] StrukturelementenOrder { get; }

            /// <summary>Initializes a new instance of the <see cref="T:System.Object" /> class.</summary>
            public SaveStrukturelementenOrderInOrgaRequestCommand(long parentStrukturElementId,
                OrderedItem<long>[] strukturelementenOrder)
            {
                this.ParentStrukturElementId = parentStrukturElementId;
                this.StrukturelementenOrder = strukturelementenOrder;
            }
        }

        private class ApiResponse<T>
        {
        }

        private class OrderedItem<T>
        {
            public int Order { get; set; }
            public T Item { get; set; } = default!;
        }
    }
}
