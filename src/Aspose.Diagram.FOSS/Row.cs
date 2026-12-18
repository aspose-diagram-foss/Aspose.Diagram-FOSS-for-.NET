using System;

namespace Aspose.Diagram
{
	/// <summary>
    /// Indicates a row in the data recordset.
	/// </summary>
    public class Row
	{
		#region Private fields

        private long m_RowID = ShareConst.LongDefault;
        private long m_ShapeID = ShareConst.LongDefault;
        private long m_PageID = ShareConst.LongDefault;
        private Node m_Node;
		#endregion

		#region Public Constructors 
        internal Row(Node parent)
		{
            m_Node = new RowNode(this, parent);
		}
        /// <summary>
        /// Constructor.
        /// </summary>
        public Row() : this(null)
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
            get { return DataRecordSetConst.RefreshConflict; }
        }

        /// <summary>
        /// Is default state of object
        /// </summary>
        internal bool IsDefault
        {
            get
            {
                return m_RowID == ShareConst.LongDefault &&
                       m_ShapeID == ShareConst.LongDefault &&
                       m_PageID == ShareConst.LongDefault;
            }
        }

        /// <summary>
        /// The original row ID.
        /// </summary>
	    public long RowID
	    {
	        get { return m_RowID; }
	        set { m_RowID = value; }
	    }
        /// <summary>
        /// Shape ID of the shape.
        /// </summary>
	    public long ShapeID
	    {
	        get { return m_ShapeID; }
	        set { m_ShapeID = value; }
	    }
        /// <summary>
        /// Page ID of the shape.
        /// </summary>
	    public long PageID
	    {
	        get { return m_PageID; }
	        set { m_PageID = value; }
	    }

	    
	    #endregion

        #region Internal Class

        internal class RowNode : Node
        {
            #region Private fields
            private Row m_obj;
            #endregion

            #region Public Constructors
            internal RowNode(Row obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal RowNode(Row obj)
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
                return base.GetInternalPath() + String.Format(ShareConst.Index, m_obj.RowID);
            }
            #endregion
        }
        #endregion

    }
}
