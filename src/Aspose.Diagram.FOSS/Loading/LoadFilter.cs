namespace Aspose.Diagram
{
    /// <summary>
    /// Represents the filter that provides options for loading data when loading diagram from template.
    /// </summary>
    /// <remarks>
    /// User may specify the filter options or implement their own LoadFilter to specify how to load data.
    /// </remarks>
    ///// <example>
    ///// The following example shows how to determine the filter options according to page's properties. 
    ///// <code>
    ///// [C#]
    ///// LoadOptions opts = new LoadOptions();
    ///// opts.LoadFilter = new LoadFilterPage();
    ///// Diagram diagram = new Diagram("template.vsdx", opts);
    ///// //Custom LoadFilter implementation
    ///// class LoadFilterPage : LoadFilter
    ///// {
    /////     public override void StartPage(Page page) 
    /////     {
    /////         if (page.Name == "Page-1")
    /////         {
    /////             LoadDataFilterOptions = LoadDataFilterOptions.All;
    /////         }
    /////         else
    /////         {
    /////             LoadDataFilterOptions = LoadDataFilterOptions.DocumentProperties;
    /////         }
    /////     }
    ///// }
    ///// </code>
    ///// </example>
    public class LoadFilter
    {
        /// <summary>
        /// The default filter options used by this filter.
        /// </summary>
        private LoadDataFilterOptions m_LoadDataFilterOptions;

        /// <summary>
        /// Constructs one LoadFilter with default filter options LoadDataFilterOptions.All.
        /// </summary>
        public LoadFilter()
        {
            m_LoadDataFilterOptions = LoadDataFilterOptions.All;
        }
        /// <summary>
        /// Constructs one LoadFilter with given filter options.
        /// </summary>
        /// <param name="opts">the default filter options</param>
        public LoadFilter(LoadDataFilterOptions opts)
        {
            m_LoadDataFilterOptions = opts;
        }
        /// <summary>
        /// The filter options to denote what data should be loaded.
        /// </summary>
        public LoadDataFilterOptions LoadDataFilterOptions
        {
            get { return m_LoadDataFilterOptions; }
            set { m_LoadDataFilterOptions = value; }
        }
      
    }
}
