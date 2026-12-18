using ATK.TypeForge.Rendering;

namespace ATK.TypeForge.Generators.Python
{
    public class PythonGenerator : IGenerator
    {
        private readonly ILanguageRenderer renderer = new PythonRenderer();

        public IOneFileGenerator OneFile() => new OneFileGenerator(this.renderer);

        public ISeparatedFilesGenerator SeparatedFiles() => new SeparatedFilesGenerator(this.renderer);
    }
}
