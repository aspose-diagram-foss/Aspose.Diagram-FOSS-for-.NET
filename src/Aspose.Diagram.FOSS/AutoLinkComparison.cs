namespace Aspose.Diagram
{

	/// <summary>
    /// Defines a rule that compares a column in the parent DataRecordset element with a shape data item from the last successful automatic linking action performed in the user interface.
	/// </summary>
    public class AutoLinkComparison
	{
		#region Private fields

        private string m_ColumnName = ShareConst.Empty;
        private ContextTypeValue m_ContextType = ContextTypeValue.Undefined;
	    private Node m_Node;
        private string m_ContextTypeLabel = ShareConst.Empty;

		#endregion

		#region Public Constructors 
        internal AutoLinkComparison(Node parent)
        {
            m_Node = new AutoLinkComparisonNode(this, parent);
        }
		#endregion

		#region Public properties

        internal Node Node
        {
            get { return m_Node; }
        }

        internal string NodeName
        {
            get { return DataRecordSetConst.AutoLinkComparison; }
        }

        /// <summary>
        /// Is default state of object
        /// </summary>
        internal bool IsDefault
        {
            get
            {
                return m_ColumnName == ShareConst.Empty &&
                       m_ContextType == ContextTypeValue.Undefined &&
                       m_ContextTypeLabel == ShareConst.Empty;
            }
        }
        /// <summary>
        /// Corresponds to a column name in the ADO recordset.
        /// </summary>
	    public string ColumnName
	    {
	        get { return m_ColumnName; }
	        set { m_ColumnName = value; }
	    }
        /// <summary>
        /// Specifies properties of the group or shape to use for the comparison. Possible values are shown in the following table.
        /// </summary>
	    public ContextTypeValue ContextType
	    {
	        get { return m_ContextType; }
	        set { m_ContextType = value; }
	    }
        /// <summary>
        /// If the ContextType value is 2 or 3, this attribute is required to define a comparison. For ContextType = 2, ContextTypeLabel must be the shape data item label, and if ContextType = 3, ContextTypeLabel must be the local row name.
        /// </summary>
	    public string ContextTypeLabel
	    {
	        get { return m_ContextTypeLabel; }
	        set { m_ContextTypeLabel = value; }
	    }

	    #endregion

        #region Internal Class

        internal class AutoLinkComparisonNode : Node
        {
            #region Private fields
            private AutoLinkComparison m_obj;
            #endregion

            #region Public Constructors
            internal AutoLinkComparisonNode(AutoLinkComparison obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal AutoLinkComparisonNode(AutoLinkComparison obj)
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
        }
        #endregion


    }
}
