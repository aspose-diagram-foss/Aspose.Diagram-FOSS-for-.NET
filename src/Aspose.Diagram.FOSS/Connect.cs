using System;

namespace Aspose.Diagram
{
  
	/// <summary>
    /// Represents a connection between two shapes in a drawing, such as a line and a box in an organization chart.
	/// </summary>
    public class Connect
	{
		#region Private fields
        private long m_FromSheet = ShareConst.LongDefault;
        private long m_ToSheet = ShareConst.LongDefault;
        private string m_FromCell = ShareConst.Empty;
        private string m_ToCell = ShareConst.Empty;
	    private FromPartValue m_FromPart = FromPartValue.Undefined;
        private ToPartValue m_ToPart = ToPartValue.Undefined;
        private int m_ConnectionIX = ShareConst.IntDefault;
	    private Node m_Node;

		#endregion

		#region Public Constructors 
        /// <summary>
        /// Constructor.
        /// </summary>
        public Connect() : this(null)
        {
        }
        internal Connect(Node parent)
        {
            m_Node = new ConnectNode(this, parent);
        }
		#endregion

		#region Public properties

        internal Node Node
        {
            get { return m_Node; }
        }

        internal string NodeName
        {
            get { return ConnectConst.Connect; }
        }
        /// <summary>
        /// Is default state of object
        /// </summary>
        internal bool IsDefault
        {
            get
            {
                return m_FromSheet == ShareConst.IntDefault &&
                       m_ToSheet == ShareConst.IntDefault &&
                       m_FromCell == ShareConst.Empty &&
                       m_ToCell == ShareConst.Empty &&
                       m_FromPart == FromPartValue.Undefined &&
                       m_ToPart == ToPartValue.Undefined;
            }
        }

        /// <summary>
        /// The ID of the shape from which a connection or connections originate.
        /// </summary>
        internal int ConnectionIX
        {
            get { return m_ConnectionIX; }
            set { m_ConnectionIX = value; }
        }
	    /// <summary>
	    /// The ID of the shape from which a connection or connections originate.
	    /// </summary>
	    public long FromSheet
	    {
	        get { return m_FromSheet; }
	        set { m_FromSheet = value; }
	    }

	    /// <summary>
	    /// The ID of the shape to which one or more connections are made
	    /// </summary>
	    public long ToSheet
	    {
	        get { return m_ToSheet; }
	        set { m_ToSheet = value; }
	    }

	    /// <summary>
        /// The cell from which a connection is made.
	    /// </summary>
	    public string FromCell
	    {
	        get { return m_FromCell; }
	        set { m_FromCell = value; }
	    }

	    /// <summary>
	    /// The cell to which a connection is made.
	    /// </summary>
	    public string ToCell
	    {
	        get { return m_ToCell; }
	        set { m_ToCell = value; }
	    }

	    /// <summary>
	    /// The cell from which a connection originates.
	    /// </summary>
	    public FromPartValue FromPart
	    {
	        get { return m_FromPart; }
	        set { m_FromPart = value; }
	    }

	    /// <summary>
	    /// The part of a shape to which a connection is made.
	    /// </summary>
	    public ToPartValue ToPart
	    {
	        get { return m_ToPart; }
	        set { m_ToPart = value; }
	    }

	    #endregion

        #region Internal Class

        internal class ConnectNode : Node
        {
            #region Private fields
            private Connect m_obj;
            #endregion

            #region Public Constructors
            internal ConnectNode(Connect obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal ConnectNode(Connect obj)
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
                return base.GetInternalPath() + String.Format("[{0}-{1}]", m_obj.m_FromSheet, m_obj.m_ToSheet);
            }
            #endregion
        }
        #endregion


        #region ICloneable Members
        /// <summary>
        /// Creates deep copy of this instance.
        /// </summary>
        /// <returns></returns>
        public object Clone()
        {
            Connect copy = new Connect();
            copy.m_FromCell = this.m_FromCell;
            copy.m_FromPart = this.m_FromPart;
            copy.m_FromSheet = this.m_FromSheet;
            copy.m_ToCell = this.m_ToCell;
            copy.m_ToPart = this.m_ToPart;
            copy.m_ToSheet = this.m_ToSheet;

            return copy;

        }

        #endregion
    }
}
