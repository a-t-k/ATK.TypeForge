using System;
using System.Globalization;

namespace ATK.TypeForge.Templates.SeparatedFiles.CodeGenerationWarning;

public partial class CodeGenerationWarning
{
    public static class Settings
    {
        public static string GenerationTime => DateTime.UtcNow.ToString(CultureInfo.InvariantCulture);
        public static string ToolName => "ATK.TypeForge";
        public static string Version => Environment.Version.ToString();
    }
}
