namespace ATK.TypeForge.Templates.Rust.SeparatedFiles.CodeGenerationWarning;

public partial class CodeGenerationWarning
{
    public bool IncludeImports { get; set; } = true;

    public static class Settings
    {
        public static string ToolName => "ATK.TypeForge";
    }
}
