using ATK.TypeForge.Rendering;

namespace ATK.TypeForge.Generators.Php
{
    public class PhpGenerator : IGenerator
    {
        private readonly ILanguageRenderer renderer = new PhpRenderer();

        public IOneFileGenerator OneFile() => new OneFileGenerator(this.renderer);

        public ISeparatedFilesGenerator SeparatedFiles() => new SeparatedFilesGenerator(this.renderer);
    }
}
