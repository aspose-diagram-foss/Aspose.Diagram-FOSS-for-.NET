namespace Aspose.Diagram
{
 
	/// <summary>
    /// Contains elements that specify the settings of the page's rulers and grid.
	/// </summary>
    public class RulerGrid
    {
        #region Private Fields
        private BOOL m_Del = ShareConst.BoolDefault;
        private Node m_Node;
        private RulerDensity m_XRulerDensity = new RulerDensity(RulerDensityValue.Undefined);
        private RulerDensity m_YRulerDensity = new RulerDensity(RulerDensityValue.Undefined);
        private DoubleValue m_XRulerOrigin = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
	    private DoubleValue m_YRulerOrigin = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
        private GridDensity m_XGridDensity = new GridDensity(GridDensityValue.Undefined);
        private GridDensity m_YGridDensity = new GridDensity(GridDensityValue.Undefined);
        private DoubleValue m_XGridSpacing = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
        private DoubleValue m_YGridSpacing = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
        private DoubleValue m_XGridOrigin = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
        private DoubleValue m_YGridOrigin = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
		#endregion

		#region Public Constructors 
        internal RulerGrid(Node parent)
        {
            m_Node = new RulerGridNode(this, parent);
        }
        #endregion

        #region Public properties

        internal Node Node
        {
            get { return m_Node; }
        }

        internal string NodeName
        {
            get { return DGConst.RulerGridConst.RulerGrid; }
        }

        /// <summary>
        /// Is default state of object
        /// </summary>
        internal bool IsDefault
        {
            get
            {
                return m_Del == ShareConst.BoolDefault &&
                       m_XRulerDensity.IsDefault &&
                       m_YRulerDensity.IsDefault &&
                       m_XRulerOrigin.IsDefault &&
                       m_YRulerOrigin.IsDefault &&
                       m_XGridDensity.IsDefault &&
                       m_YGridDensity.IsDefault &&
                       m_XGridSpacing.IsDefault &&
                       m_YGridSpacing.IsDefault &&
                       m_XGridOrigin.IsDefault &&
                       m_YGridOrigin.IsDefault;
            }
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
	    /// Specifies the horizontal subdivisions on the ruler for the page.
	    /// </summary>
	    public RulerDensity XRulerDensity
	    {
	        get { return m_XRulerDensity; }
	    }

	    /// <summary>
	    /// Specifies the vertical subdivisions on the ruler for the page.
	    /// </summary>
	    public RulerDensity YRulerDensity
	    {
	        get { return m_YRulerDensity; }
	    }

	    /// <summary>
	    /// Specifies the zero point on the x-axis (horizontal) ruler for the page.
	    /// </summary>
	    public DoubleValue XRulerOrigin
	    {
	        get { return m_XRulerOrigin; }
	    }

	    /// <summary>
	    /// Specifies the zero point on the y-axis (vertical) ruler for the page.
	    /// </summary>
	    public GridDensity XGridDensity
	    {
	        get { return m_XGridDensity; }
	    }

	    /// <summary>
	    /// Specifies the type of vertical grid to use for a page.
	    /// </summary>
	    public GridDensity YGridDensity
	    {
	        get { return m_YGridDensity; }
	    }

	    /// <summary>
	    /// Specifies the distance between horizontal lines in a fixed grid (that is, a RulerGrid element where the XGridDensity element is set to 0).
	    /// </summary>
	    public DoubleValue XGridSpacing
	    {
	        get { return m_XGridSpacing; }
	    }

	    /// <summary>
	    /// Specifies the distance between vertical lines in a fixed grid (that is, a RulerGrid element where the YGridDensity element is set to 0).
	    /// </summary>
	    public DoubleValue YGridSpacing
	    {
	        get { return m_YGridSpacing; }
	    }

	    /// <summary>
	    /// Specifies the horizontal coordinate of the grid origin for a page.
	    /// </summary>
	    public DoubleValue XGridOrigin
	    {
	        get { return m_XGridOrigin; }
	    }

	    /// <summary>
	    /// Specifies the vertical origin of the grid on the page.
	    /// </summary>
	    public DoubleValue YGridOrigin
	    {
	        get { return m_YGridOrigin; }
	    }
        /// <summary>
        /// Specifies the zero point on the y-axis (vertical) ruler for the page.        
        /// </summary>
	    public DoubleValue YRulerOrigin
	    {
	        get { return m_YRulerOrigin; }
	    }

	    #endregion

        #region Internal Class

        internal class RulerGridNode : Node
        {
            #region Private fields
            private RulerGrid m_obj;
            #endregion

            #region Public Constructors
            internal RulerGridNode(RulerGrid obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal RulerGridNode(RulerGrid obj)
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
