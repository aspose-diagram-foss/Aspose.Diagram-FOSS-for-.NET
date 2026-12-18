namespace Aspose.Diagram
{
	/// <summary>
    /// Contains elements that control style behavior, such as whether a style includes text, line, and fill attributes.
	/// </summary>
    public class StyleProp
    {
        #region Private Fields
        private BOOL m_Del = ShareConst.BoolDefault;
	    private Node m_Node;
        private BoolValue m_EnableLineProps = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);  
        private BoolValue m_EnableFillProps = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);  
        private BoolValue m_EnableTextProps = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
        private BoolValue m_HideForApply = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);   
		#endregion

		#region Public Constructors 
        internal StyleProp(Node parent)
        {
            m_Node = new StylePropNode(this, parent);
        }
        #endregion

        #region Public properties

        internal Node Node
        {
            get { return m_Node; }
        }

        internal string NodeName
        {
            get { return DGConst.StylePropConst.StyleProp; }
        }

        /// <summary>
        /// Is default state of object
        /// </summary>
        internal bool IsDefault
        {
            get
            {
                return m_Del == ShareConst.BoolDefault &&
                       m_EnableLineProps.IsDefault &&
                       m_EnableFillProps.IsDefault &&
                       m_EnableTextProps.IsDefault &&
                       m_HideForApply.IsDefault;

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
	    /// Specifies whether a style includes line properties
	    /// </summary>
	    public BoolValue EnableLineProps
	    {
	        get { return m_EnableLineProps; }
	    }

	    /// <summary>
	    /// Specifies whether a style includes fill properties.
	    /// </summary>
	    public BoolValue EnableFillProps
	    {
	        get { return m_EnableFillProps; }
	    }

	    /// <summary>
	    /// Specifies whether a style includes text properties.
	    /// </summary>
	    public BoolValue EnableTextProps
	    {
	        get { return m_EnableTextProps; }
	    }

	    /// <summary>
	    /// Specifies where a style is shown in the Microsoft Visio user interface.
	    /// </summary>
	    public BoolValue HideForApply
	    {
	        get { return m_HideForApply; }
	    }

	    #endregion
        #region Internal Class

        internal class StylePropNode : Node
        {
            #region Private fields
            private StyleProp m_obj;
            #endregion

            #region Public Constructors
            internal StylePropNode(StyleProp obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal StylePropNode(StyleProp obj)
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
