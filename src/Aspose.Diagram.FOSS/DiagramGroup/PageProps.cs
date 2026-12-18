using System;

namespace Aspose.Diagram
{
  
	/// <summary>
    /// Contains cells that control page attributes, such as the page width, height, and scale.
	/// </summary>
    public class PageProps : ICloneable
    {
        #region Private Fields
        private BOOL m_Del = ShareConst.BoolDefault;
	    private Node m_Node;
        private DoubleValue m_PageWidth = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
        private DoubleValue m_PageHeight = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
        private DoubleValue m_ShdwOffsetX = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
        private DoubleValue m_ShdwOffsetY = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
        private DoubleValue m_PageScale = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
        private DoubleValue m_DrawingScale = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
        private DrawingSizeType m_DrawingSizeType = new DrawingSizeType(DrawingSizeTypeValue.Undefined); 
        private DrawingScaleType m_DrawingScaleType = new DrawingScaleType(DrawingScaleTypeValue.Undefined);
        private BoolValue m_InhibitSnap = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
        //50940
        private UIVisibility m_UIVisibility = new UIVisibility(UIVisibilityValue.Undefined); 
        private ShdwType m_ShdwType = new ShdwType(ShdwTypeValue.Undefined);
        private DoubleValue m_ShdwObliqueAngle = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
        private DoubleValue m_ShdwScaleFactor = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
        private DrawingResizeType m_DrawingResizeType = new DrawingResizeType(DrawingResizeTypeValue.Undefined);
		#endregion

		#region Public Constructors 
        internal PageProps(Node parent)
        {
            m_Node = new PagePropsNode(this, parent);
        }
        #endregion

        #region Public properties

        internal Node Node
        {
            get { return m_Node; }
        }

        internal string NodeName
        {
            get { return DGConst.PagePropsConst.PageProps; }
        }

        /// <summary>
        /// Is default state of object
        /// </summary>
        internal bool IsDefault
        {
            get
            {
                return m_Del == ShareConst.BoolDefault &&
                       m_PageWidth.IsDefault &&
                       m_PageHeight.IsDefault &&
                       m_ShdwOffsetX.IsDefault &&
                       m_ShdwOffsetY.IsDefault &&
                       m_PageScale.IsDefault &&
                       m_DrawingScale.IsDefault &&
                       m_DrawingSizeType.IsDefault &&
                       m_DrawingScaleType.IsDefault &&
                       m_InhibitSnap.IsDefault &&
                       m_UIVisibility.IsDefault &&
                       m_ShdwType.IsDefault &&
                       m_ShdwObliqueAngle.IsDefault &&
                       m_ShdwScaleFactor.IsDefault &&
                       m_DrawingResizeType.IsDefault;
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
	    /// Specifies the width of the page in drawing units.
	    /// </summary>
	    public DoubleValue PageWidth
	    {
	        get { return m_PageWidth; }
	    }

	    /// <summary>
	    /// Specifies the height of the page in drawing units.
	    /// </summary>
	    public DoubleValue PageHeight
	    {
	        get { return m_PageHeight; }
	    }

	    /// <summary>
	    /// Specifies the distance in page units that a shape's drop shadow is offset horizontally from the shape.
	    /// </summary>
	    public DoubleValue ShdwOffsetX
	    {
	        get { return m_ShdwOffsetX; }
	    }

	    /// <summary>
	    /// Specifies the distance in page units that a shape's drop shadow is offset vertically from the shape.
	    /// </summary>
	    public DoubleValue ShdwOffsetY
	    {
	        get { return m_ShdwOffsetY; }
	    }

	    /// <summary>
	    /// Specifies the value of the default page unit in the current drawing scale. The drawing scale for the page is the ratio of the page unit in the PageScale element to the drawing unit shown in the DrawingScale element.
	    /// </summary>
	    public DoubleValue PageScale
	    {
	        get { return m_PageScale; }
	    }

	    /// <summary>
	    /// Represents the value of the drawing unit in the current drawing scale. The drawing scale for the page is the ratio of the page unit contained in the PageScale element to the drawing unit. The units of this element determine default length (DL) units for the page.
	    /// </summary>
	    public DoubleValue DrawingScale
	    {
	        get { return m_DrawingScale; }
	    }

	    /// <summary>
	    /// Specifies the drawing size of a page.
	    /// </summary>
	    public DrawingSizeType DrawingSizeType
	    {
	        get { return m_DrawingSizeType; }
	    }

	    /// <summary>
	    /// Specifies the type of drawing scale to use for a page.
	    /// </summary>
	    public DrawingScaleType DrawingScaleType
	    {
	        get { return m_DrawingScaleType; }
	    }

	    /// <summary>
	    /// Specifies whether the shapes on a foreground page snap to other objects on the page and shapes on the background page.
	    /// </summary>
	    public BoolValue InhibitSnap
	    {
	        get { return m_InhibitSnap; }
	    }

	    /// <summary>
	    /// Determines whether the page name is exposed in the user interface (UI).
        /// A value of one specifies that the page is not visible; a value of zero specifies the page is visible
	    /// </summary>
        public UIVisibility UIVisibility
	    {
	        get { return m_UIVisibility; }
	    }

	    /// <summary>
	    /// Indicates the default shadow type for a page.
	    /// </summary>
	    public ShdwType ShdwType
	    {
	        get { return m_ShdwType; }
	    }

	    /// <summary>
	    /// Contains a number that specifies the angle of oblique direction when the default page shadow type is applied.
	    /// </summary>
	    public DoubleValue ShdwObliqueAngle
	    {
	        get { return m_ShdwObliqueAngle; }
	    }

	    /// <summary>
	    /// Specifies the percentage to enlarge or reduce a shape's shadow.
	    /// </summary>
	    public DoubleValue ShdwScaleFactor
	    {
	        get { return m_ShdwScaleFactor; }
	    }

	    /// <summary>
	    /// Determines whether the drawing page resizes automatically to fit the diagram.
	    /// </summary>
	    public DrawingResizeType DrawingResizeType
	    {
	        get { return m_DrawingResizeType; }
	    }

	    #endregion

        #region Internal Class

        internal class PagePropsNode : Node
        {
            #region Private fields
            private PageProps m_obj;
            #endregion

            #region Public Constructors
            internal PagePropsNode(PageProps obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal PagePropsNode(PageProps obj)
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

        #region ICloneable Members
        /// <summary>
        /// Creates deep copy of this instance.
        /// </summary>
        /// <returns></returns>
        public object Clone()
        {
            PageProps copy = new PageProps(Node.Parent);
            copy.m_Del = this.m_Del;
            copy.m_DrawingResizeType = (DrawingResizeType)this.m_DrawingResizeType.Clone();
            copy.m_DrawingScale = (DoubleValue)this.m_DrawingScale.Clone();
            copy.m_DrawingScaleType = (DrawingScaleType)this.m_DrawingScaleType.Clone();
            copy.m_DrawingSizeType = (DrawingSizeType)this.m_DrawingSizeType.Clone();
            copy.m_PageHeight = (DoubleValue)this.m_PageHeight.Clone();
            copy.m_PageScale = (DoubleValue)this.m_PageScale.Clone();
            copy.m_PageWidth = (DoubleValue)this.m_PageWidth.Clone();
            copy.m_ShdwObliqueAngle = (DoubleValue)this.m_ShdwObliqueAngle.Clone();
            copy.m_ShdwOffsetX = (DoubleValue)this.m_ShdwOffsetX.Clone();
            copy.m_ShdwOffsetY = (DoubleValue)this.m_ShdwOffsetY.Clone();
            copy.m_ShdwScaleFactor = (DoubleValue)this.m_ShdwScaleFactor.Clone();
            copy.m_ShdwType =(ShdwType) this.m_ShdwType.Clone();
            copy.m_UIVisibility = (UIVisibility)this.m_UIVisibility.Clone();

            return copy;
        }

        #endregion

    }
}
