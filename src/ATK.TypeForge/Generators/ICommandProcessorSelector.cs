namespace ATK.TypeForge.Generators
{
    public interface ICommandProcessorSelector
    {
        /// <summary>
        /// Delivers the Angular command processor files (commandProcessor.ts, base.http.ts, config.ts)
        /// in the root folder next to the generated types. The command URL is read at runtime from a
        /// configuration the consumer provides in Angular.
        /// </summary>
        ISeparatedFilesGenerator Angular();
    }
}