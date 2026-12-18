namespace Aspose.Diagram
{
	/// <summary>
    /// Indicates the alignment of a shape with respect to the guide or guide point to which the shape is glued. The Align element appears only for shapes that are glued to guides or guide points.
	/// </summary>
    public class Align
	{
        #region Private Fields
        private BOOL m_Del = ShareConst.BoolDefault;
	    private Node m_Node;
        private DoubleValue m_AlignLeft = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
        private DoubleValue m_AlignCenter = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
        private DoubleValue m_AlignRight = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
        private DoubleValue m_AlignTop = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
        private DoubleValue m_AlignMiddle = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
        private DoubleValue m_AlignBottom = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
		#endregion

		#region Public Constructors 
        internal Align(Node parent)
        {
            m_Node = new AlignNode(this, parent);
        }
		#endregion

		#region Public properties
        internal Node Node
        {
            get { return m_Node; }
        }

        internal string NodeName
        {
            get { return DGConst.AlignConst.Align; }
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
        /// Is default state of object
        /// </summary>
        internal bool IsDefault
        {
            get
            {
                return m_Del == ShareConst.BoolDefault &&
                       m_AlignLeft.IsDefault &&
                       m_AlignCenter.IsDefault &&
                       m_AlignRight.IsDefault &&
                       m_AlignTop.IsDefault &&
                       m_AlignMiddle.IsDefault &&
                       m_AlignBottom.IsDefault;
            }
        }

	    /// <summary>
	    /// Determines the horizontal position, relative to the origin of its parent, of a vertical guide or guide point to which the shape's left border is aligned.
	    /// </summary>
	    public DoubleValue AlignLeft
	    {
	        get { return m_AlignLeft; }
	    }

	    /// <summary>
	    /// Determines the horizontal position, relative to the origin of its parent, of a vertical guide or guide point to which the shape's horizontal center is aligned.
	    /// </summary>
	    public DoubleValue AlignCenter
	    {
	        get { return m_AlignCenter; }
	    }

	    /// <summary>
	    /// Determines the horizontal position, relative to the origin of its parent, of a vertical guide or guide point to which the shape's right border is aligned.
	    /// </summary>
	    public DoubleValue AlignRight
	    {
	        get { return m_AlignRight; }
	    }

	    /// <summary>
	    /// Determines the vertical position, relative to the origin of its parent, of a horizontal guide or guide point to which the shape's top border is aligned.
	    /// </summary>
	    public DoubleValue AlignTop
	    {
	        get { return m_AlignTop; }
	    }

	    /// <summary>
	    /// Determines the vertical position, relative to the origin of its parent, of a horizontal guide or guide point to which the shape's vertical center is aligned.
	    /// </summary>
	    public DoubleValue AlignMiddle
	    {
	        get { return m_AlignMiddle; }
	    }

	    /// <summary>
	    /// Determines the vertical position, relative to the origin of its parent, of a horizontal guide or guide point to which the shape's bottom border is aligned.
	    /// </summary>
	    public DoubleValue AlignBottom
	    {
	        get { return m_AlignBottom; }
	    }

	    #endregion

        #region Internal Class

        internal class AlignNode : Node
        {
            #region Private fields
            private Align m_obj;
            #endregion

            #region Public Constructors
            internal AlignNode(Align obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal AlignNode(Align obj)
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
            Align copy = new Align(Node);
            copy.m_AlignLeft = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
            copy.m_AlignLeft = (DoubleValue)this.m_AlignLeft.Clone();
            copy.m_AlignCenter = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
            copy.m_AlignCenter = (DoubleValue)this.m_AlignCenter.Clone();
            copy.m_AlignRight = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
            copy.m_AlignRight = (DoubleValue)this.m_AlignRight.Clone();
            copy.m_AlignTop = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
            copy.m_AlignTop = (DoubleValue)this.m_AlignTop.Clone();
            copy.m_AlignMiddle = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
            copy.m_AlignMiddle = (DoubleValue)this.m_AlignMiddle.Clone();
            copy.m_AlignBottom = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
            copy.m_AlignBottom = (DoubleValue)this.m_AlignBottom.Clone();
            copy.m_Del = this.m_Del;
            return copy;
        }

        #endregion


    }
}
