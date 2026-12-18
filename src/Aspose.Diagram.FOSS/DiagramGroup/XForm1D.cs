using System;
using Aspose.Diagram.Manipulation;

namespace Aspose.Diagram
{
	/// <summary>
    /// Contains x- and y-coordinates of the begin point and end point of a 1-D shape. This element appears for 1-D shapes only.
	/// </summary>
    public class XForm1D : ICloneable
    {
        #region Private Fields
        private BOOL m_Del = ShareConst.BoolDefault;
        private Node m_Node;
        private DoubleValue m_BeginX = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
        private DoubleValue m_BeginY = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined); 
        private DoubleValue m_EndX = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined); 
        private DoubleValue m_EndY = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined); 
		#endregion

		#region Public Constructors 
        internal XForm1D(Node parent)
        {
            m_Node = new XForm1DNode(this, parent);
        }
        #endregion

        #region Public properties

        internal Node Node
        {
            get { return m_Node; }
        }

        internal string NodeName
        {
            get { return DGConst.XForm1DConst.XForm1D; }
        }

        /// <summary>
        /// Is default state of object
        /// </summary>
        internal bool IsDefault
        {
            get
            {
                return m_Del == ShareConst.BoolDefault &&
                       m_BeginX.IsDefault &&
                       m_BeginY.IsDefault &&
                       m_EndX.IsDefault &&
                       m_EndY.IsDefault;
            }
        }

        //internal ArrayList FormulaConnectors = null;

        /// <summary>
        /// A flag indicating whether the element has been deleted locally. A value of 1 indicates that the element was deleted locally.
        /// </summary>
        public BOOL Del
        {
            get { return m_Del; }
            set { m_Del = value; }
        }

	    /// <summary>
	    /// Represents the x-coordinate of the begin point of the 1-D shape, in relation to the origin of its parent.
	    /// </summary>
	    public DoubleValue BeginX
	    {
	        get { return m_BeginX; }
            set { m_BeginX = value; }
	    }

	    /// <summary>
	    /// Represents the y-coordinate of the begin point of the 1-D shape, in relation to the origin of its parent.
	    /// </summary>
	    public DoubleValue BeginY
	    {
	        get { return m_BeginY; }
            set { m_BeginY = value; }
	    }

	    /// <summary>
	    /// Represents the x-coordinate of the end point of a 1-D shape in relation to the origin of its parent.
	    /// </summary>
	    public DoubleValue EndX
	    {
	        get { return m_EndX; }
            set { m_EndX = value; }
	    }

	    /// <summary>
	    /// Represents the y-coordinate of the end point of a 1-D shape in relation to the origin of its parent.
	    /// </summary>
	    public DoubleValue EndY
	    {
	        get { return m_EndY; }
            set { m_EndY = value; }
	    }

        #endregion
        
        #region Internal Class

        internal class XForm1DNode : Node
        {
            #region Private fields
            private XForm1D m_obj;
            #endregion

            #region Public Constructors
            internal XForm1DNode(XForm1D obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal XForm1DNode(XForm1D obj)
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
