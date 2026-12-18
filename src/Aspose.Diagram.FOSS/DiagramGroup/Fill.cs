using System;
using Aspose.Diagram.Manipulation;

namespace Aspose.Diagram
{
   	/// <summary>
    /// Contains the current fill formatting values for the shape and the shape's drop shadow, including pattern, foreground color, and background color.
	/// </summary>
    public class Fill : ICloneable
	{
        #region Private Fields
        private BOOL m_Del = ShareConst.BoolDefault;
        private Node m_Node;
	    private Fill m_vxFill;
	    private Ns m_ns = Ns.Ns2003;
        private ColorValue m_FillForegnd = new ColorValue(ShareConst.Empty, MeasureConst.Undefined);
        private ColorValue m_FillBkgnd = new ColorValue(ShareConst.Empty, MeasureConst.Undefined);
        private IntValue m_FillPattern = new IntValue(ShareConst.IntDefault, MeasureConst.Undefined); 
        private ColorValue m_ShdwForegnd = new ColorValue(ShareConst.Empty, MeasureConst.Undefined); 
        private ColorValue m_ShdwBkgnd = new ColorValue(ShareConst.Empty, MeasureConst.Undefined);
        private IntValue m_ShdwPattern = new IntValue(ShareConst.IntDefault, MeasureConst.Undefined);
        private DoubleValue m_FillForegndTrans = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
        private DoubleValue m_FillBkgndTrans = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);  
        private DoubleValue m_ShdwForegndTrans = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined); 
        private DoubleValue m_ShdwBkgndTrans = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined); 
        private ShapeShdwType m_ShapeShdwType = new ShapeShdwType(ShapeShdwTypeValue.Undefined);
        private ShapeShdwShow m_ShapeShdwShow= new ShapeShdwShow(ShapeShdwShowValue.Undefined);
        private DoubleValue m_ShapeShdwOffsetX = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined); 
        private DoubleValue m_ShapeShdwOffsetY = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
        private DoubleValue m_ShapeShdwObliqueAngle = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
        private DoubleValue m_ShapeShdwScaleFactor = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
        private DoubleValue m_ShapeShdwBlur = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
        private GradientFill m_GradientFill;
	    private FillType m_FillType;
		#endregion

		#region Public Constructors 
        internal Fill(Node parent) : this(parent, Ns.Ns2003)
        {
            
            
		}

        private Fill(Node parent, Ns ns)
        {
            m_Node = new FillNode(this, parent);
            m_ns = ns;
            if(ns == Ns.Ns2003)
                m_vxFill = new Fill(parent, Ns.Ns2006);
            m_GradientFill = new GradientFill(m_Node);
        }

		#endregion

		#region Public properties

        internal Node Node
        {
            get { return m_Node; }
        }

        internal string NodeName
        {
            get { return DGConst.FillConst.Fill; }
        }

        /// <summary>
        /// Is default state of object
        /// </summary>
        internal bool IsDefault
        {
            get
            {
                return m_Del == ShareConst.BoolDefault &&
                       m_FillForegnd.IsDefault &&
                       m_FillBkgnd.IsDefault &&
                       m_FillPattern.IsDefault &&
                       m_ShdwForegnd.IsDefault &&
                       m_ShdwBkgnd.IsDefault &&
                       m_ShdwPattern.IsDefault &&
                       m_FillForegndTrans.IsDefault &&
                       m_FillBkgndTrans.IsDefault &&
                       m_ShdwForegndTrans.IsDefault &&
                       m_ShdwBkgndTrans.IsDefault &&
                       m_ShapeShdwType.IsDefault &&
                       m_ShapeShdwOffsetX.IsDefault &&
                       m_ShapeShdwOffsetY.IsDefault &&
                       m_ShapeShdwObliqueAngle.IsDefault &&
                       m_ShapeShdwScaleFactor.IsDefault;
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

	    internal Ns Ns
	    {
	        get { return m_ns; }
	    }

        /// <summary>
        /// filltype
        /// </summary>
        internal FillType FillType
        {
            get { return m_FillType; }
            set { m_FillType = value; }
        }

	    /// <summary>
	    /// Specifies the color used for the foreground (stroke) of the shape's fill pattern.
	    /// </summary>
	    public ColorValue FillForegnd
	    {
	        get { return m_FillForegnd; }
            set { m_FillForegnd = value; }
	    }
        /// <summary>
        /// Contains the current gradient fill formatting values for the shape
        /// </summary>
        public GradientFill GradientFill
        {
            get
            {
                return this.m_GradientFill;
            }
        }

        internal void SetGradientFill(GradientFill fill)
        {
             this.m_GradientFill = fill;           
        }
	    /// <summary>
	    /// Specifies the color used for the background of the shape's fill pattern.
	    /// </summary>
	    public ColorValue FillBkgnd
	    {
	        get { return m_FillBkgnd; }
            set { m_FillBkgnd = value; }
	    }

	    /// <summary>
	    /// Specifies the fill pattern for the shape.
	    /// </summary>
	    public IntValue FillPattern
	    {
	        get { return m_FillPattern; }
            set { m_FillPattern = value; }
	    }

	    /// <summary>
	    /// Specifies the color used for the foreground (stroke) of the shape's drop shadow fill pattern.
	    /// </summary>
	    public ColorValue ShdwForegnd
	    {
	        get { return m_ShdwForegnd; }
            set { m_ShdwForegnd = value; }
	    }

	    /// <summary>
	    /// Specifies the color used for the background (fill) of the shape's drop shadow fill pattern.
	    /// </summary>
	    public ColorValue ShdwBkgnd
	    {
	        get { return m_ShdwBkgnd; }
            set { m_ShdwBkgnd = value; }
	    }

	    /// <summary>
	    /// Specifies the fill pattern for a shape's shadow.
	    /// </summary>
	    public IntValue ShdwPattern
	    {
	        get { return m_ShdwPattern; }
            set { m_ShdwPattern = value; }
	    }

	    /// <summary>
	    /// Specifies the transparency level for the foreground (fill) color of the shape's fill pattern, from 0 (completely opaque) to 1 (completely transparent).
	    /// </summary>
	    public DoubleValue FillForegndTrans
	    {
	        get { return m_FillForegndTrans; }
            set { m_FillForegndTrans = value; }
	    }

	    /// <summary>
	    /// Specifies the transparency level for the background (fill) color of the shape's fill pattern, from 0 (completely opaque) to 1 (completely transparent).
	    /// </summary>
	    public DoubleValue FillBkgndTrans
	    {
	        get { return m_FillBkgndTrans; }
            set { m_FillBkgndTrans = value; }
	    }

	    /// <summary>
	    /// Specifies transparency level for the foreground (stroke) of the shape's drop shadow fill pattern, from 0.0 (completely opaque) to 1.0 (completely transparent).
	    /// </summary>
	    public DoubleValue ShdwForegndTrans
	    {
	        get { return m_ShdwForegndTrans; }
            set { m_ShdwForegndTrans = value; }
	    }

	    /// <summary>
	    /// Specifies transparency level for the background (fill) of the shape's drop shadow fill pattern, from 0.0 (completely opaque) to 1.0 (completely transparent).
	    /// </summary>
	    public DoubleValue ShdwBkgndTrans
	    {
	        get { return m_ShdwBkgndTrans; }
            set { m_ShdwBkgndTrans = value; }
	    }

	    /// <summary>
	    /// Specifies the type of shadow for a shape.
	    /// </summary>
	    public ShapeShdwType ShapeShdwType
	    {
	        get { return m_ShapeShdwType; }
            set { m_ShapeShdwType = value; }
	    }
        /// <summary>
        /// Specifies the type of shadow for a shape.
        /// </summary>
        public ShapeShdwShow ShapeShdwShow
        {
            get { return m_ShapeShdwShow; }
            set { m_ShapeShdwShow = value; }
        }
	    /// <summary>
	    /// Determines the distance in page units that a shape's shadow is offset horizontally from the shape.
	    /// </summary>
	    public DoubleValue ShapeShdwOffsetX
	    {
	        get { return m_ShapeShdwOffsetX; }
            set { m_ShapeShdwOffsetX = value; }
	    }

	    /// <summary>
	    /// Determines the distance in page units that a shape's shadow is offset vertically from the shape.
	    /// </summary>
	    public DoubleValue ShapeShdwOffsetY
	    {
	        get { return m_ShapeShdwOffsetY; }
            set { m_ShapeShdwOffsetY = value; }
	    }

	    /// <summary>
	    /// Specifies the angle of oblique direction of a shape's shadow.
	    /// </summary>
	    public DoubleValue ShapeShdwObliqueAngle
	    {
	        get { return m_ShapeShdwObliqueAngle; }
            set { m_ShapeShdwObliqueAngle = value; }
	    }

	    /// <summary>
	    /// Specifies the percentage by which the shadow of a shape can be enlarged or reduced.
	    /// </summary>
	    public DoubleValue ShapeShdwScaleFactor
	    {
	        get { return m_ShapeShdwScaleFactor; }
            set { m_ShapeShdwScaleFactor = value; }
	    }
        /// <summary>
	    /// Specifies the shadow blur size of a shape.
        /// cannot draw blur now, but can parse from vsdx now.
	    /// </summary>
        public DoubleValue ShapeShdwBlur
        {
            get { return m_ShapeShdwBlur; }
            set { m_ShapeShdwBlur = value; }
        }
        #endregion

        #region Internal Class

        internal class FillNode : Node
        {
            #region Private fields
            private Fill m_obj;
            #endregion

            #region Public Constructors
            internal FillNode(Fill obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal FillNode(Fill obj)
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
