using System;

namespace Aspose.Diagram
{
	/// <summary>
	/// Contains elements that contain information for each smart tag defined for a shape or page.
	/// </summary>
	public class SmartTagDef
    {
        #region Private fields
        private BOOL m_Del = ShareConst.BoolDefault;
        private string m_Name = ShareConst.Empty;
        private string m_NameU = ShareConst.Empty;
        private int m_ID = ShareConst.IntDefault;
        private Node m_Node;
        private DoubleValue m_X = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
		private DoubleValue m_Y = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
		private Str2Value m_TagName = new Str2Value(ShareConst.Empty);
		private XJustify m_XJustify = new XJustify(XJustifyValue.Undefined);
		private YJustify m_YJustify = new YJustify(YJustifyValue.Undefined);
	    private DisplayModeSmartTagDef m_DisplayMode = new DisplayModeSmartTagDef(DisplayModeSmartTagDefValue.Undefined);
		private Str2Value m_ButtonFace = new Str2Value(ShareConst.Empty);
		private BoolValue m_Disabled = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
		private Str2Value m_Description = new Str2Value(ShareConst.Empty);
		#endregion

        #region Constructors
        /// <summary>
        /// Constructor.
        /// </summary>
        public SmartTagDef() : this(null)
        {
        }
        internal SmartTagDef(Node parent)
        {
            m_Node = new SmartTagDefNode(this, parent);
        }
        #endregion

        #region Public properties

        internal Node Node
        {
            get { return m_Node; }
        }

        internal string NodeName
        {
            get { return DGConst.SmartTagDefConst.SmartTagDef; }
        }

        /// <summary>
        /// Is default state of object
        /// </summary>
        internal bool IsDefault
        {
            get
            {
                return m_Del == ShareConst.BoolDefault &&
                       m_Name == ShareConst.Empty &&
                       m_NameU == ShareConst.Empty &&
                       m_ID == ShareConst.IntDefault &&
                       m_X.IsDefault &&
                       m_Y.IsDefault &&
                       m_TagName.IsDefault &&
                       m_XJustify.IsDefault &&
                       m_YJustify.IsDefault &&
                       m_DisplayMode.IsDefault &&
                       m_ButtonFace.IsDefault &&
                       m_Disabled.IsDefault &&
                       m_Description.IsDefault;
            }
        }


        /// <summary>
        /// The name of the element.
        /// </summary>
        public string Name
        {
            get { return m_Name; }
            set { m_Name = value; }
        }
        /// <summary>
        ///  The universal name of the element.
        /// </summary>
        public string NameU
        {
            get { return m_NameU; }
            set { m_NameU = value; }
        }
        /// <summary>
        ///  The unique ID of the element within its parent element.
        /// </summary>
        public int ID
        {
            get { return m_ID; }
            set { m_ID = value; }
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
	    ///The x-coordinate position in the shape's local coordinates around which the smart tag button is placed.
	    /// </summary>
	    public DoubleValue X
	    {
	        get { return m_X; }
	    }

	    /// <summary>
	    ///The y-coordinate position in the shape's local coordinates around which the smart tag button is placed.
	    /// </summary>
	    public DoubleValue Y
	    {
	        get { return m_Y; }
	    }

	    /// <summary>
	    ///It contains the name of the smart tag that is used as a key to associate the smart tag with its actions.
	    /// </summary>
	    public Str2Value TagName
	    {
	        get { return m_TagName; }
	    }

	    /// <summary>
	    ///The x-offset of the smart tag button relative to the point defined by the X and Y elements.
	    /// </summary>
	    public XJustify XJustify
	    {
	        get { return m_XJustify; }
	    }

	    /// <summary>
	    ///Specifies the y-offset of the smart tag button relative to the point defined by the X and Y elements.
	    /// </summary>
	    public YJustify YJustify
	    {
	        get { return m_YJustify; }
	    }

	    /// <summary>
	    ///DisplayMode element determines whether the smart tag appears when the user pauses the mouse over the tag, when the shape is selected, or all the time.
	    /// </summary>
	    public DisplayModeSmartTagDef DisplayMode
	    {
	        get { return m_DisplayMode; }
	    }

	    /// <summary>
	    ///It contains the ID of the button face image that appears on the smart tag button.
	    /// </summary>
	    public Str2Value ButtonFace
	    {
	        get { return m_ButtonFace; }
	    }

	    /// <summary>
	    ///Disabled element determines whether the smart tag appears in the drawing window.
	    /// </summary>
	    public BoolValue Disabled
	    {
	        get { return m_Disabled; }
	    }

	    /// <summary>
	    ///Description element contains a string that describes the smart tag, which appears as a tool tip when the user pauses the mouse over the tag.
	    /// </summary>
	    public Str2Value Description
	    {
	        get { return m_Description; }
	    }

	    #endregion
        #region Internal Class

        internal class SmartTagDefNode : Node
        {
            #region Private fields
            private SmartTagDef m_obj;
            #endregion

            #region Public Constructors
            internal SmartTagDefNode(SmartTagDef obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal SmartTagDefNode(SmartTagDef obj)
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
