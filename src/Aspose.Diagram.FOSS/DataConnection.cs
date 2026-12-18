using System;


namespace Aspose.Diagram
{
	/// <summary>
    /// Abstracts communication between one or more DataRecordset elements and a non-XML data source.
	/// </summary>
    public class  DataConnection
	{
		#region Private fields

        private uint m_Id = ShareConst.UintDefaul;
        private string m_FileName = null;
        private string m_ConnectionString = ShareConst.Empty;
        private string m_Command = ShareConst.Empty;
        private long m_Timeout = ShareConst.LongDefault;
        private BOOL m_AlwaysUseConnectionFile = ShareConst.BoolDefault;
        private Node m_Node;
		#endregion

		#region Public Constructors 
        internal DataConnection(Node parent)
        {
            m_Node = new DataConnectionNode(this, parent);
        }
        /// <summary>
        /// Constructor.
        /// </summary>
        public DataConnection() : this(null)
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
            get { return DataConnectionConst.DataConnection; }
        }

        /// <summary>
        /// Is default state of object
        /// </summary>
        internal bool IsDefault
        {
            get
            {
                return m_Id == ShareConst.UintDefaul &&
                       m_FileName == null &&
                       m_ConnectionString == ShareConst.Empty &&
                       m_Command == ShareConst.Empty &&
                       m_Timeout == ShareConst.LongDefault &&
                       m_AlwaysUseConnectionFile == ShareConst.BoolDefault;
            }
        }

        /// <summary>
        /// The ID assigned by Visio for a given connection, unique within the document.
        /// </summary>
	    public uint ID
	    {
	        get { return m_Id; }
	        set { m_Id = value; }
	    }
        /// <summary>
        /// The name of the connection file. See Remarks for more information.
        /// </summary>
	    public string FileName
	    {
	        get { return m_FileName; }
	        set { m_FileName = value; }
	    }
        /// <summary>
        /// The connection string that defines the parameters necessary to connect to a data source.
        /// </summary>
	    public string ConnectionString
	    {
	        get { return m_ConnectionString; }
	        set { m_ConnectionString = value; }
	    }
        /// <summary>
        /// The command string used to query the data source.
        /// </summary>
	    public string Command
	    {
	        get { return m_Command; }
	        set { m_Command = value; }
	    }
        /// <summary>
        /// wait time in minutes while trying to establish a connection before terminating the attempt.
        /// </summary>
	    public long Timeout
	    {
	        get { return m_Timeout; }
	        set { m_Timeout = value; }
	    }
        /// <summary>
        /// The default value is false. See Remarks for more information.
        /// </summary>
	    public BOOL AlwaysUseConnectionFile
	    {
	        get { return m_AlwaysUseConnectionFile; }
	        set { m_AlwaysUseConnectionFile = value; }
	    }

	    
	    #endregion

        #region Internal Class

        internal class DataConnectionNode : Node
        {
            #region Private fields
            private DataConnection m_obj;
            #endregion

            #region Public Constructors
            internal DataConnectionNode(DataConnection obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal DataConnectionNode(DataConnection obj)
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
                return base.GetInternalPath() + String.Format(ShareConst.Index, m_obj.ID);
            }
            #endregion
        }
        #endregion

    }
}
