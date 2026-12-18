using System;

namespace Aspose.Diagram
{
	/// <summary>
    /// Specifies a master shortcut defined in the document.
	/// </summary>
    public class MasterShortcut
	{
		#region Private fields
        private int m_Id = ShareConst.IntDefault;
        private string m_Name = ShareConst.Empty;
        private string m_NameU = ShareConst.Empty;
	    private IconSizeValue m_IconSize = IconSizeValue.Undefined;
        private int m_PatternFlags = ShareConst.IntDefault;
        private string m_Prompt = ShareConst.Empty;
        private string m_ShortcutURL = ShareConst.Empty;
        private string m_ShortcutHelp = ShareConst.Empty;
	    private AlignNameValue m_AlignName = AlignNameValue.Undefined;
	    private byte[] m_Icon = null;
        private Node m_Node;
		#endregion

		#region Public Constructors 
        /// <summary>
        /// Constructor.
        /// </summary>
        public MasterShortcut() : this(null)
		{
		}

        internal MasterShortcut(Node parent)
        {
            m_Node = new MasterShortcutNode(this, parent);
        }
		#endregion

		#region Public properties

        internal Node Node
        {
            get { return m_Node; }
        }

        internal string NodeName
        {
            get { return MasterShortcutConst.MasterShortcut; }
        }

        /// <summary>
        /// Is default state of object
        /// </summary>
        internal bool IsDefault
        {
            get
            {
                return m_Id == ShareConst.IntDefault &&
                       m_Name == ShareConst.Empty &&
                       m_NameU == ShareConst.Empty &&
                       m_IconSize == IconSizeValue.Undefined &&
                       m_PatternFlags == ShareConst.IntDefault &&
                       m_Prompt == ShareConst.Empty &&
                       m_ShortcutURL == ShareConst.Empty &&
                       m_ShortcutHelp == ShareConst.Empty &&
                       m_AlignName == AlignNameValue.Undefined &&
                       m_Icon == null;
            }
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
        /// The name of the element.
        /// </summary>
	    public string Name
	    {
	        get { return m_Name; }
	        set { m_Name = value; }
	    }
        /// <summary>
        /// The universal name of the element.
        /// </summary>
	    public string NameU
	    {
	        get { return m_NameU; }
	        set { m_NameU = value; }
	    }
        /// <summary>
        /// The size of the element's icon.
        /// </summary>
	    public IconSizeValue IconSize
	    {
	        get { return m_IconSize; }
	        set { m_IconSize = value; }
	    }
        /// <summary>
        /// Determines whether a master behaves as a custom pattern.
        /// </summary>
	    public int PatternFlags
	    {
	        get { return m_PatternFlags; }
	        set { m_PatternFlags = value; }
	    }
        /// <summary>
        /// The status bar and tool tip prompt for the element.
        /// </summary>
	    public string Prompt
	    {
	        get { return m_Prompt; }
	        set { m_Prompt = value; }
	    }
        /// <summary>
        /// A URL to a MasterShortcut element. If this attribute is present, this MasterShortcut element is a shortcut.
        /// </summary>
	    public string ShortcutURL
	    {
	        get { return m_ShortcutURL; }
	        set { m_ShortcutURL = value; }
	    }
        /// <summary>
        /// A help string for the element.
        /// </summary>
	    public string ShortcutHelp
	    {
	        get { return m_ShortcutHelp; }
	        set { m_ShortcutHelp = value; }
	    }
        /// <summary>
        /// Specifies whether the element's text in the stencil window is aligned left, right, or center.
        /// </summary>
	    public AlignNameValue AlignName
	    {
	        get { return m_AlignName; }
	        set { m_AlignName = value; }
	    }
        /// <summary>
        /// Specifies a MIME (Multipurpose Internet Mail Extensions) encoded binary icon (in .ico format) for a Master or MasterShortcut element in a document.
        /// </summary>
	    public byte[] Icon
	    {
	        get { return m_Icon; }
	        set { m_Icon = value; }
	    }

	   

	    #endregion

        #region Internal Class

        internal class MasterShortcutNode : Node
        {
            #region Private fields
            private MasterShortcut m_obj;
            #endregion

            #region Public Constructors
            internal MasterShortcutNode(MasterShortcut obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal MasterShortcutNode(MasterShortcut obj)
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
