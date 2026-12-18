using System;
using Aspose.Diagram.Manipulation;
using Aspose.Diagram.Internal.Rendering;

namespace Aspose.Diagram
{
   
	/// <summary>
    /// Contains elements that control line attributes for a shape, such as pattern, weight, and color. These elements determine whether the line ends are formatted (for example, with an arrowhead), the size of line end formats, radius of the rounding circle applied to the line, and line cap style (round or square).
	/// </summary>
    public class XForm : ICloneable
	{
        #region Private fields
        private BOOL m_Del = ShareConst.BoolDefault;
        private Node m_Node;
        private DoubleValue m_PinX = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
        private DoubleValue m_PinY = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
        private DoubleValue m_Width = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
        private DoubleValue m_Height = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
        private DoubleValue m_LocPinX = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
        private DoubleValue m_LocPinY = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
        private DoubleValue m_Angle = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
        private BoolValue m_FlipX = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
        private BoolValue m_FlipY = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
        private ResizeMode m_ResizeMode = new ResizeMode(ResizeModeValue.Undefined);


        private bool m_HasPinX = false;
        private bool m_HasPinY = false;
        private bool m_HasWidth = false;
        private bool m_HasHeight = false;
        private bool m_HasLocPinX = false;
        private bool m_HasLocPinY = false;
        private bool m_HasAngle = false;
        private bool m_HasFlipX = false;
        private bool m_HasFlipY = false;
        private bool m_HasResizeMode = false;
        private bool m_SetMasterValue = false;

        #endregion

        #region Public Constructors 
        internal XForm(Node parent)
        {
            m_Node = new XFormNode(this, parent);
        }
        #endregion

        #region Public properties

        internal Node Node
        {
            get { return m_Node; }
        }

        internal string NodeName
        {
            get { return DGConst.XFormConst.XForm; }
        }

        internal Shape GetShape()
        {
            Shape.ShapeNode shapeNode = (Shape.ShapeNode)this.Node.Parent;
            return (Shape)shapeNode.Obj;
        }
        /// <summary>
        /// Is default state of object
        /// </summary>
        internal bool IsNaN
        {
            get
            {
                return
                       double.IsNaN(m_PinX.Value)
                       || double.IsNaN(m_PinY.Value)
                       || double.IsNaN(m_LocPinX.Value)
                       || double.IsNaN(m_LocPinY.Value)
                       || double.IsNaN(m_Width.Value)
                       || double.IsNaN(m_Height.Value);
            }
        }

        /// <summary>
        /// Is default state of object
        /// </summary>
        internal bool IsDefault
        {
            get
            {
                return m_Del == ShareConst.BoolDefault &&
                       m_PinX.IsDefault &&
                       m_PinY.IsDefault &&
                       m_Width.IsDefault &&
                       m_Height.IsDefault &&
                       m_LocPinX.IsDefault &&
                       m_LocPinY.IsDefault &&
                       m_Angle.IsDefault &&
                       m_FlipX.IsDefault &&
                       m_FlipY.IsDefault &&
                       m_ResizeMode.IsDefault;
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
        /// Specifies the pin position of the shape
        /// </summary>
        public PinPosValue PinPos
        {
            get
            {
                PinPosValue result = PinPosValue.CenterCenter;
                string LocPinX = this.LocPinX.Ufe.F;
                string LocPinY = this.LocPinY.Ufe.F;
                double lx = -1;
                double ly = -1;
                Shape shape = this.GetShape();
                if (shape != null && shape.MasterShape != null)
                {
                    if (LocPinX.Length == 0 || LocPinX == "Inh")
                    {
                        LocPinX = shape.MasterShape.XForm.LocPinX.Ufe.F;
                    }

                    if (LocPinY.Length == 0 || LocPinY == "Inh")
                    {
                        LocPinY = shape.MasterShape.XForm.LocPinY.Ufe.F;
                    }
                }

                //java50898 F='Height*0.50000000000001'
                if (LocPinX.StartsWith("Width*"))
                {
                    string lPX = LocPinX.Substring(6);
                    if(MiscUtils.IsNumber(lPX))
                    {
                        lx = MiscUtils.ParseDouble(lPX);
                    }
                }
                if (LocPinY.StartsWith("Height*"))
                {
                    string lPY = LocPinY.Substring(7);
                    if (MiscUtils.IsNumber(lPY))
                    {
                        ly = MiscUtils.ParseDouble(lPY);
                    }
                }

                if (ConnectorsHelper.DoubleEqule(lx, 0.5) && ConnectorsHelper.DoubleEqule(ly, 0))
                {
                    return PinPosValue.BottomCenter;
                }
                else if (ConnectorsHelper.DoubleEqule(lx, 0) && ConnectorsHelper.DoubleEqule(ly, 0))
                {
                    return PinPosValue.BottomLeft;
                }
                else if (ConnectorsHelper.DoubleEqule(lx, 1) && ConnectorsHelper.DoubleEqule(ly, 0))
                {
                    return PinPosValue.BottomRight;
                }
                else if (ConnectorsHelper.DoubleEqule(lx, 0.5) && ConnectorsHelper.DoubleEqule(ly, 0.5))
                {
                    return PinPosValue.CenterCenter;
                }
                else if (ConnectorsHelper.DoubleEqule(lx, 0) && ConnectorsHelper.DoubleEqule(ly, 0.5))
                {
                    return PinPosValue.CenterLeft;
                }
                else if (ConnectorsHelper.DoubleEqule(lx, 1) && ConnectorsHelper.DoubleEqule(ly, 0.5))
                {
                    return PinPosValue.CenterRight;
                }
                else if (ConnectorsHelper.DoubleEqule(lx, 0.5) && ConnectorsHelper.DoubleEqule(ly, 1))
                {
                    return PinPosValue.TopCenter;
                }
                else if (ConnectorsHelper.DoubleEqule(lx, 0) && ConnectorsHelper.DoubleEqule(ly, 1))
                {
                    return PinPosValue.TopLeft;
                }
                else if (ConnectorsHelper.DoubleEqule(lx, 1) && ConnectorsHelper.DoubleEqule(ly, 1))
                {
                    return PinPosValue.TopRight;
                }
                else
                {
                    return PinPosValue.Undefined;
                }
            }
            set 
            {
                switch (value)
                {
                    case PinPosValue.BottomCenter:
                        {
                            this.LocPinX.Ufe.F = "Width*0.5";
                            this.LocPinX.Value = Width.Value * 0.5;
                            this.LocPinY.Ufe.F = "Height*0";
                            this.LocPinY.Value = 0;
                            break;
                        }
                    case PinPosValue.BottomLeft:
                        {
                            this.LocPinX.Ufe.F = "Width*0";
                            this.LocPinX.Value = 0;
                            this.LocPinY.Ufe.F = "Height*0";
                            this.LocPinY.Value = 0;
                            break;
                        }
                    case PinPosValue.BottomRight:
                        {
                            this.LocPinX.Ufe.F = "Width*1";
                            this.LocPinX.Value = Width.Value;
                            this.LocPinY.Ufe.F = "Height*0";
                            this.LocPinY.Value = 0;
                            break;
                        }

                    case PinPosValue.CenterCenter:
                        {
                            this.LocPinX.Ufe.F = "Width*0.5";
                            this.LocPinX.Value = Width.Value*0.5;
                            this.LocPinY.Ufe.F = "Height*0.5";
                            this.LocPinY.Value = Height.Value*0.5;
                            break;
                        }

                    case PinPosValue.CenterLeft:
                        {
                            this.LocPinX.Ufe.F = "Width*0";
                            this.LocPinX.Value = 0;
                            this.LocPinY.Ufe.F = "Height*0.5";
                            this.LocPinY.Value = Height.Value * 0.5;
                            break;
                        }

                    case PinPosValue.CenterRight:
                        {
                            this.LocPinX.Ufe.F = "Width*1";
                            this.LocPinX.Value = Width.Value;
                            this.LocPinY.Ufe.F = "Height*0.5";
                            this.LocPinY.Value = Height.Value*0.5;
                            break;
                        }

                    case PinPosValue.TopCenter:
                        {
                            this.LocPinX.Ufe.F = "Width*0.5";
                            this.LocPinX.Value = Width.Value*0.5;
                            this.LocPinY.Ufe.F = "Height*1";
                            this.LocPinY.Value = Height.Value;
                            break;
                        }

                    case PinPosValue.TopLeft:
                        {
                            this.LocPinX.Ufe.F = "Width*0";
                            this.LocPinX.Value = 0;
                            this.LocPinY.Ufe.F = "Height*1";
                            this.LocPinY.Value = Height.Value;
                            break;
                        }
                    case PinPosValue.TopRight:
                        {
                            this.LocPinX.Ufe.F = "Width*1";
                            this.LocPinX.Value = Width.Value;
                            this.LocPinY.Ufe.F = "Height*1";
                            this.LocPinY.Value = Height.Value;
                            break;
                        }
                    default:
                        break;

                }
            }
        }

        /// <summary>
        /// Specifies has pinx.
        /// </summary>
        internal bool HasPinX
        {
            get { return m_HasPinX; }
            set { m_HasPinX = value; }
        }

        /// <summary>
        /// Specifies has piny.
        /// </summary>
        internal bool HasPinY
        {
            get { return m_HasPinY; }
            set { m_HasPinY = value; }
        }

        /// <summary>
        /// Specifies has Width.
        /// </summary>
        internal bool HasWidth
        {
            get { return m_HasWidth; }
            set { m_HasWidth = value; }
        }

        /// <summary>
        /// Specifies has Height.
        /// /// </summary>
        internal bool HasHeight
        {
            get { return m_HasHeight; }
            set { m_HasHeight = value; }
        }
        /// <summary>
        /// Specifies HasLocPinX.
        /// /// </summary>
        internal bool HasLocPinX
        {
            get { return m_HasLocPinX; }
            set { m_HasLocPinX = value; }
        }
        /// <summary>
        /// Specifies HasLocPinY.
        /// /// </summary>
        internal bool HasLocPinY
        {
            get { return m_HasLocPinY; }
            set { m_HasLocPinY = value; }
        }
        /// <summary>
        /// Specifies HasAngle.
        /// /// </summary>
        internal bool HasAngle
        {
            get { return m_HasAngle; }
            set { m_HasAngle = value; }
        }

        /// <summary>
        /// Specifies HasResizeMode.
        /// /// </summary>
        internal bool HasResizeMode
        {
            get { return m_HasResizeMode; }
            set { m_HasResizeMode = value; }
        }
        internal bool SetMasterValue
        {
            get { return m_SetMasterValue; }
            set { m_SetMasterValue = value; }
        }
        /// <summary>
        /// Specifies HasFlipX.
        /// /// </summary>
        internal bool HasFlipX
        {
            get { return m_HasFlipX; }
            set { m_HasFlipX = value; }
        }
        /// <summary>
        /// Specifies HasFlipY.
        /// /// </summary>
        internal bool HasFlipY
        {
            get { return m_HasFlipY; }
            set { m_HasFlipY = value; }
        }
        /// <summary>
        /// Specifies the x-coordinate of the shape's pin (center of rotation) in relation to the origin of its parent.
        /// </summary>
        public DoubleValue PinX
	    {
	        get { return m_PinX; }
            set { m_PinX = value; }
	    }

	    /// <summary>
	    /// Specifies the y-coordinate of the shape's pin (center of rotation) in relation to the origin of its parent.
	    /// </summary>
	    public DoubleValue PinY
	    {
	        get { return m_PinY; }
            set { m_PinY = value; }
	    }

	    /// <summary>
	    /// Contains the width of the associated shape in drawing units.
	    /// </summary>
	    public DoubleValue Width
	    {
	        get { return m_Width; }
            set { m_Width = value; }
	    }

	    /// <summary>
	    /// Specifies the height of the shape in drawing units.
	    /// </summary>
	    public DoubleValue Height
	    {
	        get { return m_Height; }
            set { m_Height = value; }
	    }

	    /// <summary>
	    /// Specifies the x-coordinate of the shape's pin (center of rotation) in relation to the origin of the shape. The default formula for determining LocPinX is: F='Width* 0.5'.
	    /// </summary>
	    public DoubleValue LocPinX
	    {
	        get { return m_LocPinX; }
            set { m_LocPinX = value; }
	    }

	    /// <summary>
	    /// Specifies the y-coordinate of the shape's pin (center of rotation) in relation to the origin of the shape. The default formula for determining LocPinY is: F='Height * 0.5'.
	    /// </summary>
	    public DoubleValue LocPinY
	    {
	        get { return m_LocPinY; }
            set { m_LocPinY = value; }
	    }

	    /// <summary>
	    /// Represents the shape's current angle of rotation in relation to its parent.
	    /// </summary>
	    public DoubleValue Angle
	    {
	        get { return m_Angle; }
            set { m_Angle = value; }
	    }

	    /// <summary>
	    /// 
	    /// Indicates whether the shape has been flipped horizontally
	    /// </summary>
	    public BoolValue FlipX
	    {
	        get { return m_FlipX; }
            set { m_FlipX = value; }
	    }

	    /// <summary>
	    /// Indicates whether the shape has been flipped vertically.
	    /// </summary>
	    public BoolValue FlipY
	    {
	        get { return m_FlipY; }
            set { m_FlipY = value; }
	    }

	    /// <summary>
	    /// Specifies the current resize behavior setting for the shape when contained in a group.
	    /// </summary>
	    public ResizeMode ResizeMode
	    {
	        get { return m_ResizeMode; }
            set { m_ResizeMode = value; }
	    }

        #endregion

        


        #region Internal Class

        internal class XFormNode : Node
        {
            #region Private fields
            private XForm m_obj;
            #endregion

            #region Public Constructors
            internal XFormNode(XForm obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal XFormNode(XForm obj)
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
