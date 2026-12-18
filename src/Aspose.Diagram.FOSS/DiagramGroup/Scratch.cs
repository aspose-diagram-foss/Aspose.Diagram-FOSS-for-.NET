using System;
using Aspose.Diagram.Manipulation;

namespace Aspose.Diagram
{

	/// <summary>
	/// Contains a work area for entering and testing formulas that are referred to by other elements. This element is typically used to isolate repeated complex calculations.
	/// </summary>
	public class Scratch : ICloneable
    {
        #region Private fields
        private BOOL m_Del = ShareConst.BoolDefault;
        private int m_IX = ShareConst.IntDefault;
        private Node m_Node;
        private Value m_A;
        private Value m_B;
        private Value m_C;
        private Value m_D;
        private DoubleValue m_X = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
		private DoubleValue m_Y = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);

		#endregion

        #region Constructors
        /// <summary>
        /// Constructor.
        /// </summary>
        public Scratch() : this(null)
        {
        }
        internal Scratch(Node parent)
        {
            m_Node = new ScratchNode(this, parent);
            Init();
        }
        #endregion

        #region Public properties

        internal Node Node
        {
            get { return m_Node; }
        }

        internal string NodeName
        {
            get { return DGConst.ScratchConst.Scratch; }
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
                       m_X.IsDefault &&
                       m_Y.IsDefault &&
                       A.IsDefault &&
                       A.IsDefault &&
                       B.IsDefault &&
                       B.IsDefault &&
                       C.IsDefault &&
                       C.IsDefault &&
                       D.IsDefault &&
                       D.IsDefault;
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
	    ///A general-purpose element.
	    /// </summary>
	    public Value A
	    {
	        get { return m_A; }
            set { m_A = value; }
	    }

	    /// <summary>
	    ///A general-purpose scratch element.
	    /// </summary>
	    public Value B
	    {
	        get { return m_B; }
            set { m_B = value; }
	    }

	    /// <summary>
	    ///A general-purpose element.
	    /// </summary>
	    public Value C
	    {
	        get { return m_C; }
            set { m_C = value; }
	    }

	    /// <summary>
	    ///A general-purpose element.
	    /// </summary>
	    public Value D
	    {
	        get { return m_D; }
            set { m_D = value; }
	    }

	    /// <summary>
	    ///Specifies an x-coordinate on a shape in local coordinates. The following table describes the X element based on the element that contains it.
	    /// </summary>
	    public DoubleValue X
	    {
	        get { return m_X; }
            set { m_X = value; }
	    }

	    /// <summary>
	    ///Specifies a y-coordinate on a shape in local coordinates. Local coordinates are those whose frame of reference is the shape, instead of the page.
	    /// </summary>
	    public DoubleValue Y
	    {
	        get { return m_Y; }
            set { m_Y = value; }
	    }

        #endregion

        

        #region Private methods
        private void Init()
        {
            m_A = new Value(DGConst.ScratchConst.A, m_Node);
		    m_B = new Value(DGConst.ScratchConst.B, m_Node);
		    m_C = new Value(DGConst.ScratchConst.C, m_Node);
		    m_D = new Value(DGConst.ScratchConst.D, m_Node);
        }
        #endregion
        #region Internal Class

        internal class ScratchNode : Node
        {
            #region Private fields
            private Scratch m_obj;
            #endregion

            #region Public Constructors
            internal ScratchNode(Scratch obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal ScratchNode(Scratch obj)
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
