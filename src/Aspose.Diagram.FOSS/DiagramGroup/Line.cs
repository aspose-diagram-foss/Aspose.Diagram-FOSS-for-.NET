using System;
using Aspose.Diagram.Manipulation;

namespace Aspose.Diagram
{	
    /// <summary>
    /// Contains elements specifying general positioning information about a shape.
	/// </summary>
    public class Line : ICloneable
	{
        #region Private Fields
        private BOOL m_Del = ShareConst.BoolDefault;
        private Node m_Node;
        private DoubleValue m_LineWeight = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
        private ColorValue m_LineColor = new ColorValue(ShareConst.Empty, MeasureConst.Undefined);
        private LinePattern m_LinePattern = new LinePattern(LinePatternValue.Undefined);
        private DoubleValue m_Rounding = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
        private ArrowSize m_EndArrowSize = new ArrowSize(ArrowSizeValue.Undefined);
        private IntValue m_BeginArrow = new IntValue(ShareConst.IntDefault, MeasureConst.Undefined);
        private IntValue m_EndArrow = new IntValue(ShareConst.IntDefault, MeasureConst.Undefined);
        private BoolValue m_LineCap = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
        private ArrowSize m_BeginArrowSize = new ArrowSize(ArrowSizeValue.Undefined);
        private DoubleValue m_LineColorTrans = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
        private GradientFill m_GradientLine;
        private FillType m_FillType;

        private CompoundType m_CompoundType = new CompoundType(CompoundTypeValue.Undefined);
		#endregion

		#region Public Constructors 
        internal Line(Node parent)
        {
            m_Node = new LineNode(this, parent);
            m_GradientLine = new GradientFill(Node);
        }
        #endregion

        #region Public properties

        internal Node Node
        {
            get { return m_Node; }
        }

        internal string NodeName
        {
            get { return DGConst.LineConst.Line; }
        }

        /// <summary>
        /// Is default state of object
        /// </summary>
        internal bool IsDefault
        {
            get
            {
                return m_Del == ShareConst.BoolDefault &&
                       m_LineWeight.IsDefault &&
                       m_LineColor.IsDefault &&
                       m_LinePattern.IsDefault &&
                       m_Rounding.IsDefault &&
                       m_EndArrowSize.IsDefault &&
                       m_BeginArrow.IsDefault &&
                       m_EndArrow.IsDefault &&
                       m_LineCap.IsDefault &&
                       m_BeginArrowSize.IsDefault &&
                       m_LineColorTrans.IsDefault;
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
	    /// Specifies the line weight of a shape. Line weight is independent of the scale of the drawing. If the drawing is scaled, the line weight remains the same.
	    /// </summary>
	    public DoubleValue LineWeight
	    {
	        get { return m_LineWeight; }
            set { m_LineWeight = value; }
	    }

        /// <summary>
        /// Contains the current gradient line formatting values for the shape
        /// </summary>
        public GradientFill GradientLine
        {
            get
            {
                return this.m_GradientLine;
            }
        }
	    /// <summary>
	    /// Specifies the line color of the shape.
	    /// </summary>
	    public ColorValue LineColor
	    {
	        get { return m_LineColor; }
            set { m_LineColor = value; }
	    }
        /// <summary>
        /// Specifies the line CompoundType of the shape.
        /// </summary>
        public CompoundType CompoundType
        {
            get { return m_CompoundType; }
            set { m_CompoundType = value; }
        }
	    /// <summary>
	    /// Specifies the line pattern of the shape
	    /// </summary>
	    public LinePattern LinePattern
	    {
	        get { return m_LinePattern; }
            set { m_LinePattern = value; }
	    }

	    /// <summary>
	    /// Specifies the radius of the rounding arc applied where two contiguous segments of a path meet. For example, rounding can be used to give a rectangle rounded corners.
	    /// </summary>
	    public DoubleValue Rounding
	    {
	        get { return m_Rounding; }
            set { m_Rounding = value; }
	    }

	    /// <summary>
	    /// Specifies the size of the arrowhead at the end of the line.
	    /// </summary>
	    public ArrowSize EndArrowSize
	    {
	        get { return m_EndArrowSize; }
            set { m_EndArrowSize = value; }
	    }

	    /// <summary>
	    /// Indicates whether a line has an arrowhead or other line end format at its first vertex. Enter a number from 0 to 45 or the USE function with the name of a custom line end.
	    /// </summary>
	    public IntValue BeginArrow
	    {
	        get { return m_BeginArrow; }
            set { m_BeginArrow = value; }
	    }

	    /// <summary>
	    /// Indicates whether a line has an arrowhead or other line-end format at its last vertex.
	    /// </summary>
	    public IntValue EndArrow
	    {
	        get { return m_EndArrow; }
            set { m_EndArrow = value; }
	    }

	    /// <summary>
	    /// Specifies whether a line has rounded or square line ends.
	    /// </summary>
	    public BoolValue LineCap
	    {
	        get { return m_LineCap; }
            set { m_LineCap = value; }
	    }

	    /// <summary>
	    /// Determines the size of the arrowhead at the beginning of the line. Enter a number from 0 to 6.
	    /// </summary>
	    public ArrowSize BeginArrowSize
	    {
	        get { return m_BeginArrowSize; }
            set { m_BeginArrowSize = value; }
	    }

	    /// <summary>
	    /// Specifies the transparency level of a shape's line color, from 0 (opaque) to 1 (completely transparent). The default is 0.
	    /// </summary>
	    public DoubleValue LineColorTrans
	    {
	        get { return m_LineColorTrans; }
            set { m_LineColorTrans = value; }
	    }
        /// <summary>
        /// filltype
        /// </summary>
        internal FillType FillType
        {
            get { return m_FillType; }
            set { m_FillType = value; }
        }
        #endregion
        

        #region Internal Class

        internal class LineNode : Node
        {
            #region Private fields
            private Line m_obj;
            #endregion

            #region Public Constructors
            internal LineNode(Line obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal LineNode(Line obj)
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
