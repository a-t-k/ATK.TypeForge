namespace ATK.TypeForge.Generators
{
    public interface IGenerator
    {
        IOneFileGenerator OneFile();

        ISeparatedFilesGenerator SeparatedFiles();
    }
}
