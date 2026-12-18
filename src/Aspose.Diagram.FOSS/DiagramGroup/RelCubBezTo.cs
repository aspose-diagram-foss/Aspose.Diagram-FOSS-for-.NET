using System;

namespace Aspose.Diagram
{

	/// <summary>
	/// Contains x- and y-coordinates for a RelCubBezTo's points.
	/// </summary>
	public class RelCubBezTo : Coordinate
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

		#region Public constructors 

        /// <summary>
        /// Creates an instance of <see cref="Aspose.Diagram.RelCubBezTo" /> class.
        /// </summary>
        public RelCubBezTo()
        {
            this.m_Node = new RelCubBezToNode(this);
        }

        #endregion

        #region Internal constructors

        internal RelCubBezTo(Node parent)
        {
            this.m_Node = new RelCubBezToNode(this, parent);
        }

        #endregion

        #region Public properties

        internal override Node Node
        {
            get { return m_Node; }
        }

        internal string NodeName
        {
            get { return DGConst.GeomConst.RelCubBezTo; }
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
        ///The x-coordinate of the endpoint in relative coordinates.
	    /// </summary>
	    public DoubleValue X
	    {
	        get { return m_X; }
            set { m_X = value; }
	    }

	    /// <summary>
        ///The y-coordinate of the endpoint in relative coordinates.
	    /// </summary>
	    public DoubleValue Y
	    {
	        get { return m_Y; }
            set { m_Y = value; }
	    }

	    /// <summary>
        ///The x-coordinate of the control point at the beginning of the curve in relative coordinates.
	    /// </summary>
	    public DoubleValue A
	    {
	        get { return m_A; }
            set { m_A = value; }
	    }

	    /// <summary>
        ///The y-coordinate of the control point at the beginning of the curve in relative coordinates.
	    /// </summary>
	    public DoubleValue B
	    {
	        get { return m_B; }
            set { m_B = value; }
	    }

	    /// <summary>
        ///The x-coordinate of the control point at the end of the curve in relative coordinates.
	    /// </summary>
	    public DoubleValue C
	    {
	        get { return m_C; }
            set { m_C = value; }
	    }

	    /// <summary>
        ///The y-coordinate of the control point at the end of the curve in relative coordinates.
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

        internal class RelCubBezToNode : Node
        {
            #region Private fields
            private RelCubBezTo m_obj;
            #endregion

            #region Public Constructors
            internal RelCubBezToNode(RelCubBezTo obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal RelCubBezToNode(RelCubBezTo obj)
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
