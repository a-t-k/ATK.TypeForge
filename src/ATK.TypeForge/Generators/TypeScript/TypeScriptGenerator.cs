using ATK.TypeForge.Generators.TypeScript.OneFile;
using ATK.TypeForge.Generators.TypeScript.SeparatedFiles;

namespace ATK.TypeForge.Generators.TypeScript
{
    public class TypeScriptGenerator
    {
        public OneFileGenerator OneFile() => new();

        public SeparatedFilesGenerator SeparatedFiles() => new();
    }
}
