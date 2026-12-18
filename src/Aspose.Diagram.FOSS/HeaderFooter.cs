using System.Drawing;

namespace Aspose.Diagram
{
  
	/// <summary>
    /// Contains elements for a document's header and footer.
	/// </summary>
	public class HeaderFooter
	{
		#region Private fields

	    private Color m_HeaderFooterColor = Color.Empty;
        private string m_HeaderLeft = ShareConst.Empty;
        private string m_HeaderCenter = ShareConst.Empty;
        private string m_HeaderRight = ShareConst.Empty;
        private string m_FooterLeft = ShareConst.Empty;
        private string m_FooterCenter = ShareConst.Empty;
        private string m_FooterRight = ShareConst.Empty;
	    private HeaderFooterFont m_HeaderFooterFont;
        private Node m_Node;
        private Margin m_HeaderMargin = new Margin(0, MeasureConst.Undefined);
        private Margin m_FooterMargin = new Margin(0, MeasureConst.Undefined);
		#endregion

        #region Public Field
        /// <summary>
        /// Specifies the margin of a document's footer.
        /// </summary>
        public Margin HeaderMargin
        {
            get { return m_HeaderMargin; }
            set { m_HeaderMargin = value; }
        }

        /// <summary>
        /// Specifies the margin of a document's footer.
        /// </summary>
        public Margin FooterMargin
        {
            get { return m_FooterMargin; }
            set { m_FooterMargin = value; }
        }
        #endregion

        #region Public Constructors
        internal HeaderFooter(Node parent)
		{
            m_Node = new HeaderFooterNode(this, parent);
            m_HeaderFooterFont = new HeaderFooterFont(Node);           
		}
		#endregion

		#region Public properties

        internal Node Node
        {
            get { return m_Node; }
        }
        internal string NodeName
        {
            get { return DiagramConst.HeaderFooter; }
        }

        /// <summary>
        /// Is default state of object
        /// </summary>
        internal bool IsDefault
        {
            get
            {
                return m_HeaderFooterColor == ShareConst.ColorDefault &&
                       m_HeaderLeft == ShareConst.Empty &&
                       m_HeaderCenter == ShareConst.Empty &&
                       m_HeaderRight == ShareConst.Empty &&
                       m_FooterLeft == ShareConst.Empty &&
                       m_FooterCenter == ShareConst.Empty &&
                       m_FooterRight == ShareConst.Empty &&
                       m_HeaderFooterFont.IsDefault;
            }
        }

	    /// <summary>
	    /// The RGB value of the text color for the header and footer.
	    /// </summary>
	    public Color HeaderFooterColor
	    {
	        get { return m_HeaderFooterColor; }
	        set { m_HeaderFooterColor = value; }
	    }

	    /// <summary>
	    /// Contains the text string that appears in the left portion of a document's header.
	    /// </summary>
	    public string HeaderLeft
	    {
	        get { return m_HeaderLeft; }
	        set { m_HeaderLeft = value; }
	    }

	    /// <summary>
	    /// Contains the text string that appears in the center portion of a document's header.
	    /// </summary>
	    public string HeaderCenter
	    {
	        get { return m_HeaderCenter; }
	        set { m_HeaderCenter = value; }
	    }

	    /// <summary>
	    /// Contains the text string that appears in the right portion of a document's header.
	    /// </summary>
	    public string HeaderRight
	    {
	        get { return m_HeaderRight; }
	        set { m_HeaderRight = value; }
	    }

	    /// <summary>
	    /// Contains the text string that appears in the left portion of a document's footer.
	    /// </summary>
	    public string FooterLeft
	    {
	        get { return m_FooterLeft; }
	        set { m_FooterLeft = value; }
	    }

	    /// <summary>
	    /// Contains the text string that appears in the center portion of a document's footer.
	    /// </summary>
	    public string FooterCenter
	    {
	        get { return m_FooterCenter; }
	        set { m_FooterCenter = value; }
	    }

	    /// <summary>
	    /// Contains the text string that appears in the right portion of a document's footer.
	    /// </summary>
	    public string FooterRight
	    {
	        get { return m_FooterRight; }
	        set { m_FooterRight = value; }
	    }

	    /// <summary>
	    /// Specifies the font used for the header and footer text.
	    /// </summary>
	    public HeaderFooterFont HeaderFooterFont
	    {
	        get { return m_HeaderFooterFont; }
	    }

	    

	    #endregion

        #region Internal Class

        internal class HeaderFooterNode : Node
        {
            #region Private fields
            private HeaderFooter m_obj;
            #endregion

            #region Public Constructors
            internal HeaderFooterNode(HeaderFooter obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal HeaderFooterNode(HeaderFooter obj)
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
