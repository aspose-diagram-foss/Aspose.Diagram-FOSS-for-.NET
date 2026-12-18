using System;
using Aspose.Diagram.Manipulation;

namespace Aspose.Diagram
{
  	/// <summary>
	/// Contains the paragraph formatting elements for the shape's text, such as indents, line spacing, bullets, and horizontal alignment of paragraphs.
	/// </summary>
    public class Para : ICloneable
    {
        #region Private fields
        private BOOL m_Del = ShareConst.BoolDefault;
        private int m_IX = ShareConst.IntDefault;
        private Node m_Node;
        private DoubleValue m_IndFirst = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
		private DoubleValue m_IndLeft = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
		private DoubleValue m_IndRight = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
		private DoubleValue m_SpLine = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
		private DoubleValue m_SpBefore = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
		private DoubleValue m_SpAfter = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
		private HorzAlign m_HorzAlign = new HorzAlign(HorzAlignValue.Undefined);
		private Bullet m_Bullet = new Bullet(BulletValue.Undefined);
		private Str2Value m_BulletStr = new Str2Value(ShareConst.Empty);
		private IntValue m_BulletFont = new IntValue(ShareConst.IntDefault, MeasureConst.Undefined);
		private LocalizeFont m_LocalizeBulletFont = new LocalizeFont(LocalizeFontValue.Undefined);
		private DoubleValue m_BulletFontSize = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
		private DoubleValue m_TextPosAfterBullet = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
		private BoolValue m_Flags = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
	    private int m_CharCount = 0;
		#endregion

        #region Constructors
        /// <summary>
        /// Constructor.
        /// </summary>
        public Para() : this(null)
        {
        }
        internal Para(Node parent)
        {
            m_Node = new ParaNode(this, parent);
        }
        #endregion

        #region Public properties

        internal Node Node
        {
            get { return m_Node; }
        }

        internal string NodeName
        {
            get { return DGConst.ParaConst.Para; }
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
                       m_IndFirst.IsDefault &&
                       m_IndLeft.IsDefault &&
                       m_IndRight.IsDefault &&
                       m_SpLine.IsDefault &&
                       m_SpBefore.IsDefault &&
                       m_SpAfter.IsDefault &&
                       m_HorzAlign.IsDefault &&
                       m_Bullet.IsDefault &&
                       m_BulletStr.IsDefault &&
                       m_BulletFont.IsDefault &&
                       m_LocalizeBulletFont.IsDefault &&
                       m_BulletFontSize.IsDefault &&
                       m_TextPosAfterBullet.IsDefault &&
                       m_Flags.IsDefault;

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
	    ///Specifies the distance the first line of each paragraph in the shape's text block is indented from the left indent of the paragraph. This value is independent of the scale of the drawing. If the drawing is scaled, the first line indent remains the same.
	    /// </summary>
	    public DoubleValue IndFirst
	    {
	        get { return m_IndFirst; }
            set { m_IndFirst = value; }
	    }

	    /// <summary>
	    ///Specifies the distance all lines of text in a paragraph are indented from the left margin of the text block. This value is independent of the scale of the drawing. If the drawing is scaled, the left indent remains the same.
	    /// </summary>
	    public DoubleValue IndLeft
	    {
	        get { return m_IndLeft; }
            set { m_IndLeft = value; }
	    }

	    /// <summary>
	    ///Specifies the distance all lines of text in a paragraph are indented from the right margin of the text block. This value is independent of the scale of the drawing. If the drawing is scaled, the right indent remains the same.
	    /// </summary>
	    public DoubleValue IndRight
	    {
	        get { return m_IndRight; }
            set { m_IndRight = value; }
	    }

	    /// <summary>
	    ///Specifies the distance between one line of text and the next, where 100% is the height of a text line.
	    /// </summary>
	    public DoubleValue SpLine
	    {
	        get { return m_SpLine; }
            set { m_SpLine = value; }
	    }

	    /// <summary>
	    ///Specifies the amount of space inserted before each paragraph in the shape's text block.
	    /// </summary>
	    public DoubleValue SpBefore
	    {
	        get { return m_SpBefore; }
            set { m_SpBefore = value; }
	    }

	    /// <summary>
	    ///Specifies the amount of space inserted after each paragraph in the shape's text block.
	    /// </summary>
	    public DoubleValue SpAfter
	    {
	        get { return m_SpAfter; }
            set { m_SpAfter = value; }
	    }

	    /// <summary>
	    ///Specifies the horizontal alignment of text in the shape's text block.
	    /// </summary>
	    public HorzAlign HorzAlign
	    {
	        get { return m_HorzAlign; }
            set { m_HorzAlign = value; }
	    }

	    /// <summary>
	    ///Determines the bullet style.
	    /// </summary>
	    public Bullet Bullet
	    {
	        get { return m_Bullet; }
            set { m_Bullet = value; }
	    }

	    /// <summary>
	    ///"Used to create a custom bullet style. Enter the style as a string (within quotation marks). For example, you could enter the string, ""ooo."""
	    /// </summary>
	    public Str2Value BulletStr
	    {
	        get { return m_BulletStr; }
            set { m_BulletStr = value; }
	    }

	    /// <summary>
	    ///Represents the number of the font used to format the text when a custom bullet string is specified and the value in the Bullet element is non-zero.
	    /// </summary>
	    public IntValue BulletFont
	    {
	        get { return m_BulletFont; }
            set { m_BulletFont = value; }
	    }

	    /// <summary>
	    ///Specifies whether the bullet font should be localized (translated into another language).
	    /// </summary>
	    public LocalizeFont LocalizeBulletFont
	    {
	        get { return m_LocalizeBulletFont; }
            set { m_LocalizeBulletFont = value; }
	    }

	    /// <summary>
	    ///Specifies the size of a bullet.
	    /// </summary>
	    public DoubleValue BulletFontSize
	    {
	        get { return m_BulletFontSize; }
            set { m_BulletFontSize = value; }
	    }

	    /// <summary>
	    ///Represents the distance between the first line of the paragraph and the bullet.
	    /// </summary>
	    public DoubleValue TextPosAfterBullet
	    {
	        get { return m_TextPosAfterBullet; }
            set { m_TextPosAfterBullet = value; }
	    }

	    /// <summary>
        /// Indicates whether the text direction is left to right or right to left.
	    /// </summary>
	    public BoolValue Flags
	    {
	        get { return m_Flags; }
            set { m_Flags = value; }
	    }

        internal int CharCount
        {
            get { return m_CharCount; }
            set { m_CharCount = value; }
        }

        #endregion
        

        #region Internal Class

        internal class ParaNode : Node
        {
            #region Private fields
            private Para m_obj;
            #endregion

            #region Public Constructors
            internal ParaNode(Para obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal ParaNode(Para obj)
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
