using System;
using Aspose.Diagram.Manipulation;

namespace Aspose.Diagram
{
   
	/// <summary>
	/// Contains the formatting attributes for the shape's text, such as font, color, text style, case, position relative to the baseline, and point size.
	/// </summary>
    public class Char : ICloneable
	{
        #region Private fields
        private BOOL m_Del = ShareConst.BoolDefault;
        private int m_IX = ShareConst.IntDefault;
        private Node m_Node;
		private IntValue m_Font = new IntValue(ShareConst.IntDefault, MeasureConst.Undefined);
        private StrValue m_FontName = new StrValue(ShareConst.Empty);
		private ColorValue m_Color = new ColorValue(ShareConst.Empty, MeasureConst.Undefined);
		private Style m_Style = new Style(StyleValue.Undefined);
		private Case m_Case = new Case(CaseValue.Undefined);
		private Pos m_Pos = new Pos(PosValue.Undefined);
		private DoubleValue m_FontScale = new DoubleValue(1, MeasureConst.Undefined);//init net51469
		private StrValue m_Locale = new StrValue(ShareConst.Empty);
		private DoubleValue m_Size = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
		private BoolValue m_DblUnderline = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
		private BoolValue m_Overline = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
		private BoolValue m_Strikethru = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
        private BoolValue m_Highlight = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
		private StrValue m_Perpendicular = new StrValue(ShareConst.Empty);
		private BoolValue m_DoubleStrikethrough = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
		private BoolValue m_RTLText = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
		private BoolValue m_UseVertical = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
		private DoubleValue m_Letterspace = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
		private DoubleValue m_ColorTrans = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
		private IntValue m_AsianFont = new IntValue(ShareConst.IntDefault, MeasureConst.Undefined);
        private StrValue m_AsianFontName = new StrValue(ShareConst.Empty);
		private IntValue m_ComplexScriptFont = new IntValue(ShareConst.IntDefault, MeasureConst.Undefined);
        private StrValue m_ComplexScriptFontName = new StrValue(ShareConst.Empty);
		private LocalizeFont m_LocalizeFont = new LocalizeFont(LocalizeFontValue.Undefined);
		private DoubleValue m_ComplexScriptSize = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
        private IntValue m_LangID = new IntValue(ShareConst.IntDefault, MeasureConst.Undefined);
	    private int m_CharCount = 0;
        private StrValue m_Lang = new StrValue(ShareConst.Empty);
		#endregion

        #region Public Constructors 
        /// <summary>
        /// Constructor.
        /// </summary>
	    public Char() : this(null)
        {
        }
        internal Char(Node parent)
        {
            m_Node = new CharNode(this, parent);
        }
		#endregion

		#region Public properties

        internal Node Node
        {
            get { return m_Node; }
        }

        internal string NodeName
        {
            get { return DGConst.CharConst.Char; }
        }

        /// <summary>
        /// Is default state of object
        /// </summary>
        internal bool IsDefault
        {
            get
            {
                return m_Del == ShareConst.BoolDefault &&
                       m_IX == ShareConst.IntDefault &&
                       m_Font.IsDefault &&
                       m_Color.IsDefault &&
                       m_Style.IsDefault &&
                       m_Case.IsDefault &&
                       m_Pos.IsDefault &&
                       (m_FontScale.Value == 1 &&m_FontScale.Ufe.IsDefault) &&
                       m_Size.IsDefault &&
                       m_DblUnderline.IsDefault &&
                       m_Overline.IsDefault &&
                       m_Strikethru.IsDefault &&
                       m_Highlight.IsDefault &&
                       m_DoubleStrikethrough.IsDefault &&
                       m_RTLText.IsDefault &&
                       m_UseVertical.IsDefault &&
                       m_Letterspace.IsDefault &&
                       m_ColorTrans.IsDefault &&
                       m_AsianFont.IsDefault &&
                       m_ComplexScriptFont.IsDefault &&
                       m_LocalizeFont.IsDefault &&
                       m_ComplexScriptSize.IsDefault &&
                       m_LangID.IsDefault;
            }
        }

        /// <summary>
        ///  The zero-based index of the element within its parent element.
        /// </summary>
        public int IX
        {
            get { return m_IX; }
            set { m_IX = value; }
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
	    ///Specifies the ID number of the font used to format the text.
	    /// </summary>
	    public IntValue Font
	    {
	        get { return m_Font; }
            set { m_Font = value; }
	    }
        /// <summary>
        ///It specified the font name of the font used to format the text.It is using for visio 2013
        /// </summary>
        public StrValue FontName
        {
            get { return m_FontName; }
            set { m_FontName = value; }
        }
	    /// <summary>
	    ///When contained in a Char element, the Color element.
	    /// </summary>
	    public ColorValue Color
	    {
	        get { return m_Color; }
            set { m_Color = value; }
	    }

	    /// <summary>
	    ///Specifies the character formatting applied to a range of text in the shape's text block.
	    /// </summary>
	    public Style Style
	    {
	        get { return m_Style; }
            set { m_Style = value; }
	    }

	    /// <summary>
	    ///Determines the case of a shape's text.
	    /// </summary>
	    public Case Case
	    {
	        get { return m_Case; }
            set { m_Case = value; }
	    }

	    /// <summary>
	    ///Specifies the position of the shape's text relative to the baseline.
	    /// </summary>
	    public Pos Pos
	    {
	        get { return m_Pos; }
            set { m_Pos = value; }
	    }

	    /// <summary>
	    ///Specifies the font width.
	    /// </summary>
	    public DoubleValue FontScale
	    {
	        get { return m_FontScale; }
            set { m_FontScale = value; }
	    }

	    /// <summary>
	    ///It specified the locale of the text run for spell-checking purposes.
	    /// </summary>
	    public StrValue Locale
	    {
	        get { return m_Locale; }
            set { m_Locale = value; }
	    }

	    /// <summary>
	    ///Specifies the size of the text in the shape's text block.
	    /// </summary>
	    public DoubleValue Size
	    {
	        get { return m_Size; }
            set { m_Size = value; }
	    }

	    /// <summary>
	    ///Specifies whether the range of text has a double underline below it.
	    /// </summary>
	    public BoolValue DblUnderline
	    {
	        get { return m_DblUnderline; }
            set { m_DblUnderline = value; }
	    }

	    /// <summary>
	    ///Specifies whether the text has a line above it.
	    /// </summary>
	    public BoolValue Overline
	    {
	        get { return m_Overline; }
            set { m_Overline = value; }
	    }

	    /// <summary>
	    /// It specified highlight.
	    /// </summary>
	    public BoolValue Highlight
	    {
	        get { return m_Highlight; }
            set { m_Highlight = value; }
	    }

	    /// <summary>
	    ///It specified whether a text field appears perpendicular to the other text in a text block.
	    /// </summary>
	    public StrValue Perpendicular
	    {
	        get { return m_Perpendicular; }
            set { m_Perpendicular = value; }
	    }

	    /// <summary>
	    ///Specifies whether the text is formatted as strikethrough.
	    /// </summary>
	    public BoolValue Strikethru
	    {
	        get { return m_Strikethru; }
            set { m_Strikethru = value; }
	    }

	    /// <summary>
	    ///Determines whether text is formatted as double strikethrough.
	    /// </summary>
	    public BoolValue DoubleStrikethrough
	    {
	        get { return m_DoubleStrikethrough; }
            set { m_DoubleStrikethrough = value; }
	    }

	    /// <summary>
	    ///Determines if the text direction of the current character run is left to right or right to left.
	    /// </summary>
        public BoolValue RTLText
	    {
	        get { return m_RTLText; }
            set { m_RTLText = value; }
	    }

	    /// <summary>
	    ///Determines whether the character run is vertical or horizontal.
	    /// </summary>
	    public BoolValue UseVertical
	    {
	        get { return m_UseVertical; }
            set { m_UseVertical = value; }
	    }

	    /// <summary>
	    ///Specifies the amount of space between two or more characters. Space can be added or subtracted in 1/20th point increments.
	    /// </summary>
	    public DoubleValue Letterspace
	    {
	        get { return m_Letterspace; }
            set { m_Letterspace = value; }
	    }

	    /// <summary>
	    ///Determines the degree of transparency for a layer or shape's text color, from 0 (completely opaque) to 1 (completely transparent).
	    /// </summary>
	    public DoubleValue ColorTrans
	    {
	        get { return m_ColorTrans; }
            set { m_ColorTrans = value; }
	    }

	    /// <summary>
	    ///Specifies the ID number of the font used to format text containing Asian characters.
	    /// </summary>
	    public IntValue AsianFont
	    {
	        get { return m_AsianFont; }
            set { m_AsianFont = value; }
	    }
        /// <summary>
        ///It specified the asian font name of the font used to format the text.It is using for visio 2013
        /// </summary>
        public StrValue AsianFontName
        {
            get { return m_AsianFontName; }
            set { m_AsianFontName = value; }
        }
	    /// <summary>
	    ///Specifies whether the shape text should be localized (translated into another language).
	    /// </summary>
	    public LocalizeFont LocalizeFont
	    {
	        get { return m_LocalizeFont; }
            set { m_LocalizeFont = value; }
	    }


        /// <summary>
        /// Indicating whether the font is double underline.
        /// </summary>
        public bool IsDoubleUnderline
        {
            get { return (this.DblUnderline.Value == BOOL.True); }
        }

        /// <summary>
        /// Indicating whether the font is subscript.
        /// </summary>
        public bool IsSubscript
        {
            get { return (this.Pos.Value == PosValue.Subscript); }
        }

        /// <summary>
        /// Indicating whether the font is superscript.
        /// </summary>
        public bool IsSuperscript
        {
            get { return (this.Pos.Value == PosValue.Superscript); }
        }

        /// <summary>
        /// Indicating whether the font is strikethrough.
        /// </summary>
        public bool IsStrikethrough
        {
            get { return (this.Strikethru.Value == BOOL.True); }
        }

        /// <summary>
        /// Indicating whether the font is doubleStrikethrough.
        /// </summary>
        public bool IsDoubleStrikethrough
        {
            get { return (this.DoubleStrikethrough.Value == BOOL.True); }
        }
        /// <summary>
        /// Indicating whether the font is underline.
        /// </summary>
        public bool IsUnderline
        {
            get { return ((this.Style.Value & StyleValue.Underline) != 0); }
        }

        /// <summary>
        /// Indicating whether the font is italic.
        /// </summary>
        public bool IsItalic
        {
            get { return ((this.Style.Value & StyleValue.Italic) != 0); }
        }


        /// <summary>
        /// Indicating whether the font is bold.
        /// </summary>
        public bool IsBold
        {
            get { return ((this.Style.Value & StyleValue.Bold) != 0); }
        }
	    /// <summary>
	    ///The size of the font used to format text composed of complex script characters. Complex scripts are languages whose characters require ligation or shaping, such as the right-to-left languages (Arabic, Farsi, Hebrew, and Urdu) and several South Asian languages.
	    /// </summary>
	    public DoubleValue ComplexScriptSize
	    {
	        get { return m_ComplexScriptSize; }
            set { m_ComplexScriptSize = value; }
	    }

	    /// <summary>
	    ///Contains the number of the font used to format text composed of complex script characters. Complex scripts are languages whose characters require ligation or shaping, such as the right-to-left languages (Arabic, Farsi, Hebrew, and Urdu) and several South Asian languages.
	    /// </summary>
	    public IntValue ComplexScriptFont
	    {
	        get { return m_ComplexScriptFont; }
            set { m_ComplexScriptFont = value; }
	    }

        /// <summary>
        ///It specified the ComplexScript font name of the font used to format the text.It is using for visio 2013
        /// </summary>
        public StrValue ComplexScriptFontName
        {
            get { return m_ComplexScriptFontName; }
            set { m_ComplexScriptFontName = value; }
        }
        /// <summary>
        /// Indicates the locale ID (LCID) of the language in which the cell formula, text, custom property, or comment was entered.
        /// For a list of languages supported by Microsoft Office applications and their corresponding language IDs, see the DocLangID element.
        /// </summary>
	    public IntValue LangID
	    {
	        get { return m_LangID; }
            set { m_LangID = value; }
	    }

	    internal int CharCount
	    {
	        get { return m_CharCount; }
	        set { m_CharCount = value; }
	    }

        /// <summary>
        ///  lang id name
        /// </summary>
        internal StrValue Lang
        {
            get { return m_Lang; }
            set { m_Lang = value; }
        }
        #endregion
        

        #region Internal Class

        internal class CharNode : Node
        {
            #region Private fields
            private Char m_obj;
            #endregion

            #region Public Constructors
            internal CharNode(Char obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal CharNode(Char obj)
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
                return base.GetInternalPath() + String.Format(ShareConst.Index, m_obj.IX);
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
            object copy = this.MemberwiseClone();
            CloneHelper.CreateDeepCopy(copy);
            return copy;
        }

        #endregion
	}
}
