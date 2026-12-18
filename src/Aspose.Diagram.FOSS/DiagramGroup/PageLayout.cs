namespace Aspose.Diagram
{
    
	/// <summary>
    /// Contains cells that control the page layout settings for shapes and connectors, such as spacing between all shapes on the page, spacing between all connectors on the page, and routing style for all connectors on the page.
	/// </summary>
    public class PageLayout
    {
        #region Private Fields
        private BOOL m_Del = ShareConst.BoolDefault;
        private Node m_Node;
        private BoolValue m_ResizePage = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
        private BoolValue m_EnableGrid = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
        private BoolValue m_DynamicsOff = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
        private BoolValue m_CtrlAsInput = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
        private BoolValue m_AvoidPageBreaks = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
        private PlaceStyle m_PlaceStyle = new PlaceStyle(PlaceStyleValue.Undefined);
        private RouteStyle m_RouteStyle = new RouteStyle(RouteStyleValue.Undefined);
        private PlaceDepth m_PlaceDepth = new PlaceDepth(PlaceDepthValue.Undefined);
        private BoolValue m_PlowCode = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
        private LineJumpCode m_LineJumpCode = new LineJumpCode(LineJumpCodeValue.Undefined);
        private LineJumpStyle m_LineJumpStyle = new LineJumpStyle(LineJumpStyleValue.Undefined);
        private PageLineJumpDirX m_PageLineJumpDirX = new PageLineJumpDirX(PageLineJumpDirXValue.Undefined);
        private PageLineJumpDirY m_PageLineJumpDirY = new PageLineJumpDirY(PageLineJumpDirYValue.Undefined);
        private DoubleValue m_LineToNodeX = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
        private DoubleValue m_LineToNodeY = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
        private DoubleValue m_BlockSizeX = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
        private DoubleValue m_BlockSizeY = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
        private DoubleValue m_AvenueSizeX = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
        private DoubleValue m_AvenueSizeY = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
        private DoubleValue m_LineToLineX = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
        private DoubleValue m_LineToLineY = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
        private DoubleValue m_LineJumpFactorX = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
        private DoubleValue m_LineJumpFactorY = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
        private LineAdjustFrom m_LineAdjustFrom = new LineAdjustFrom(LineAdjustFromValue.Undefined);
        private LineAdjustTo m_LineAdjustTo = new LineAdjustTo(LineAdjustToValue.Undefined);
        private PlaceFlip m_PlaceFlip = new PlaceFlip(PlaceFlipValue.Undefined);
        private LineRouteExt m_LineRouteExt = new LineRouteExt(LineRouteExtValue.Undefined);
        private BoolValue m_PageShapeSplit = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
		#endregion

		#region Public Constructors 
        internal PageLayout(Node parent)
        {
            m_Node = new PageLayoutNode(this, parent);
        }
        #endregion

        #region Public properties

        internal Node Node
        {
            get { return m_Node; }
        }

        internal string NodeName
        {
            get { return DGConst.PageLayoutConst.PageLayout; }
        }

        /// <summary>
        /// Is default state of object
        /// </summary>
        internal bool IsDefault
        {
            get
            {
                return m_Del == ShareConst.BoolDefault &&
                       m_ResizePage.IsDefault &&
                       m_EnableGrid.IsDefault &&
                       m_DynamicsOff.IsDefault &&
                       m_CtrlAsInput.IsDefault &&
                       m_AvoidPageBreaks.IsDefault &&
                       m_PlaceStyle.IsDefault &&
                       m_RouteStyle.IsDefault &&
                       m_PlaceDepth.IsDefault &&
                       m_PlowCode.IsDefault &&
                       m_LineJumpCode.IsDefault &&
                       m_LineJumpStyle.IsDefault &&
                       m_PageLineJumpDirX.IsDefault &&
                       m_PageLineJumpDirY.IsDefault &&
                       m_LineToNodeX.IsDefault &&
                       m_LineToNodeY.IsDefault &&
                       m_BlockSizeX.IsDefault &&
                       m_BlockSizeY.IsDefault &&
                       m_AvenueSizeX.IsDefault &&
                       m_AvenueSizeY.IsDefault &&
                       m_LineToLineX.IsDefault &&
                       m_LineToLineY.IsDefault &&
                       m_LineJumpFactorX.IsDefault &&
                       m_LineJumpFactorY.IsDefault &&
                       m_LineAdjustFrom.IsDefault &&
                       m_LineAdjustTo.IsDefault &&
                       m_PlaceFlip.IsDefault &&
                       m_LineRouteExt.IsDefault &&
                       m_PageShapeSplit.IsDefault;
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
	    /// Specifies whether to enlarge the page to enclose the drawing after a user selects Lay Out Shapes (Shapes menu).
	    /// </summary>
	    public BoolValue ResizePage
	    {
	        get { return m_ResizePage; }
	    }

	    /// <summary>
	    /// Specifies whether Microsoft Visio lays out shapes based on an internal page grid when the user selects Lay Out Shapes (Shape menu).
	    /// </summary>
	    public BoolValue EnableGrid
	    {
	        get { return m_EnableGrid; }
	    }

	    /// <summary>
	    /// Specifies whether placeable shapes move and connectors reroute around other shapes and connectors on the drawing page.
	    /// </summary>
	    public BoolValue DynamicsOff
	    {
	        get { return m_DynamicsOff; }
	    }

	    /// <summary>
	    /// Determines which shape is the parent when using shapes by control handles. This element sets the behavior for all the shapes on the drawing page.
	    /// </summary>
	    public BoolValue CtrlAsInput
	    {
	        get { return m_CtrlAsInput; }
	    }

	    /// <summary>
	    /// Specifies how shapes are placed on the page when shapes are laid out when a user selects Lay Out Shapes (Shape menu).
	    /// </summary>
	    public BoolValue AvoidPageBreaks
	    {
	        get { return m_AvoidPageBreaks; }
	    }

	    /// <summary>
	    /// Specifies the routing style and direction for all dynamic connectors on the drawing page that don't have a local routing style.
	    /// </summary>
	    public PlaceStyle PlaceStyle
	    {
	        get { return m_PlaceStyle; }
	    }

	    /// <summary>
	    /// For a drawing that is laid out automatically, specifies the method by which the drawing is analyzed before creating the layout and determines the type of layout.
	    /// </summary>
	    public RouteStyle RouteStyle
	    {
	        get { return m_RouteStyle; }
	    }

	    /// <summary>
	    /// Specifies whether placeable shapes move away when the user drags a placeable shape near another placeable shape on the drawing page.
	    /// </summary>
	    public PlaceDepth PlaceDepth
	    {
	        get { return m_PlaceDepth; }
	    }

	    /// <summary>
	    /// Determines the dynamic connectors to which you want to add jumps.
	    /// </summary>
	    public BoolValue PlowCode
	    {
	        get { return m_PlowCode; }
	    }

	    /// <summary>
	    /// Specifies the line jump style for all connectors on the drawing page that don't have a local line jump style.
	    /// </summary>
	    public LineJumpCode LineJumpCode
	    {
	        get { return m_LineJumpCode; }
	    }

	    /// <summary>
	    /// Specifies the direction of line jumps on horizontal segments of dynamic connectors on the drawing page for which you haven't applied a local jump direction.
	    /// </summary>
	    public LineJumpStyle LineJumpStyle
	    {
	        get { return m_LineJumpStyle; }
	    }

	    /// <summary>
	    /// Specifies the direction of line jumps on vertical dynamic connectors on the drawing page for which you haven't applied a local jump direction.
	    /// </summary>
	    public PageLineJumpDirX PageLineJumpDirX
	    {
	        get { return m_PageLineJumpDirX; }
	    }

	    /// <summary>
	    /// Specifies the minimum horizontal clearance between dynamic connectors and shapes on the drawing page.
	    /// </summary>
	    public PageLineJumpDirY PageLineJumpDirY
	    {
	        get { return m_PageLineJumpDirY; }
	    }

	    /// <summary>
	    /// Specifies the minimum vertical clearance between dynamic connectors and shapes on the drawing page.
	    /// </summary>
	    public DoubleValue LineToNodeX
	    {
	        get { return m_LineToNodeX; }
	    }

	    /// <summary>
	    /// Determines the horizontal block size, the area in which each of your shapes must fit on the drawing page when you use Microsoft Visio to lay out shapes on the drawing page.
	    /// </summary>
	    public DoubleValue LineToNodeY
	    {
	        get { return m_LineToNodeY; }
	    }

	    /// <summary>
	    /// Determines the vertical block size, the area in which each of your shapes must fit on the drawing page when you use Microsoft Visio to lay out shapes on the drawing page.
	    /// </summary>
	    public DoubleValue BlockSizeX
	    {
	        get { return m_BlockSizeX; }
	    }

	    /// <summary>
	    /// Determines the amount of horizontal space between shapes on the drawing page when you use Microsoft Visio to lay out shapes on the drawing page.
	    /// </summary>
	    public DoubleValue BlockSizeY
	    {
	        get { return m_BlockSizeY; }
	    }

	    /// <summary>
	    /// Determines the amount of vertical space between shapes on the drawing page when you use Microsoft Visio to lay out shapes on the drawing page.
	    /// </summary>
	    public DoubleValue AvenueSizeX
	    {
	        get { return m_AvenueSizeX; }
	    }

	    /// <summary>
	    /// Determines the amount of vertical space between shapes on the drawing page when you use Microsoft Visio to lay out shapes on the drawing page.
	    /// </summary>
	    public DoubleValue AvenueSizeY
	    {
	        get { return m_AvenueSizeY; }
	    }

	    /// <summary>
	    /// Specifies the minimum horizontal clearance between dynamic connectors on the drawing page.
	    /// </summary>
	    public DoubleValue LineToLineX
	    {
	        get { return m_LineToLineX; }
	    }

	    /// <summary>
	    /// Specifies the minimum vertical clearance between dynamic connectors on the drawing page.
	    /// </summary>
	    public DoubleValue LineToLineY
	    {
	        get { return m_LineToLineY; }
	    }

	    /// <summary>
	    /// Specifies the size of line jumps on horizontal segments of dynamic connectors on the page, as a percentage of the value of the LineToLineX element (which specifies the horizontal clearance between all connectors on the drawing page). The value of this element ranges from 0 to 10.
	    /// </summary>
	    public DoubleValue LineJumpFactorX
	    {
	        get { return m_LineJumpFactorX; }
	    }

	    /// <summary>
	    /// Specifies the size of line jumps on vertical segments of dynamic connectors on the page, as a percentage of the value of the LineToLineY element (which specifies the vertical clearance between all connectors on the drawing page). This element can contain a value from 0 to 10.
	    /// </summary>
	    public DoubleValue LineJumpFactorY
	    {
	        get { return m_LineJumpFactorY; }
	    }

	    /// <summary>
	    /// Specifies which dynamic connectors to space apart if they route on top of each other.
	    /// </summary>
	    public LineAdjustFrom LineAdjustFrom
	    {
	        get { return m_LineAdjustFrom; }
	    }

	    /// <summary>
	    /// Specifies which dynamic connectors to line up on top of one another if they route on top of each other.
	    /// </summary>
	    public LineAdjustTo LineAdjustTo
	    {
	        get { return m_LineAdjustTo; }
	    }

	    /// <summary>
	    /// Specifies how placeable shapes flip and/or rotate on a page when shapes are laid out using the Lay Out Shapes command in Microsoft Visio. The following hexadecimal values are allowed.
	    /// </summary>
	    public PlaceFlip PlaceFlip
	    {
	        get { return m_PlaceFlip; }
	    }

	    /// <summary>
	    /// Specifies the default appearance for all connectors on a page.
	    /// </summary>
	    public LineRouteExt LineRouteExt
	    {
	        get { return m_LineRouteExt; }
	    }

	    /// <summary>
	    /// Indicates whether shapes on the page can be split automatically.
	    /// </summary>
	    public BoolValue PageShapeSplit
	    {
	        get { return m_PageShapeSplit; }
	    }

	    #endregion


        #region Internal Class

        internal class PageLayoutNode : Node
        {
            #region Private fields
            private PageLayout m_obj;
            #endregion

            #region Public Constructors
            internal PageLayoutNode(PageLayout obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal PageLayoutNode(PageLayout obj)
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
