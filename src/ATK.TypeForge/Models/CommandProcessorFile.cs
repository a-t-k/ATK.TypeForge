namespace ATK.TypeForge.Models
{
    public class CommandProcessorFile
    {
        public string FileName { get; set; }

        public string Content { get; set; }

        /// <summary>
        /// Name of the exported type when it differs from the file name without extension,
        /// for example WebCommandProcessor for web_command_processor.rs.
        /// </summary>
        public string TypeName { get; set; }
    }
}