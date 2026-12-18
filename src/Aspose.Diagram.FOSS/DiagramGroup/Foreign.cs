namespace Aspose.Diagram
{

	/// <summary>
    /// Contains elements specifying the width and height of an object from another program used in a Microsoft Visio document. Also includes elements specifying the distance the object's image is offset within its borders.
	/// </summary>
    public class Foreign
    {
        #region Private Fields
        private BOOL m_Del = ShareConst.BoolDefault;
        private Node m_Node;
        private DoubleValue m_ImgOffsetX = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
        private DoubleValue m_ImgOffsetY = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined); 
        private DoubleValue m_ImgWidth = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
        private DoubleValue m_ImgHeight = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);

		#endregion

		#region Public Constructors 
        internal Foreign(Node parent)
        {
            m_Node = new ForeignNode(this, parent);
		}
		#endregion

		#region Public properties
        internal Node Node
        {
            get { return m_Node; }
        }

        internal string NodeName
        {
            get { return DGConst.ForeignConst.Foreign; }
        }

        /// <summary>
        /// Is default state of object
        /// </summary>
        internal bool IsDefault
        {
            get
            {
                return m_Del == ShareConst.BoolDefault &&
                       m_ImgOffsetX.IsDefault &&
                       m_ImgOffsetY.IsDefault &&
                       m_ImgWidth.IsDefault &&
                       m_ImgHeight.IsDefault;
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
	    /// Determines the distance the object is offset horizontally from the origin of the object's border. The default value is 0; the default formula is F="ImgWidth*0".
	    /// </summary>
	    public DoubleValue ImgOffsetX
	    {
	        get { return m_ImgOffsetX; }
	    }

	    /// <summary>
	    /// Determines the distance the object is offset vertically from the origin of the object's border. The default value is 0; the default formula is F="ImgHeight*0".
	    /// </summary>
	    public DoubleValue ImgOffsetY
	    {
	        get { return m_ImgOffsetY; }
	    }

	    /// <summary>
	    /// Determines the width of the object's image within its border. The default formula is: F="Width*1".
	    /// </summary>
	    public DoubleValue ImgWidth
	    {
	        get { return m_ImgWidth; }
	    }

	    /// <summary>
	    /// Determines the height of the object's image within its border. The default formula is: F="Height*1".
	    /// </summary>
	    public DoubleValue ImgHeight
	    {
	        get { return m_ImgHeight; }
	    }

	    #endregion

        #region Internal Class

        internal class ForeignNode : Node
        {
            #region Private fields
            private Foreign m_obj;
            #endregion

            #region Public Constructors
            internal ForeignNode(Foreign obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal ForeignNode(Foreign obj)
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
            Foreign copy = new Foreign(Node);
            copy.m_ImgOffsetX = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
            copy.m_ImgOffsetX = (DoubleValue)this.m_ImgOffsetX.Clone();
            copy.m_ImgOffsetY = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
            copy.m_ImgOffsetY = (DoubleValue)this.m_ImgOffsetY.Clone();
            copy.m_ImgWidth = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
            copy.m_ImgWidth = (DoubleValue)this.m_ImgWidth.Clone();
            copy.m_ImgHeight = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
            copy.m_ImgHeight = (DoubleValue)this.m_ImgHeight.Clone();
            copy.Del = this.Del;
            return copy;

        }

        #endregion
    }
}
