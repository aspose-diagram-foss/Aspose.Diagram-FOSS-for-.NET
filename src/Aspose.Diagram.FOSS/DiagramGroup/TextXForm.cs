using System;
using Aspose.Diagram.Manipulation;

namespace Aspose.Diagram
{
	/// <summary>
    /// Contains elements that specify positioning information about a shape's text block.
	/// </summary>
    public class TextXForm : ICloneable
    {        
        #region Private Fields
        private BOOL m_Del = ShareConst.BoolDefault;
        private Node m_Node;
        private DoubleValue m_TxtPinX = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined); 
        private DoubleValue m_TxtPinY = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined); 
        private DoubleValue m_TxtWidth = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
        private DoubleValue m_TxtHeight = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined); 
        private DoubleValue m_TxtLocPinX = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
        private DoubleValue m_TxtLocPinY = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
        private DoubleValue m_TxtAngle = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);

		#endregion

		#region Public Constructors 
        internal TextXForm(Node parent)
        {
            m_Node = new TextXFormNode(this, parent);
        }
        #endregion

        #region Public properties

        internal Node Node
        {
            get { return m_Node; }
        }

        internal string NodeName
        {
            get { return DGConst.TextXFormConst.TextXForm; }
        }

        /// <summary>
        /// Is default state of object
        /// </summary>
	    internal bool IsDefault
	    {
	        get
	        {
                return m_Del == ShareConst.BoolDefault &&
                       m_TxtPinX.IsDefault &&
                       m_TxtPinY.IsDefault &&
                       m_TxtWidth.IsDefault &&
                       m_TxtHeight.IsDefault &&
                       m_TxtLocPinX.IsDefault &&
                       m_TxtLocPinY.IsDefault &&
                       m_TxtAngle.IsDefault;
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
	    /// Specifies the x-coordinate of the text block's center of rotation in relation to the origin of the shape. The default formula, which evaluates to the horizontal center of the shape, is F="Width*0.5".
	    /// </summary>
	    public DoubleValue TxtPinX
	    {
	        get { return m_TxtPinX; }
            set { m_TxtPinX = value; }
	    }

	    /// <summary>
	    /// Specifies the y-coordinate of the text block's center of rotation in relation to the origin of the shape. The default formula, which evaluates to the vertical center of the shape, is F="Height*0.5".
	    /// </summary>
	    public DoubleValue TxtPinY
	    {
	        get { return m_TxtPinY; }
            set { m_TxtPinY = value; }
	    }

	    /// <summary>
	    /// Specifies the width of the text block. The default formula, which evaluates to the width of the shape, is F="Width*1".
	    /// </summary>
	    public DoubleValue TxtWidth
	    {
	        get { return m_TxtWidth; }
            set { m_TxtWidth = value; }
	    }

	    /// <summary>
	    /// Specifies the height of the text block. The default formula, which evaluates to the height of the shape, is F="Height*1".
	    /// </summary>
	    public DoubleValue TxtHeight
	    {
	        get { return m_TxtHeight; }
            set { m_TxtHeight = value; }
	    }

	    /// <summary>
	    /// Specifies the x-coordinate of the text block's center of rotation in relation to the origin of the text block. The default formula, which evaluates to the horizontal center of the text block, is F="TxtWidth*0.5".
	    /// </summary>
	    public DoubleValue TxtLocPinX
	    {
	        get { return m_TxtLocPinX; }
            set { m_TxtLocPinX = value; }
	    }

	    /// <summary>
	    /// Specifies the y-coordinate of the text block's center of rotation relative to the origin of the text block. The default formula, which evaluates to the vertical center of the text block, is F="TxtHeight*0.5".
	    /// </summary>
	    public DoubleValue TxtLocPinY
	    {
	        get { return m_TxtLocPinY; }
            set { m_TxtLocPinY = value; }
	    }

	    /// <summary>
	    /// Specifies the text block's current angle of rotation in relation to the x-axis of the shape. The default is 0 degrees.
	    /// </summary>
	    public DoubleValue TxtAngle
	    {
	        get { return m_TxtAngle; }
            set { m_TxtAngle = value; }
	    }

        #endregion
        

        #region Internal Class

        internal class TextXFormNode : Node
        {
            #region Private fields
            private TextXForm m_obj;
            #endregion

            #region Public Constructors
            internal TextXFormNode(TextXForm obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal TextXFormNode(TextXForm obj)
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
