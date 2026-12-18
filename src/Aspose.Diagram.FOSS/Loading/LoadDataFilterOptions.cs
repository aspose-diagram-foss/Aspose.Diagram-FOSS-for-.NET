namespace Aspose.Diagram
{
    /// <summary>
    /// Represents the options to filter data when loading diagram from template.
    /// </summary>
    public enum LoadDataFilterOptions
    {
        /// <summary>
        /// Load all
        /// </summary>
        All = 0x7FFFFFFF, 
        /// <summary>
        /// Load document properties
        /// </summary>
        DocumentProperties = 0x00000001,
        /// <summary>
        /// Load VBA projects
        /// </summary>
        VBA = 0x00000002,
        /// <summary>
        /// Load SolutionXML
        /// </summary>
        SolutionXML = 0x00000004,
        /// <summary>
        /// Load Font
        /// </summary>
        Font = 0x00000008,
        /// <summary>
        /// Load Page foreground
        /// </summary>
        ForegroundPage = 0x00000010,
    }
}
