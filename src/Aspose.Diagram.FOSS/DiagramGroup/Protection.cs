namespace Aspose.Diagram
{
	/// <summary>
    /// Locking helps prevent inadvertent changes to the shape but does not prevent Microsoft Visio from resetting values in other circumstances. It also does not protect against changes made in the ShapeSheet window.
	/// </summary>
    public class Protection
    {
        #region Private Fields
        private BOOL m_Del = ShareConst.BoolDefault;
        private Node m_Node;
        private BoolValue m_LockWidth = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
        private BoolValue m_LockHeight = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
        private BoolValue m_LockMoveX = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
        private BoolValue m_LockMoveY = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
        private BoolValue m_LockAspect = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
        private BoolValue m_LockDelete = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
        private BoolValue m_LockBegin = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
        private BoolValue m_LockEnd = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
        private BoolValue m_LockRotate = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
        private BoolValue m_LockCrop = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
        private BoolValue m_LockVtxEdit = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
        private BoolValue m_LockTextEdit = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
        private BoolValue m_LockFormat = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
        private BoolValue m_LockGroup = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
        private BoolValue m_LockCalcWH = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
        private BoolValue m_LockSelect = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
        private BoolValue m_LockCustProp = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
        private BoolValue m_LockFromGroupFormat = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
        private BoolValue m_LockThemeColors = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
        private BoolValue m_LockThemeEffects = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
		#endregion

		#region Public Constructors 
        internal Protection(Node parent)
        {
            m_Node = new ProtectionNode(this, parent);
        }
        #endregion

        #region Public properties

        internal Node Node
        {
            get { return m_Node; }
        }

        internal string NodeName
        {
            get { return DGConst.ProtectionConst.Protection; }
        }

        /// <summary>
        /// Is default state of object
        /// </summary>
        internal bool IsDefault
        {
            get
            {
                return m_Del == ShareConst.BoolDefault &&
                       m_LockWidth.IsDefault &&
                       m_LockHeight.IsDefault &&
                       m_LockMoveX.IsDefault &&
                       m_LockMoveY.IsDefault &&
                       m_LockAspect.IsDefault &&
                       m_LockDelete.IsDefault &&
                       m_LockBegin.IsDefault &&
                       m_LockEnd.IsDefault &&
                       m_LockRotate.IsDefault &&
                       m_LockCrop.IsDefault &&
                       m_LockVtxEdit.IsDefault &&
                       m_LockTextEdit.IsDefault &&
                       m_LockFormat.IsDefault &&
                       m_LockGroup.IsDefault &&
                       m_LockCalcWH.IsDefault &&
                       m_LockSelect.IsDefault &&
                       m_LockCustProp.IsDefault &&
                       m_LockFromGroupFormat.IsDefault &&
                       m_LockThemeColors.IsDefault &&
                       m_LockThemeEffects.IsDefault;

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
	    /// Specifies whether the width of the shape is locked so that it remains unchanged when the shape is resized.
	    /// </summary>
	    public BoolValue LockWidth
	    {
	        get { return m_LockWidth; }
	    }

	    /// <summary>
	    /// Specifies whether the height of the shape is locked. If locked, its height remains unchanged when the shape is resized.
	    /// </summary>
	    public BoolValue LockHeight
	    {
	        get { return m_LockHeight; }
	    }

	    /// <summary>
	    /// Specifies whether the horizontal position of the shape is locked so that it cannot be moved horizontally.
	    /// </summary>
	    public BoolValue LockMoveX
	    {
	        get { return m_LockMoveX; }
	    }

	    /// <summary>
	    /// Specifies whether the vertical position of the shape is locked so that it cannot be moved vertically.
	    /// </summary>
	    public BoolValue LockMoveY
	    {
	        get { return m_LockMoveY; }
	    }

	    /// <summary>
	    /// Specifies whether the aspect ratio of the shape is locked. If locked, the shape can only be sized proportionally; it cannot be sized in a single dimension.
	    /// </summary>
	    public BoolValue LockAspect
	    {
	        get { return m_LockAspect; }
	    }

	    /// <summary>
	    /// Specifies whether a shape is locked against being deleted.
	    /// </summary>
	    public BoolValue LockDelete
	    {
	        get { return m_LockDelete; }
	    }

	    /// <summary>
	    /// Specifies whether the begin point of a 1-D shape is locked to a specific location.
	    /// </summary>
	    public BoolValue LockBegin
	    {
	        get { return m_LockBegin; }
	    }

	    /// <summary>
	    /// Specifies whether the end point of a 1-D shape is locked to a specific location.
	    /// </summary>
	    public BoolValue LockEnd
	    {
	        get { return m_LockEnd; }
	    }

	    /// <summary>
	    /// Specifies whether the shape is locked against being rotated with the Rotation tool or the Rotate Left or Rotate Right commands in Microsoft Visio.
	    /// </summary>
	    public BoolValue LockRotate
	    {
	        get { return m_LockRotate; }
	    }

	    /// <summary>
	    /// Specifies whether a foreign object is locked against being cropped with the Crop tool in Microsoft Visio.
	    /// </summary>
	    public BoolValue LockCrop
	    {
	        get { return m_LockCrop; }
	    }

	    /// <summary>
	    /// Specifies whether the vertices of a shape are locked so that they cannot be edited with any tools on the toolbar.
	    /// </summary>
	    public BoolValue LockVtxEdit
	    {
	        get { return m_LockVtxEdit; }
	    }

	    /// <summary>
	    /// Specifies whether the text of a shape is locked so that it cannot be edited. However, the text may still be formatted by applying a style, using the Style options on the Font tab of the Text dialog box.
	    /// </summary>
	    public BoolValue LockTextEdit
	    {
	        get { return m_LockTextEdit; }
	    }

	    /// <summary>
	    /// Specifies whether the formatting of a shape is locked so it cannot be changed. Specifically, this element protects against changing text, line, and fill formatting, or changing which Style element the shape inherits from.
	    /// </summary>
	    public BoolValue LockFormat
	    {
	        get { return m_LockFormat; }
	    }

	    /// <summary>
	    /// Specifies whether a group is locked so that it cannot be ungrouped.
	    /// </summary>
	    public BoolValue LockGroup
	    {
	        get { return m_LockGroup; }
	    }

	    /// <summary>
	    /// Specifies whether a shape's selection rectangle is locked so it cannot be recalculated when a vertex is edited or an element type is changed in the Geom element.
	    /// </summary>
        public BoolValue LockCalcWH
	    {
	        get { return m_LockCalcWH; }
	    }

	    /// <summary>
	    /// Specifies whether a shape's selection rectangle is locked so it cannot be recalculated when a vertex is edited or an element type is changed in the Geom element.
	    /// </summary>
	    public BoolValue LockSelect
	    {
	        get { return m_LockSelect; }
	    }

	    /// <summary>
	    /// Determines whether the user can add, delete, or modify custom properties in the user interface (UI) by using the Define Custom Properties dialog box.
	    /// </summary>
	    public BoolValue LockCustProp
	    {
	        get { return m_LockCustProp; }
	    }

	    /// <summary>
	    /// Allows a subshape to block formatting changes that get applied to a parent group shape in the Visio user interface and would otherwise cascade down to individual group shapes.
	    /// </summary>
	    public BoolValue LockFromGroupFormat
	    {
	        get { return m_LockFromGroupFormat; }
	    }

	    /// <summary>
	    /// Prevents users from applying theme colors to the shape.
	    /// </summary>
	    public BoolValue LockThemeColors
	    {
	        get { return m_LockThemeColors; }
	    }

	    /// <summary>
	    /// Prevents users from applying theme effects to the shape.
	    /// </summary>
	    public BoolValue LockThemeEffects
	    {
	        get { return m_LockThemeEffects; }
	    }

		#endregion
		
		#region Internal Class

		internal class ProtectionNode : Node
        {
            #region Private fields
            private Protection m_obj;
            #endregion

            #region Public Constructors
            internal ProtectionNode(Protection obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal ProtectionNode(Protection obj)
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
