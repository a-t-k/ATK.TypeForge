using ATK.TypeForge.Rendering;

namespace ATK.TypeForge.Generators.TypeScript
{
    public class TypeScriptGenerator : IGenerator
    {
        private readonly ILanguageRenderer renderer = new TypeScriptRenderer();

        public IOneFileGenerator OneFile() => new OneFileGenerator(this.renderer);

        public ISeparatedFilesGenerator SeparatedFiles() => new SeparatedFilesGenerator(this.renderer);
    }
}
