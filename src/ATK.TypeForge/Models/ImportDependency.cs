namespace ATK.TypeForge.Models
{
    public class ImportDependency
    {
        public string Name { get; set; }
        public string Path { get; set; }
        public string Namespace { get; set; }
        public string CurrentNamespace { get; set; }
        public string ModuleName { get; set; }
        public bool IsSameNamespace { get; set; }
    }
}
