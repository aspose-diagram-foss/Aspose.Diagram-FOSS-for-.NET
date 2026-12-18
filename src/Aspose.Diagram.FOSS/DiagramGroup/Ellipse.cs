using System;

namespace Aspose.Diagram
{

	/// <summary>
	/// Contains elements specifying the x- and y-coordinates of the ellipse's center point and two points on the ellipse.
	/// </summary>
	public class Ellipse : Coordinate
    {
        #region Private fields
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

        #region Public constractors

        /// <summary>
        /// Creates an instance of the <see cref="Aspose.Diagram.Ellipse" /> class.
        /// </summary>
        public Ellipse()
        {
            this.m_Node = new EllipseNode(this);
        }

        #endregion

        #region Internal constructors

        internal Ellipse(Node parent)
		{
            this.m_Node = new EllipseNode(this, parent);
		}

		#endregion

		#region Public properties


        internal override Node Node
        {
            get { return m_Node; }
        }

        internal string NodeName
        {
            get { return DGConst.GeomConst.Ellipse; }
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
                       m_B.IsDefault &&
                       m_C.IsDefault &&
                       m_D.IsDefault;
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
	    ///The x-coordinate of the center of the ellipse.
	    /// </summary>
	    public DoubleValue X
	    {
	        get { return m_X; }
            set { m_X = value; }
	    }

	    /// <summary>
	    ///The y-coordinate of the center of the ellipse.
	    /// </summary>
	    public DoubleValue Y
	    {
	        get { return m_Y; }
            set { m_Y = value; }
	    }

	    /// <summary>
	    ///An x-coordinate of a point on the ellipse  paired with the y-coordinate represented by the B element.
	    /// </summary>
	    public DoubleValue A
	    {
	        get { return m_A; }
            set { m_A = value; }
	    }

	    /// <summary>
	    ///A y-coordinate of a point on an ellipse  paired with an x-coordinate represented by the A element.
	    /// </summary>
	    public DoubleValue B
	    {
	        get { return m_B; }
            set { m_B = value; }
	    }

	    /// <summary>
	    ///An x-coordinate of a point on the ellipse  paired with y-coordinate represented by the D element.
	    /// </summary>
	    public DoubleValue C
	    {
	        get { return m_C; }
            set { m_C = value; }
	    }

	    /// <summary>
	    ///A y-coordinate of a point on the ellipse  paired with x-coordinate represented by the C element.
	    /// </summary>
	    public DoubleValue D
	    {
	        get { return m_D; }
            set { m_D = value; }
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
                       ||
                       (m_C.Ufe.F.Length > 0 && m_C.Ufe.F != BinConst.Inh) 
                       ||
                       (m_D.Ufe.F.Length > 0 && m_D.Ufe.F != BinConst.Inh);
            }
        }
        #endregion

        #region Internal Class

        internal class EllipseNode : Node
        {
            #region Private fields
            private Ellipse m_obj;
            #endregion

            #region Public Constructors
            internal EllipseNode(Ellipse obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal EllipseNode(Ellipse obj)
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
