using System;
using Aspose.Diagram.Manipulation;

namespace Aspose.Diagram
{
	/// <summary>
    /// Contains elements that specify the alignment, margins, and default tab stop positions of text in a shape's text block.
	/// </summary>
    public class TextBlock : ICloneable
    {
        #region Private Fields
        private BOOL m_Del = ShareConst.BoolDefault;
        private Node m_Node;
        private DoubleValue m_LeftMargin = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
        private DoubleValue m_RightMargin = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
        private DoubleValue m_TopMargin = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
        private DoubleValue m_BottomMargin = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
        private VerticalAlign m_VerticalAlign = new VerticalAlign(VerticalAlignValue.Undefined);
        private ColorValue m_TextBkgnd = new ColorValue(ShareConst.Empty, MeasureConst.Undefined);
        private DoubleValue m_DefaultTabStop = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
        private TextDirection m_TextDirection = new TextDirection(TextDirectionValue.Undefined); 
        private DoubleValue m_TextBkgndTrans = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
		#endregion

		#region Public Constructors 
        internal TextBlock(Node parent)
        {
            m_Node = new TextBlockNode(this, parent);
        }
        #endregion

        #region Public properties

        internal Node Node
        {
            get { return m_Node; }
        }

        internal string NodeName
        {
            get { return DGConst.TextBlockConst.TextBlock; }
        }

        /// <summary>
        /// Is default state of object
        /// </summary>
        internal bool IsDefault
        {
            get
            {
                return m_Del == ShareConst.BoolDefault &&
                       m_LeftMargin.IsDefault &&
                       m_RightMargin.IsDefault &&
                       m_TopMargin.IsDefault &&
                       m_BottomMargin.IsDefault &&
                       m_VerticalAlign.IsDefault &&
                       m_TextBkgnd.IsDefault &&
                       m_DefaultTabStop.IsDefault &&
                       m_TextDirection.IsDefault &&
                       m_TextBkgndTrans.IsDefault;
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
	    /// Specifies the distance between the left border of the text block and the text it contains. This value is independent of the scale of the drawing. If the drawing is scaled, the left margin remains the same.
	    /// </summary>
	    public DoubleValue LeftMargin
	    {
	        get { return m_LeftMargin; }
            set { m_LeftMargin = value; }
	    }

	    /// <summary>
	    /// Specifies the distance between the right border of the text block and the text it contains. This value is independent of the scale of the drawing. If the drawing is scaled, the right margin remains the same.
	    /// </summary>
	    public DoubleValue RightMargin
	    {
	        get { return m_RightMargin; }
            set { m_RightMargin = value; }
	    }

	    /// <summary>
	    /// Specifies the distance between the top border of the text block and the first line of text it contains.
	    /// </summary>
	    public DoubleValue TopMargin
	    {
	        get { return m_TopMargin; }
            set { m_TopMargin = value; }
	    }

	    /// <summary>
	    /// Determines the distance between the bottom border of the text block and the last line of text it contains. The default is 4 pt. This value is independent of the scale of the drawing. If the drawing is scaled, the bottom margin remains the same.
	    /// </summary>
	    public DoubleValue BottomMargin
	    {
	        get { return m_BottomMargin; }
            set { m_BottomMargin = value; }
	    }

	    /// <summary>
	    /// Specifies the vertical alignment of text within the text block.
	    /// </summary>
	    public VerticalAlign VerticalAlign
	    {
	        get { return m_VerticalAlign; }
            set { m_VerticalAlign = value; }
	    }

	    /// <summary>
	    /// Specifies the text background color for a shape.
	    /// </summary>
	    public ColorValue TextBkgnd
	    {
	        get { return m_TextBkgnd; }
            set { m_TextBkgnd = value; }
	    }

	    /// <summary>
	    /// Specifies the interval of the default tab stops in a text block.
	    /// </summary>
	    public DoubleValue DefaultTabStop
	    {
	        get { return m_DefaultTabStop; }
            set { m_DefaultTabStop = value; }
	    }

	    /// <summary>
	    /// Specifies the direction of the characters in a text block.
	    /// </summary>
	    public TextDirection TextDirection
	    {
	        get { return m_TextDirection; }
            set { m_TextDirection = value; }
	    }

	    /// <summary>
	    /// Specifies the transparency level for the background color of a shape's text block, from 0 (completely opaque) to 1 (completely transparent).
	    /// </summary>
	    public DoubleValue TextBkgndTrans
	    {
	        get { return m_TextBkgndTrans; }
            set { m_TextBkgndTrans = value; }
	    }

        #endregion

        

        #region Public methods
        #endregion

        #region Protected properties
        #endregion

        #region Protected methods
        #endregion

        #region Private methods
        #endregion

        #region Internal Class

        internal class TextBlockNode : Node
        {
            #region Private fields
            private TextBlock m_obj;
            #endregion

            #region Public Constructors
            internal TextBlockNode(TextBlock obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal TextBlockNode(TextBlock obj)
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
            object copy = this.MemberwiseClone();
            CloneHelper.CreateDeepCopy(copy);
            return copy;
        }

        #endregion

    }
}
