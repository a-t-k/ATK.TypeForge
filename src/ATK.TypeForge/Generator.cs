using ATK.TypeForge.Generators;
using ATK.TypeForge.Generators.Php;
using ATK.TypeForge.Generators.Python;
using ATK.TypeForge.Generators.Rust;
using ATK.TypeForge.Generators.TypeScript;

namespace ATK.TypeForge;

public class Generator
{
    public IGenerator TypeScript { get; } = new TypeScriptGenerator();

    public IGenerator Php { get; } = new PhpGenerator();

    public IGenerator Python { get; } = new PythonGenerator();

    public IGenerator Rust { get; } = new RustGenerator();
}
