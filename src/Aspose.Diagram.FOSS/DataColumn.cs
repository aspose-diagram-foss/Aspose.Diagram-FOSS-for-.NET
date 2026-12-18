using System;


namespace Aspose.Diagram
{
	/// <summary>
    /// Defines how a data column appears in the External Data window in the Visio user interface and qualifies the data in the column by defining its data type and formatting.
	/// </summary>
    public class  DataColumn
	{
		#region Private fields

        private string m_ColumnNameID = ShareConst.Empty;
        private string m_Name = ShareConst.Empty;
        private string m_Label = ShareConst.Empty;
        private string m_OrigLabel = ShareConst.Empty;
        private long m_LangID = ShareConst.LongDefault;
	    private ushort m_Calendar = ShareConst.UshortDefault;
        private ushort m_DataType = ShareConst.UshortDefault;
        private string m_UnitType = ShareConst.Empty;
        private ushort m_Currency = ShareConst.UshortDefault;
        private long m_Degree = ShareConst.LongDefault;
        private long m_DisplayWidth = ShareConst.LongDefault;
        private long m_DisplayOrder = ShareConst.LongDefault;
        private BOOL m_Mapped = ShareConst.BoolDefault;
        private BOOL m_Hyperlink = ShareConst.BoolDefault;
	    private Node m_Node;
		#endregion

		#region Public Constructors 
        internal DataColumn(Node parent)
        {
            m_Node = new DataColumnNode(this, parent);
        }
        /// <summary>
        /// Constructor.
        /// </summary>
        public DataColumn() : this(null)
        {
        }
		#endregion

		#region Public properties

        internal Node Node
        {
            get { return m_Node; }
        }

        internal string NodeName
        {
            get { return DataRecordSetConst.DataColumn; }
        }

        /// <summary>
        /// Is default state of object
        /// </summary>
        internal bool IsDefault
        {
            get
            {
                return m_ColumnNameID == ShareConst.Empty &&
                       m_Name == ShareConst.Empty &&
                       m_Label == ShareConst.Empty &&
                       m_OrigLabel == ShareConst.Empty &&
                       m_LangID == ShareConst.LongDefault &&
                       m_Calendar == ShareConst.UshortDefault &&
                       m_DataType == ShareConst.UshortDefault &&
                       m_UnitType == ShareConst.Empty &&
                       m_Currency == ShareConst.UshortDefault &&
                       m_Degree == ShareConst.LongDefault &&
                       m_DisplayWidth == ShareConst.LongDefault &&
                       m_DisplayOrder == ShareConst.LongDefault &&
                       m_Mapped == ShareConst.BoolDefault &&
                       m_Hyperlink == ShareConst.BoolDefault;
            }
        }
        /// <summary>
        /// External name of the data column. Appears in the headings in the External Data window and in labels in data graphics.
        /// </summary>
	    public string ColumnNameID
	    {
	        get { return m_ColumnNameID; }
	        set { m_ColumnNameID = value; }
	    }
        /// <summary>
        /// Internal name of the data column. Used as the row name for the shape-data item (custom property) added to a shape when the shape is linked to a data row.
        /// </summary>
	    public string Name
	    {
	        get { return m_Name; }
	        set { m_Name = value; }
	    }
        /// <summary>
        /// Label of the data column.
        /// </summary>
	    public string Label
	    {
	        get { return m_Label; }
	        set { m_Label = value; }
	    }
        /// <summary>
        /// Column label returned to Visio by the underlying ADO interface.
        /// </summary>
	    public string OrigLabel
	    {
	        get { return m_OrigLabel; }
	        set { m_OrigLabel = value; }
	    }
        /// <summary>
        /// The language ID of the data column
        /// </summary>
	    public long LangID
	    {
	        get { return m_LangID; }
	        set { m_LangID = value; }
	    }
        /// <summary>
        /// Calendar ID of the data column.
        /// </summary>
	    public ushort Calendar
	    {
	        get { return m_Calendar; }
	        set { m_Calendar = value; }
	    }
        /// <summary>
        /// Type of the data in the data column.
        /// </summary>
	    public ushort DataType
	    {
	        get { return m_DataType; }
	        set { m_DataType = value; }
	    }
        /// <summary>
        /// Unit type of the data in the data column.
        /// </summary>
	    public string UnitType
	    {
	        get { return m_UnitType; }
	        set { m_UnitType = value; }
	    }
        /// <summary>
        /// Currency ID of the data column.
        /// </summary>
	    public ushort Currency
	    {
	        get { return m_Currency; }
	        set { m_Currency = value; }
	    }
        /// <summary>
        /// Specifies the degree (power) of the units, for example squared, or cubed. The default (attribute absent) is 1.
        /// </summary>
	    public long Degree
	    {
	        get { return m_Degree; }
	        set { m_Degree = value; }
	    }
        /// <summary>
        /// Width of the data column in the External Data window.
        /// </summary>
	    public long DisplayWidth
	    {
	        get { return m_DisplayWidth; }
	        set { m_DisplayWidth = value; }
	    }
        /// <summary>
        /// Defines the display position of the data column in the External Data window, from the left-most column (0) to the right-most column (largest value).
        /// </summary>
	    public long DisplayOrder
	    {
	        get { return m_DisplayOrder; }
	        set { m_DisplayOrder = value; }
	    }
        /// <summary>
        /// Specifies whether the column is visible in the External Data window. True (1) for the column to be visible; false (0) for the column not to be visible. The default (attribute absent) is for the column to be visible.
        /// </summary>
	    public BOOL Mapped
	    {
	        get { return m_Mapped; }
	        set { m_Mapped = value; }
	    }
        /// <summary>
        /// Whether the data column creates a hyperlink in a shape when the shape is linked to data.
        /// </summary>
	    public BOOL Hyperlink
	    {
	        get { return m_Hyperlink; }
	        set { m_Hyperlink = value; }
	    }
	    #endregion

        #region Internal Class

        internal class DataColumnNode : Node
        {
            #region Private fields
            private DataColumn m_obj;
            #endregion

            #region Public Constructors
            internal DataColumnNode(DataColumn obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal DataColumnNode(DataColumn obj)
                : this(obj, null)
            {
            }
            #endregion

            #region Public Properties
            internal override bool IsDefault
            {
                get { return m_obj.IsDefault; }
            }
            #endregion

            #region Protected Methods
            protected override string GetInternalPath()
            {
                return base.GetInternalPath() + String.Format(ShareConst.Index, m_obj.ColumnNameID);
            }
            #endregion
        }
        #endregion

    }
}
