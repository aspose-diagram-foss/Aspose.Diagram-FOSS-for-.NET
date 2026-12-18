using System;

namespace Aspose.Diagram
{

	/// <summary>
	/// Contains the x- and y-coordinates and bow of a circular arc represented respectively by the X, Y, and A elements.
	/// </summary>
    public class ArcTo : Coordinate
    {
        #region Private fields
        private BOOL m_Del = ShareConst.BoolDefault;
        private int m_IX = ShareConst.IntDefault;
        private Node m_Node;
        private DoubleValue m_X = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
		private DoubleValue m_Y = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
		private DoubleValue m_A = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
		#endregion

        #region Public constractors

        /// <summary>
        /// Creates an instance of the <see cref="Aspose.Diagram.ArcTo" /> class.
        /// </summary>
        public ArcTo()
        {
            this.m_Node = new ArcToNode(this);
        }

        #endregion

        #region Internal constructors

        internal ArcTo(Node parent)
		{
            m_Node = new ArcToNode(this, parent);
		}

		#endregion

		#region Public properties

        internal override Node Node
        {
            get { return m_Node; }
        }

        internal string NodeName
        {
            get { return DGConst.GeomConst.ArcTo; }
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
                       m_A.IsDefault;

            }
        }

        /// <summary>
        ///  The zero-based index of the element within its parent element.
        /// </summary>
        public override int IX
        {
            get { return m_IX; }
            set { m_IX = value; }
        }
        /// <summary>
        /// A flag indicating whether the element has been deleted locally. A value of 1 indicates that the element was deleted locally.
        /// </summary>
        public override BOOL Del
        {
            get { return m_Del; }
            set { m_Del = value; }
        }

	    /// <summary>
	    ///The x-coordinate of the ending vertex of an arc.
	    /// </summary>
	    public DoubleValue X
	    {
	        get { return m_X; }
            set { m_X = value; }
	    }

	    /// <summary>
	    ///The y-coordinate of the ending vertex of an arc.
	    /// </summary>
	    public DoubleValue Y
	    {
	        get { return m_Y; }
            set { m_Y = value; }
	    }

	    /// <summary>
	    ///The distance from the arc's midpoint to the midpoint of its chord.
	    /// </summary>
	    public DoubleValue A
	    {
	        get { return m_A; }
            set { m_A = value; }
	    }

	    #endregion

        #region Internal methods

        /// <summary>
        /// Is have formula of object
        /// </summary>
        internal bool IsHaveFormula
        {
            get
            {
                return
                       (m_X.Ufe.F.Length > 0 && m_X.Ufe.F != BinConst.Inh) 
                       ||
                       (m_Y.Ufe.F.Length > 0 && m_Y.Ufe.F != BinConst.Inh)
                       ||
                       (m_A.Ufe.F.Length > 0 && m_A.Ufe.F != BinConst.Inh) ;
            }
        }
        #endregion

        #region Internal Class

        internal class ArcToNode : Node
        {
            #region Private fields
            private ArcTo m_obj;
            #endregion

            #region Public Constructors
            internal ArcToNode(ArcTo obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal ArcToNode(ArcTo obj)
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
	}
}
