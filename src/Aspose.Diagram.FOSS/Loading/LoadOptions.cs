using System.Globalization;
using System.Collections;
namespace Aspose.Diagram
{
    /// <summary>
    /// Allows to specify additional options when loading a diagram into a Diagram object.
    /// </summary>
    public class LoadOptions
    {
        #region Private fields

        private LoadFileFormat format = LoadFileFormat.Vsdx;
        private ArrayList pages = new ArrayList();

        #endregion

        #region Public constructors

        /// <summary>
        /// Initializes a new instance of this class with default values.
        /// </summary>
        /// <remarks>Default file format is set as <see cref="Aspose.Diagram.LoadFileFormat">VSD</see>.</remarks>
        public LoadOptions() { }

        /// <summary>
        /// Initializes a new instance of this class with the format specified.
        /// </summary>
        /// <param name="format"><see cref="Aspose.Diagram.LoadFileFormat" /> load file format.</param>
        public LoadOptions(LoadFileFormat format)
        {
            this.format = format;
        }

        #endregion

        #region Public properties

        /// <summary>
        /// Specifies the format of the diagram to be loaded. Default is <see cref="Aspose.Diagram.LoadFileFormat">VSD</see>.
        /// Read/write <see cref="Aspose.Diagram.LoadFileFormat" />.
        /// </summary>
        public LoadFileFormat LoadFormat
        {
            get { return this.format; }
            set { this.format = value; }
        }

        /// <summary>
        /// Specifies the index of the pages to be loaded.
        /// </summary>
        public ArrayList Pages
        {
            get { return this.pages; }
            set { this.pages = value; }
        }

        private LoadFilter m_LoadFilter = new LoadFilter();
        /// <summary>
        /// The filter to denote how to load data.
        /// </summary>
        public LoadFilter LoadFilter
        {
            get { return m_LoadFilter; }
            set { m_LoadFilter = value; }
        }

        private AbstractInterruptMonitor m_InterruptMonitor;
        /// <summary>
        /// Gets and sets the interrupt monitor.
        /// </summary>
        public AbstractInterruptMonitor InterruptMonitor
        {
            get { return m_InterruptMonitor; }
            set { m_InterruptMonitor = value; }
        }


        private CultureInfo m_CultureInfo;
        /// <summary>
        /// Gets or sets the system culture info at the time the file was loaded.
        /// </summary>
        public CultureInfo CultureInfo
        {
            get
            {
                return m_CultureInfo;
            }
            set
            {
                m_CultureInfo = value;
            }
        }

        internal bool m_IsCloudEvaluated = true;


        #endregion
    }
}
