using System;

namespace Aspose.Diagram
{

	/// <summary>
	/// Contains elements specifying the x- and y-coordinates of two points on an infinite line. The X and Y elements specify the x- and y-coordinates of the first point, and the A and B elements specify the x- and y-coordinates of the second point.
	/// </summary>
	public class InfiniteLine : Coordinate
    {
        #region Private fields
        private BOOL m_Del = ShareConst.BoolDefault;
        private int m_IX = ShareConst.IntDefault;
        private Node m_Node;
        private DoubleValue m_X = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
		private DoubleValue m_Y = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
		private DoubleValue m_A = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
		private DoubleValue m_B = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
		#endregion

		#region Public constructors

        /// <summary>
        /// Creates an instance of the <see cref="Aspose.Diagram.InfiniteLine" /> class.
        /// </summary>
        public InfiniteLine()
        {
            this.m_Node = new InfiniteLineNode(this);
        }

        #endregion

        #region Internal constructors

        internal InfiniteLine(Node parent)
        {
            this.m_Node = new InfiniteLineNode(this, parent);
		}

		#endregion

		#region Public properties

        internal override Node Node
        {
            get { return m_Node; }
        }

        internal string NodeName
        {
            get { return DGConst.GeomConst.InfiniteLine; }
        }

        /// <summary>
        /// Is default state of object
        /// </summary>
        internal bool IsDefault
        {
            get
            {
                return m_Del == ShareConst.BoolDefault &&
                       m_IX == ShareConst.IntDefault &&
                       m_X.IsDefault &&
                       m_Y.IsDefault &&
                       m_A.IsDefault &&
                       m_B.IsDefault;
            }
        }

        /// <summary>
        ///  The zero-based index of the element within its parent element.
        /// </summary>
        public override int IX
        {
            get { return m_IX; }
            set { m_IX = value; }
        }
        /// <summary>
        /// A flag indicating whether the element has been deleted locally. A value of 1 indicates that the element was deleted locally.
        /// </summary>
        public override BOOL Del
        {
            get { return m_Del; }
            set { m_Del = value; }
        }

	    /// <summary>
	    ///An x-coordinate of a point on the infinite line.
	    /// </summary>
	    public DoubleValue X
	    {
	        get { return m_X; }
            set { m_X = value; }
	    }

	    /// <summary>
	    ///A y-coordinate of a point on the infinite line.
	    /// </summary>
	    public DoubleValue Y
	    {
	        get { return m_Y; }
            set { m_Y = value; }
	    }

	    /// <summary>
	    ///An x-coordinate of a point on the infinite line  paired with the y-coordinate represented by the B element.
	    /// </summary>
	    public DoubleValue A
	    {
	        get { return m_A; }
            set { m_A = value; }
	    }

	    /// <summary>
	    ///A y-coordinate of a point on an infinite line   paired with an x-coordinate represented by the A element.
	    /// </summary>
	    public DoubleValue B
	    {
	        get { return m_B; }
            set { m_B = value; }
	    }

	    #endregion

        #region Internal methods

        /// <summary>
        /// Is have formula of object
        /// </summary>
        internal bool IsHaveFormula
        {
            get
            {
                return
                       (m_X.Ufe.F.Length > 0 && m_X.Ufe.F != BinConst.Inh) 
                       ||
                       (m_Y.Ufe.F.Length > 0 && m_Y.Ufe.F != BinConst.Inh) 
                       ||
                       (m_A.Ufe.F.Length > 0 && m_A.Ufe.F != BinConst.Inh) 
                       ||
                       (m_B.Ufe.F.Length > 0 && m_B.Ufe.F != BinConst.Inh) 
                       ;
            }
        }
        #endregion

        #region Internal Class

        internal class InfiniteLineNode : Node
        {
            #region Private fields
            private InfiniteLine m_obj;
            #endregion

            #region Public Constructors
            internal InfiniteLineNode(InfiniteLine obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal InfiniteLineNode(InfiniteLine obj)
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
	}
}
