namespace Aspose.Diagram
{
  
	/// <summary>
    /// Contains various elements of shapes and groups, such as those that control selection highlighting and visibility.
	/// </summary>
    public class Misc
    {
        #region Private Fields
        private BOOL m_Del = ShareConst.BoolDefault;
        private Node m_Node;
        private BoolValue m_NoObjHandles = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
        private BoolValue m_NonPrinting = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
        private BoolValue m_NoCtlHandles = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
        private BoolValue m_NoAlignBox = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
        private BoolValue m_UpdateAlignBox = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
        private BoolValue m_HideText = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
        private DynFeedback m_DynFeedback = new DynFeedback(DynFeedbackValue.Undefined);
        private GlueType m_GlueType = new GlueType(GlueTypeValue.Undefined);
        private WalkPreference m_WalkPreference = new WalkPreference(WalkPreferenceValue.Undefined);
        private DoubleValue m_BegTrigger = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
        private DoubleValue m_EndTrigger = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
        private ObjType m_ObjType = new ObjType(ObjTypeValue.Undefined);
        private Str2Value m_Comment = new Str2Value(ShareConst.Empty);
        private BoolValue m_IsDropSource = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
        private BoolValue m_IsReplaceLockShapeData = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
        private BoolValue m_NoLiveDynamics = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
        private BoolValue m_LocalizeMerge = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
        private Calendar m_Calendar = new Calendar(CalendarValue.Undefined);
        private IntValue m_LangID = new IntValue(ShareConst.IntDefault, MeasureConst.Undefined);
        private Str2Value m_ShapeKeywords = new Str2Value(ShareConst.Empty);
        private DoubleValue m_DropOnPageScale = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
		#endregion

		#region Public Constructors 
        internal Misc(Node parent)
        {
            m_Node = new MiscNode(this, parent);
        }
        #endregion

        #region Public properties

        internal Node Node
        {
            get { return m_Node; }
        }

        internal string NodeName
        {
            get { return DGConst.MiscConst.Misc; }
        }

        /// <summary>
        /// Is default state of object
        /// </summary>
        internal bool IsDefault
        {
            get
            {
                return m_Del == ShareConst.BoolDefault &&
                       m_NoObjHandles.IsDefault &&
                       m_NonPrinting.IsDefault &&
                       m_NoCtlHandles.IsDefault &&
                       m_NoAlignBox.IsDefault &&
                       m_UpdateAlignBox.IsDefault &&
                       m_HideText.IsDefault &&
                       m_DynFeedback.IsDefault &&
                       m_GlueType.IsDefault &&
                       m_WalkPreference.IsDefault &&
                       m_BegTrigger.IsDefault &&
                       m_EndTrigger.IsDefault &&
                       m_ObjType.IsDefault &&
                       m_Comment.IsDefault &&
                       m_IsDropSource.IsDefault &&
                       m_NoLiveDynamics.IsDefault &&
                       m_LocalizeMerge.IsDefault &&
                       m_Calendar.IsDefault &&
                       m_LangID.IsDefault &&
                       m_ShapeKeywords.IsDefault &&
                       m_IsReplaceLockShapeData.IsDefault &&
                       m_DropOnPageScale.IsDefault;

            }
        }

		//internal ArrayList FormulaConnectors = null;
		/// <summary>
		/// A flag indicating whether the element has been deleted locally. A value of 1 indicates that the element was deleted locally.
		/// </summary>
		public BOOL Del
        {
            get { return m_Del; }
            set { m_Del = value; }
        }

	    /// <summary>
	    /// Specifies whether selection handles are displayed when the shape is selected.
	    /// </summary>
	    public BoolValue NoObjHandles
	    {
	        get { return m_NoObjHandles; }
	    }

	    /// <summary>
	    /// Specifies whether a selected shape can be printed.
	    /// </summary>
	    public BoolValue NonPrinting
	    {
	        get { return m_NonPrinting; }
	    }

	    /// <summary>
	    /// Specifies whether control handles are displayed when the shape is selected.
	    /// </summary>
	    public BoolValue NoCtlHandles
	    {
	        get { return m_NoCtlHandles; }
	    }

	    /// <summary>
	    /// Specifies whether the selection rectangle is displayed when the shape is selected.
	    /// </summary>
	    public BoolValue NoAlignBox
	    {
	        get { return m_NoAlignBox; }
	    }

	    /// <summary>
	    /// Specifies whether to recalculate a shape's selection rectangle whenever a control handle is moved.
	    /// </summary>
	    public BoolValue UpdateAlignBox
	    {
	        get { return m_UpdateAlignBox; }
	    }

	    /// <summary>
	    /// Hides the text for a shape. You can view text, edit properties, and apply styles to the text in the text block, although the changes will not appear until you specify the HideText element as 0.
	    /// </summary>
	    public BoolValue HideText
	    {
	        get { return m_HideText; }
	    }

	    /// <summary>
	    /// Specifies the type of visual feedback provided to users when they drag a connector
	    /// </summary>
	    public DynFeedback DynFeedback
	    {
	        get { return m_DynFeedback; }
	    }

	    /// <summary>
	    /// Specifies whether dynamic (shape-to-shape) glue is allowed when connecting to a shape
	    /// </summary>
	    public GlueType GlueType
	    {
	        get { return m_GlueType; }
	    }

	    /// <summary>
	    /// Specifies whether an endpoint of a 1-D shape moves to a horizontal or vertical connection point on the shape it is glued to, using dynamic glue, when the shape is moved to an ambiguous position.
	    /// </summary>
	    public WalkPreference WalkPreference
	    {
	        get { return m_WalkPreference; }
	    }

	    /// <summary>
	    /// Contains a trigger formula generated by Microsoft Visio that determines whether to move the begin point of a 1-D shape to maintain its connection to another shape.
	    /// </summary>
	    public DoubleValue BegTrigger
	    {
	        get { return m_BegTrigger; }
	    }

	    /// <summary>
	    /// Contains a trigger formula generated by Microsoft Visio. This trigger formula determines whether to move the end point of a 1-D shape to maintain its connection to another shape.
	    /// </summary>
	    public DoubleValue EndTrigger
	    {
	        get { return m_EndTrigger; }
	    }

	    /// <summary>
	    /// Specifies whether objects are placeable or routable in diagrams when you use Microsoft Visio to lay out shapes on the drawing page.
	    /// </summary>
	    public ObjType ObjType
	    {
	        get { return m_ObjType; }
	    }

	    /// <summary>
	    /// Contains the comment text in string format for a shape.
	    /// </summary>
	    public Str2Value Comment
	    {
	        get { return m_Comment; }
	    }

	    /// <summary>
	    /// Specifies whether the shape can be added to a group by dropping it onto the group
	    /// </summary>
	    public BoolValue IsDropSource
	    {
	        get { return m_IsDropSource; }
	    }

        /// <summary>
        /// Indicates whether the values of specified cells in a master shape overwrite the values (including local values) of a shape being replaced during a shape replacement operation.
        /// </summary>
        public BoolValue IsReplaceLockShapeData
        {
            get { return m_IsReplaceLockShapeData; }
        }

	    /// <summary>
	    /// Specifies whether a shape dynamically resizes or rotates as the user manipulates it.
	    /// </summary>
	    public BoolValue NoLiveDynamics
	    {
	        get { return m_NoLiveDynamics; }
	    }

	    /// <summary>
	    /// Determines whether shapes are localized (whether their LangIDelement is reset) when they are copied between documents.
	    /// </summary>
	    public BoolValue LocalizeMerge
	    {
	        get { return m_LocalizeMerge; }
	    }

	    /// <summary>
	    /// Determines the calendar that is used for custom properties, text fields, and element formulas.
	    /// </summary>
	    public Calendar Calendar
	    {
	        get { return m_Calendar; }
	    }

	    /// <summary>
	    /// Indicates the locale ID (LCID) of the language in which the cell formula, text, custom property, or comment was entered.
	    /// </summary>
	    public IntValue LangID
	    {
	        get { return m_LangID; }
	    }

	    /// <summary>
	    /// Contains search keywords that have been assigned to custom master shapes.
	    /// </summary>
	    public Str2Value ShapeKeywords
	    {
	        get { return m_ShapeKeywords; }
	    }

	    /// <summary>
	    /// Determines the percentage by which a shape is scaled when it is dropped on the drawing page.
	    /// </summary>
	    public DoubleValue DropOnPageScale
	    {
	        get { return m_DropOnPageScale; }
	    }

		#endregion
		
		#region Internal Class

		internal class MiscNode : Node
        {
            #region Private fields
            private Misc m_obj;
            #endregion

            #region Public Constructors
            internal MiscNode(Misc obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal MiscNode(Misc obj)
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
