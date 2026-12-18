using System;

namespace Aspose.Diagram
{
   
	/// <summary>
    /// Represents an open window in a Microsoft Visio instance. This element contains information necessary to exactly re-create a user interface window in the application workspace when the DatadiagramML file is initially opened by Visio.
	/// </summary>
	public class Window 
	{
		#region Private fields

        private int m_Id = ShareConst.IntDefault;
        private WindowTypeValue m_WindowType = WindowTypeValue.Undefined;
        private WindowStateValue m_WindowState = WindowStateValue.Undefined;
        private string m_Document = ShareConst.Empty;
        private int m_WindowLeft = ShareConst.IntDefault;
        private int m_WindowTop = ShareConst.IntDefault;
        private long m_WindowWidth = ShareConst.LongDefault;
        private long m_WindowHeight = ShareConst.LongDefault;
        private Master m_Master = null;
        private ContainerTypeValue m_ContainerType = ContainerTypeValue.Undefined;
        private int m_Container = ShareConst.IntDefault;
        private int m_Sheet = ShareConst.IntDefault;
        private BOOL m_ReadOnly = ShareConst.BoolDefault;
        private int m_ParentWindow = ShareConst.IntDefault_;
        private Page m_Page = null;
        private double m_ViewScale = 0;
        private double m_ViewCenterX = 0;
        private double m_ViewCenterY = 0;

        private string m_StencilGroup = "0";
        private int m_StencilGroupPos = 0;
        private BOOL m_ShowRulers = BOOL.False;
        private BOOL m_ShowGrid = BOOL.False;
        private BOOL m_ShowPageBreaks = BOOL.False;
        private BOOL m_ShowGuides = BOOL.False;
        private BOOL m_ShowConnectionPoints = BOOL.False;
        private GlueSettingsValue m_GlueSettings = GlueSettingsValue.GlueIsEnabled;
        private SnapSettingsValue m_SnapSettings = SnapSettingsValue.SnapToNothing;
        private SnapExtensionsValue m_SnapExtensions = SnapExtensionsValue.SnapToNothing;  
        private FloatPointNumCollection m_SnapAngles = new FloatPointNumCollection();
        private BOOL m_DynamicGridEnabled = BOOL.False;
        private double m_TabSplitterPos = 0;
	    private Node m_Node;
		#endregion

		#region Public Constructors 
        /// <summary>
        /// Constructor.
        /// </summary>
        public Window(): this(null)
		{
		}

        internal Window(Node parent)
		{
            m_Node = new WindowNode(this, parent);
		}
		#endregion

		#region Public properties
        internal Node Node
        {
            get { return m_Node; }
        }

        internal string NodeName
        {
            get { return WindowConst.Window; }
        }

        /// <summary>
        /// Is default state of object
        /// </summary>
        internal bool IsDefault
        {
            get
            {
                return m_Id == ShareConst.IntDefault &&
                       m_WindowType == WindowTypeValue.Undefined &&
                       m_WindowState == WindowStateValue.Undefined &&
                       m_Document == ShareConst.Empty &&
                       m_WindowLeft == ShareConst.IntDefault &&
                       m_WindowTop == ShareConst.IntDefault &&
                       m_WindowWidth == ShareConst.LongDefault &&
                       m_WindowHeight == ShareConst.IntDefault &&
                       m_Master == null &&
                       m_ContainerType == ContainerTypeValue.Undefined &&
                       m_Container == ShareConst.IntDefault &&
                       m_Sheet == ShareConst.IntDefault &&
                       m_ReadOnly == ShareConst.BoolDefault &&
                       m_ParentWindow == ShareConst.IntDefault_ &&
                       m_Page == null &&
                       m_ViewScale == ShareConst.DoubleDefault &&
                       m_ViewCenterX == ShareConst.DoubleDefault &&
                       m_ViewCenterY == ShareConst.DoubleDefault &&
                       m_StencilGroup == "0" &&
                       m_StencilGroupPos == 0 &&
                       m_ShowRulers == BOOL.False &&
                       m_ShowGrid == BOOL.False &&
                       m_ShowPageBreaks == BOOL.False &&
                       m_ShowGuides == BOOL.False &&
                       m_ShowConnectionPoints == BOOL.False &&
                       m_GlueSettings == GlueSettingsValue.GlueIsEnabled &&
                       m_SnapSettings == SnapSettingsValue.SnapToNothing &&
                       m_SnapExtensions == SnapExtensionsValue.SnapToNothing &&
                       m_SnapAngles.IsDefault &&
					   m_DynamicGridEnabled == BOOL.False &&
                       m_TabSplitterPos == 0;
            }
        }
	    /// <summary>
	    /// Specifies the group of merged stencil windows of which the window is a member. This attribute is relevant only for Window elements whose WindowType attribute is Stencil, and only if the stencil window is part of a merged group of stencil windows. All stencil windows that are part of the same merged group have the same StencilGroup element value.
	    /// </summary>
	    public string StencilGroup
	    {
	        get { return m_StencilGroup; }
	        set { m_StencilGroup = value; }
	    }

	    /// <summary>
	    /// Contains an integer that specifies the relative position of a stencil within a group in a window.
	    /// </summary>
	    public int StencilGroupPos
	    {
	        get { return m_StencilGroupPos; }
	        set { m_StencilGroupPos = value; }
	    }

	    /// <summary>
	    /// Specifies whether rulers are shown in the drawing window.
	    /// </summary>
        public BOOL ShowRulers
	    {
	        get { return m_ShowRulers; }
	        set { m_ShowRulers = value; }
	    }

	    /// <summary>
	    /// Specifies whether a grid is shown in the drawing window.
	    /// </summary>
        public BOOL ShowGrid
	    {
	        get { return m_ShowGrid; }
	        set { m_ShowGrid = value; }
	    }

	    /// <summary>
	    /// Specifies whether page breaks are shown in a window.
	    /// </summary>
        public BOOL ShowPageBreaks
	    {
	        get { return m_ShowPageBreaks; }
	        set { m_ShowPageBreaks = value; }
	    }

	    /// <summary>
	    /// Specifies whether guides are shown in the drawing window.
	    /// </summary>      
        public BOOL ShowGuides
	    {
	        get { return m_ShowGuides; }
	        set { m_ShowGuides = value; }
	    }

	    /// <summary>
	    /// Specifies whether connection points are shown in a window.
	    /// </summary>
        public BOOL ShowConnectionPoints
	    {
	        get { return m_ShowConnectionPoints; }
	        set { m_ShowConnectionPoints = value; }
	    }

	    /// <summary>
	    /// Specifies the objects that shapes glue to when glue is enabled in the document.
	    /// </summary>
	    public GlueSettingsValue GlueSettings
	    {
	        get { return m_GlueSettings; }
	        set { m_GlueSettings = value; }
	    }

	    /// <summary>
	    /// Specifies the objects that shapes snap to when snap is active in the window. The value may be a sum of the values in the following table.
	    /// </summary>
	    public SnapSettingsValue SnapSettings
	    {
	        get { return m_SnapSettings; }
	        set { m_SnapSettings = value; }
	    }

	    /// <summary>
	    /// Specifies whether a specific snap extension setting is enabled or disabled for the active window. The value can be a sum of the values in the following table.
	    /// </summary>
	    public SnapExtensionsValue SnapExtensions
	    {
	        get { return m_SnapExtensions; }
	        set { m_SnapExtensions = value; }
	    }

	    /// <summary>
	    /// Contains a collection of SnapAngle elements.
	    /// </summary>
	    public FloatPointNumCollection SnapAngles
	    {
	        get { return m_SnapAngles; }
	    }

	    /// <summary>
	    /// Specifies whether the dynamic grid feature is enabled for a document or window.
	    /// </summary>
        public BOOL DynamicGridEnabled
	    {
	        get { return m_DynamicGridEnabled; }
	        set { m_DynamicGridEnabled = value; }
	    }

	    /// <summary>
	    /// Specifies the width of the page tab control of a drawing window (as a fraction of the total width of the drawing window).
	    /// </summary>
	    public double TabSplitterPos
	    {
	        get { return m_TabSplitterPos; }
	        set { m_TabSplitterPos = value; }
	    }
        /// <summary>
        /// The unique ID of the element within its parent element.
        /// </summary>
	    public int ID
	    {
	        get { return m_Id; }
	        set { m_Id = value; }
	    }
        /// <summary>
        /// An enumerated value that may be one of the following: Drawing, Sheet, Stencil, or Icon.A Window element of WindowType='Stencil' must appear after its parent drawing window (WindowType='Drawing') and before any other drawing window elements.
        /// </summary>
	    public WindowTypeValue WindowType
	    {
	        get { return m_WindowType; }
	        set { m_WindowType = value; }
	    }
        /// <summary>
        /// This attribute can be a sum of the following values.
        /// </summary>
	    public WindowStateValue WindowState
	    {
	        get { return m_WindowState; }
	        set { m_WindowState = value; }
	    }
        /// <summary>
        /// File path of the document displayed in this window. This attribute is relevant for windows whose WindowType is specified as Stencil.
        /// </summary>
	    public string Document
	    {
	        get { return m_Document; }
	        set { m_Document = value; }
	    }
        /// <summary>
        /// Left coordinate of the window rectangle.
        /// </summary>
	    public int WindowLeft
	    {
	        get { return m_WindowLeft; }
	        set { m_WindowLeft = value; }
	    }
        /// <summary>
        /// Top coordinate of the window rectangle.
        /// </summary>
	    public int WindowTop
	    {
	        get { return m_WindowTop; }
	        set { m_WindowTop = value; }
	    }
        /// <summary>
        /// Width of the window rectangle.
        /// </summary>
	    public long WindowWidth
	    {
	        get { return m_WindowWidth; }
	        set { m_WindowWidth = value; }
	    }
        /// <summary>
        /// Height of the window rectangle.
        /// </summary>
	    public long WindowHeight
	    {
	        get { return m_WindowHeight; }
	        set { m_WindowHeight = value; }
	    }
        /// <summary>
        /// Master ID if this window is displaying a master.
        /// </summary>
	    public Master Master
	    {
	        get { return m_Master; }
	        set { m_Master = value; }
	    }
        /// <summary>
        /// May be one of the following values: Document, Page, or Master. Only relevant when WindowType is specified as Drawing or Sheet.
        /// </summary>
	    public ContainerTypeValue ContainerType
	    {
	        get { return m_ContainerType; }
	        set { m_ContainerType = value; }
	    }
        /// <summary>
        /// ID of container: Page, Sheet, or Master. Only relevant and necessary if ContainerType is specified.
        /// </summary>
	    public int Container
	    {
	        get { return m_Container; }
	        set { m_Container = value; }
	    }
        /// <summary>
        /// ID of sheet in container. Relevant only when Container is specified as Sheet.
        /// </summary>
	    public int Sheet
	    {
	        get { return m_Sheet; }
	        set { m_Sheet = value; }
	    }
        /// <summary>
        /// Read-only flag if this stencil is not a document stencil.
        /// </summary>
        public BOOL ReadOnly
	    {
	        get { return m_ReadOnly; }
	        set { m_ReadOnly = value; }
	    }
        /// <summary>
        /// ID of window in which this stencil window is contained. Relevant only when WindowType is specified as Stencil.
        /// </summary>
	    public int ParentWindow
	    {
	        get { return m_ParentWindow; }
	        set { m_ParentWindow = value; }
	    }
        /// <summary>
        /// Page ID if this window is displaying a page. Relevant only when WindowType is specified as Drawing and ContainerType is specified as Page.
        /// </summary>
	    public Page Page
	    {
	        get { return m_Page; }
	        set { m_Page = value; }
	    }
        /// <summary>
        /// Optional double.
        /// </summary>
	    public double ViewScale
	    {
	        get { return m_ViewScale; }
	        set { m_ViewScale = value; }
	    }
        /// <summary>
        /// Optional double.
        /// </summary>
	    public double ViewCenterX
	    {
	        get { return m_ViewCenterX; }
	        set { m_ViewCenterX = value; }
	    }
        /// <summary>
        /// Optional double.
        /// </summary>
	    public double ViewCenterY
	    {
	        get { return m_ViewCenterY; }
	        set { m_ViewCenterY = value; }
	    }

#endregion

		#region Internal Class

        internal class WindowNode : Node
        {
			#region Private fields
            private Window m_obj;
			#endregion

			#region Public Constructors
            internal WindowNode(Window obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal WindowNode(Window obj)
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
