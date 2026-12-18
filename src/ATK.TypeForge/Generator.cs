using ATK.TypeForge.Generators;
using ATK.TypeForge.Generators.Php;
using ATK.TypeForge.Generators.TypeScript;

namespace ATK.TypeForge;

public class Generator
{
    public IGenerator TypeScript { get; } = new TypeScriptGenerator();

    public IGenerator Php { get; } = new PhpGenerator();
}
