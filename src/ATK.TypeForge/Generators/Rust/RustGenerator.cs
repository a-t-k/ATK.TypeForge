using ATK.TypeForge.Rendering;

namespace ATK.TypeForge.Generators.Rust
{
    public class RustGenerator : IGenerator
    {
        private readonly ILanguageRenderer renderer = new RustRenderer();

        public IOneFileGenerator OneFile() => new OneFileGenerator(this.renderer);

        public ISeparatedFilesGenerator SeparatedFiles() => new SeparatedFilesGenerator(this.renderer);
    }
}
