using System;
namespace Aspose.Diagram
{

	/// <summary>
	/// The ConnectionABCD element is an obsolete version of the Connection element and exists only for backward compatibility.
	/// </summary>
	public class ConnectionABCD
    {
        #region Private fields
        private string m_Name = ShareConst.Empty;
        private string m_NameU = ShareConst.Empty;
        private int m_ID = ShareConst.IntDefault;
        private BOOL m_Del = ShareConst.BoolDefault;
        private int m_IX = ShareConst.IntDefault;
        private Node m_Node;
        private DoubleValue m_X = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
		private DoubleValue m_Y = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
		private DoubleValue m_A = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
		private DoubleValue m_B = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
		private DoubleValue m_C = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
		private DoubleValue m_D = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
		#endregion

        #region Constructors
        /// <summary>
        /// Constructor.
        /// </summary>
        public ConnectionABCD() : this(null)
        {

        }
        internal ConnectionABCD(Node parent)
        {
            m_Node = new ConnectionABCDNode(this, parent);
        }
        #endregion

		#region Public properties

        internal Node Node
        {
            get { return m_Node; }
        }

        internal string NodeName
        {
            get { return DGConst.ConnectionABCDConst.ConnectionABCD; }
        }

        /// <summary>
        /// Is default state of object
        /// </summary>
        internal bool IsDefault
        {
            get
            {
                return m_Name == ShareConst.Empty &&
                       m_NameU == ShareConst.Empty &&
                       m_ID == ShareConst.IntDefault &&
                       m_Del == ShareConst.BoolDefault &&
                       m_IX == ShareConst.IntDefault &&
                       m_X.IsDefault &&
                       m_Y.IsDefault &&
                       m_A.IsDefault &&
                       m_B.IsDefault &&
                       m_C.IsDefault &&
                       m_D.IsDefault;
            }
        }

        /// <summary>
        /// The name of the element.
        /// </summary>
        public string Name
        {
            get { return m_Name; }
            set { m_Name = value; }
        }
        /// <summary>
        ///  The universal name of the element.
        /// </summary>
        public string NameU
        {
            get { return m_NameU; }
            set { m_NameU = value; }
        }
        /// <summary>
        ///  The unique ID of the element within its parent element.
        /// </summary>
        public int ID
        {
            get { return m_ID; }
            set { m_ID = value; }
        }

        /// <summary>
        ///  The zero-based index of the element within its parent element.
        /// </summary>
        public int IX
        {
            get { return m_IX; }
            set { m_IX = value; }
        }

        /// <summary>
        /// A flag indicating whether the element has been deleted locally. A value of 1 indicates that the element was deleted locally.
        /// </summary>
        public BOOL Del
        {
            get { return m_Del; }
            set { m_Del = value; }
        }

	    /// <summary>
	    ///Specifies an x-coordinate on a shape in local coordinates. The following table describes the X element based on the element that contains it.
	    /// </summary>
	    public DoubleValue X
	    {
	        get { return m_X; }
	    }

	    /// <summary>
	    ///Specifies a y-coordinate on a shape in local coordinates. Local coordinates are those whose frame of reference is the shape, instead of the page.
	    /// </summary>
	    public DoubleValue Y
	    {
	        get { return m_Y; }
	    }

	    /// <summary>
	    ///Represents different information depending on its parent element.
	    /// </summary>
	    public DoubleValue A
	    {
	        get { return m_A; }
	    }

	    /// <summary>
	    ///Represents different information depending on its parent element.
	    /// </summary>
	    public DoubleValue B
	    {
	        get { return m_B; }
	    }

	    /// <summary>
	    ///Represents different information based on its parent element.
	    /// </summary>
	    public DoubleValue C
	    {
	        get { return m_C; }
	    }

	    /// <summary>
	    ///Represents different information based on its parent element.
	    /// </summary>
	    public DoubleValue D
	    {
	        get { return m_D; }
	    }

	    #endregion

        #region Internal Class

        internal class ConnectionABCDNode : Node
        {
            #region Private fields
            private ConnectionABCD m_obj;
            #endregion

            #region Public Constructors
            internal ConnectionABCDNode(ConnectionABCD obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal ConnectionABCDNode(ConnectionABCD obj)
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
                return base.GetInternalPath() + String.Format(ShareConst.Index, m_obj.IX);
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
            ConnectionABCD copy = new ConnectionABCD();
            copy.m_X = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
            copy.m_X = (DoubleValue)this.m_X.Clone();
            copy.m_Y = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
            copy.m_Y = (DoubleValue)this.m_Y.Clone();

            copy.m_A = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
            copy.m_A = (DoubleValue)this.m_A.Clone();
            copy.m_B = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
            copy.m_B = (DoubleValue)this.m_B.Clone();

            copy.m_C = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
            copy.m_C = (DoubleValue)this.m_C.Clone();
            copy.m_D = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
            copy.m_D = (DoubleValue)this.m_D.Clone();
            copy.m_Del = this.m_Del;
            copy.m_IX = this.m_IX;
            copy.ID = this.ID;
            copy.Name = this.Name;
            copy.NameU = this.NameU;

            return copy;

        }

        #endregion
	}
}
