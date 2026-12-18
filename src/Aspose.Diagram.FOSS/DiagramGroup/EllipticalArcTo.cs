using System;

namespace Aspose.Diagram
{

	/// <summary>
	/// Contains elements that specify information about an elliptical arc.
	/// </summary>
	public class EllipticalArcTo : Coordinate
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
        /// Creates an instance of the <see cref="Aspose.Diagram.EllipticalArcTo" /> class.
        /// </summary>
        public EllipticalArcTo()
        {
            this.m_Node = new EllipticalArcToNode(this);
        }

        #endregion

        #region Internal constructors

        internal EllipticalArcTo(Node parent)
        {
            this.m_Node = new EllipticalArcToNode(this, parent);
		}

		#endregion

		#region Public properties

        internal override Node Node
        {
            get { return m_Node; }
        }

        internal string NodeName
        {
            get { return DGConst.GeomConst.EllipticalArcTo; }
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
	    ///The x-coordinate of the ending vertex of an elliptical arc.
	    /// </summary>
	    public DoubleValue X
	    {
	        get { return m_X; }
            set { m_X = value; }
	    }

	    /// <summary>
	    ///The y-coordinate of the ending vertex of an elliptical arc.
	    /// </summary>
	    public DoubleValue Y
	    {
	        get { return m_Y; }
            set { m_Y = value; }
	    }

	    /// <summary>
	    ///The x-coordinate of the arc's control point. The control point is best located about halfway between the beginning and ending vertices of the arc. Otherwise, the arc may grow to an extreme size in order to pass through the control point, with unpredictable results.
	    /// </summary>
	    public DoubleValue A
	    {
	        get { return m_A; }
            set { m_A = value; }
	    }

	    /// <summary>
	    ///The y-coordinate of an arc's control point.
	    /// </summary>
	    public DoubleValue B
	    {
	        get { return m_B; }
            set { m_B = value; }
	    }

	    /// <summary>
	    ///The angle of an arc's major axis relative to the x-axis of its parent.
	    /// </summary>
	    public DoubleValue C
	    {
	        get { return m_C; }
            set { m_C = value; }
	    }

	    /// <summary>
	    ///The ratio of an arc's major axis to its minor axis. Despite the usual meaning of these words, the major axis does not have to be greater than the minor axis, so this ratio does not have to be greater than 1. Setting this element to a value less than or equal to 0 or greater than 1000 can lead to unpredictable results.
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

        internal class EllipticalArcToNode : Node
        {
            #region Private fields
            private EllipticalArcTo m_obj;
            #endregion

            #region Public Constructors
            internal EllipticalArcToNode(EllipticalArcTo obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal EllipticalArcToNode(EllipticalArcTo obj)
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
