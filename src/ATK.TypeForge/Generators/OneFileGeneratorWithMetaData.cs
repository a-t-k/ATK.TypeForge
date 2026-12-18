using System;
using System.IO;
using System.Linq;
using System.Text;
using ATK.TypeForge.Models;
using ATK.TypeForge.Rendering;

namespace ATK.TypeForge.Generators
{
    public class OneFileGeneratorWithMetaData(
        GeneratorType[] metadata,
        string requestCommandInterfaceName,
        ILanguageRenderer renderer) : IOneFileGeneratorWithMetaData
    {
        public string TransformedText { get; private set; }

        public IOneFileGeneratorWithMetaData GenerateString()
        {
            var generated = new StringBuilder();

            generated.Append(renderer.RenderFileHeader());
            generated.Append(renderer.RenderWarning()).Append(Environment.NewLine);

            generated.Append(renderer.RenderCommandInterface(requestCommandInterfaceName))
                .Append(Environment.NewLine);

            foreach (var enumeration in metadata.Where(x => x.Kind == GeneratorTypeKind.Enum))
            {
                generated.Append(renderer.RenderEnum(enumeration)).Append(Environment.NewLine);
            }

            foreach (var command in metadata.Where(x => x.Kind == GeneratorTypeKind.CommandClass))
            {
                generated.Append(renderer.RenderCommand(command)).Append(Environment.NewLine);
            }

            foreach (var type in metadata.Where(x => x.Kind is GeneratorTypeKind.Class or GeneratorTypeKind.Interface))
            {
                if (type.Type?.IsGenericTypeDefinition == true && type.Name == requestCommandInterfaceName)
                {
                    continue;
                }

                string generatedType = type.Kind == GeneratorTypeKind.Interface
                    ? renderer.RenderInterface(type)
                    : renderer.RenderClass(type);
                generated.Append(generatedType).Append(Environment.NewLine);
            }

            this.TransformedText = generated.ToString();
            return this;
        }

        public IOneFileGeneratorWithMetaData Save(DirectoryInfo directory, string fileName)
        {
            if (directory.Exists)
            {
                string path = Path.Combine(directory.FullName, fileName);
                File.WriteAllText(path, this.TransformedText, renderer.FileEncoding);
            }

            return this;
        }

        public BuildedZipFile ToZip(string fileName) =>
            new([(fileName, this.TransformedText)], renderer.FileEncoding);
    }
}
