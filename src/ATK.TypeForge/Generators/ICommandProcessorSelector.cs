namespace ATK.TypeForge.Generators
{
    public interface ICommandProcessorSelector
    {
        /// <summary>
        /// Delivers the Angular command processor files (webCommandProcessor.ts, base.http.ts, config.ts)
        /// in the root folder next to the generated types. The command URL is read at runtime from a
        /// configuration the consumer provides in Angular.
        /// </summary>
        ISeparatedFilesGenerator Angular();

        /// <summary>
        /// Delivers the PHP command processor files (WebCommandProcessor.php, CommandException.php)
        /// in the root folder next to the generated types. The command URL is passed to the constructor.
        /// </summary>
        ISeparatedFilesGenerator Php();

        /// <summary>
        /// Delivers the Python command processor file (WebCommandProcessor.py) in the root folder next
        /// to the generated types. The command URL is passed to the constructor.
        /// </summary>
        ISeparatedFilesGenerator Python();
    }
}