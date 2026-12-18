namespace Aspose.Diagram
{
	/// <summary>
    /// Specifies the font used for the header and footer text.
	/// </summary>
    public class HeaderFooterFont
	{
		#region Private fields

        private int m_Height = ShareConst.IntDefault;
        private int m_Width = ShareConst.IntDefault;
        private int m_Escapement = ShareConst.IntDefault;
        private int m_Orientation = ShareConst.IntDefault;
        private int m_Weight = ShareConst.IntDefault;
        private BOOL m_Italic = ShareConst.BoolDefault;
        private BOOL m_Underline = ShareConst.BoolDefault;
        private BOOL m_StrikeOut = ShareConst.BoolDefault;
        private uint m_CharSet = ShareConst.UintDefaul;
        private uint m_OutPrecision = ShareConst.UintDefaul;
        private uint m_ClipPrecision = ShareConst.UintDefaul;
        private uint m_Quality = ShareConst.UintDefaul;
        private uint m_PitchAndFamily = ShareConst.UintDefaul;
        private string m_FaceName = ShareConst.Empty;
        private Node m_Node;
		#endregion

		#region Public Constructors 
        internal HeaderFooterFont(Node parent)
		{
            m_Node = new HeaderFooterFontNode(this, parent);
		}
		#endregion

		#region Public properties

        internal Node Node
        {
            get { return m_Node; }
        }

        internal string NodeName
        {
            get { return HeaderFooterConst.HeaderFooterFont; }
        }

        /// <summary>
        /// Is default state of object
        /// </summary>
        internal bool IsDefault
        {
            get
            {
                return m_Height == ShareConst.IntDefault &&
                       m_Width == ShareConst.IntDefault &&
                       m_Escapement == ShareConst.IntDefault &&
                       m_Orientation == ShareConst.IntDefault &&
                       m_Weight == ShareConst.IntDefault &&
                       m_Italic == ShareConst.BoolDefault &&
                       m_Underline == ShareConst.BoolDefault &&
                       m_StrikeOut == ShareConst.BoolDefault &&
                       m_CharSet == ShareConst.UintDefaul &&
                       m_OutPrecision == ShareConst.UintDefaul &&
                       m_ClipPrecision == ShareConst.UintDefaul &&
                       m_Quality == ShareConst.UintDefaul &&
                       m_PitchAndFamily == ShareConst.UintDefaul &&
                       m_FaceName == ShareConst.Empty;
            }
        }

        /// <summary>
        /// Specifies the height of the font. Equivalent to the GDI LOGFONT lfHeight field.
        /// </summary>
	    public int Height
	    {
	        get { return m_Height; }
	        set { m_Height = value; }
	    }
        /// <summary>
        /// Specifies the width of the font. Equivalent to the GDI LOGFONT lfWidth field.
        /// </summary>
	    public int Width
	    {
	        get { return m_Width; }
	        set { m_Width = value; }
	    }
        /// <summary>
        /// Specifies the escapement attribute of the font. Equivalent to the GDI LOGFONT lfEscapement field.
        /// </summary>
	    public int Escapement
	    {
	        get { return m_Escapement; }
	        set { m_Escapement = value; }
	    }
        /// <summary>
        /// Specifies the orientation of the font. Equivalent to the GDI LOGFONT lfOrientation field.
        /// </summary>
	    public int Orientation
	    {
	        get { return m_Orientation; }
	        set { m_Orientation = value; }
	    }
        /// <summary>
        /// Specifies the weight of the font. Equivalent to the GDI LOGFONT lfWeight field.
        /// </summary>
	    public int Weight
	    {
	        get { return m_Weight; }
	        set { m_Weight = value; }
	    }
        /// <summary>
        /// Specifies the weight of the font. Equivalent to the GDI LOGFONT lfWeight field.
        /// </summary>
        public BOOL Italic
	    {
	        get { return m_Italic; }
	        set { m_Italic = value; }
	    }
        /// <summary>
        /// Specifies whether the font is underlined. Equivalent to the GDI LOGFONT lfUnderline field.
        /// </summary>
        public BOOL Underline
	    {
	        get { return m_Underline; }
	        set { m_Underline = value; }
	    }
        /// <summary>
        /// Specifies whether the font is a strikeout font. Equivalent to the GDI LOGFONT lfStrikeOut field.
        /// </summary>
        public BOOL StrikeOut
	    {
	        get { return m_StrikeOut; }
	        set { m_StrikeOut = value; }
	    }
        /// <summary>
        /// Specifies the character set of the font. Equivalent to the GDI LOGFONT lfCharSet field.
        /// </summary>
	    public uint CharSet
	    {
	        get { return m_CharSet; }
	        set { m_CharSet = value; }
	    }
        /// <summary>
        /// Specifies the output precision attribute of the font. Equivalent to the GDI LOGFONT lfOutPrecision field.
        /// </summary>
	    public uint OutPrecision
	    {
	        get { return m_OutPrecision; }
	        set { m_OutPrecision = value; }
	    }
        /// <summary>
        /// Specifies the clipping precision of the font. Equivalent to the GDI LOGFONT lfClipPrecision field.
        /// </summary>
	    public uint ClipPrecision
	    {
	        get { return m_ClipPrecision; }
	        set { m_ClipPrecision = value; }
	    }
        /// <summary>
        /// Specifies the output quality of the font. Equivalent to the GDI LOGFONT lfQuality field.
        /// </summary>
	    public uint Quality
	    {
	        get { return m_Quality; }
	        set { m_Quality = value; }
	    }
        /// <summary>
        /// Specifies the pitch and family of the font. Equivalent to the GDI LOGFONT lfPitchAndFamily field.
        /// </summary>
	    public uint PitchAndFamily
	    {
	        get { return m_PitchAndFamily; }
	        set { m_PitchAndFamily = value; }
	    }
        /// <summary>
        /// Specifies the type face name attribute of the font. Equivalent to the GDI LOGFONT lfFaceName field.
        /// </summary>
	    public string FaceName
	    {
	        get { return m_FaceName; }
	        set { m_FaceName = value; }
	    }

	    
	    #endregion
        #region Internal Class

        internal class HeaderFooterFontNode : Node
        {
            #region Private fields
            private HeaderFooterFont m_obj;
            #endregion

            #region Public Constructors
            internal HeaderFooterFontNode(HeaderFooterFont obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal HeaderFooterFontNode(HeaderFooterFont obj)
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
