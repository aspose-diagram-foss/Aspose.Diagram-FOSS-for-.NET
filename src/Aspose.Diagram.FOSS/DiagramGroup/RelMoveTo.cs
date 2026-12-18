using System;

namespace Aspose.Diagram
{

	/// <summary>
	/// Contains the x- and y-coordinates of the first vertex of a shape, or contains the x- and y-coordinates of the first vertex after a break in a path.Coordinates are specified as relative coordinates.
	/// </summary>
    public class RelMoveTo : Coordinate
    {
        #region Private fields
        private BOOL m_Del = ShareConst.BoolDefault;
        private int m_IX = ShareConst.IntDefault;
        private Node m_Node;
        private DoubleValue m_X = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
		private DoubleValue m_Y = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
		#endregion

		#region Public constructors 

        /// <summary>
        /// Creates an instance of the <see cref="Aspose.Diagram.MoveTo" /> class.
        /// </summary>
        public RelMoveTo()
        {
            this.m_Node = new RelMoveToNode(this);
        }

        #endregion

        #region Internal constructors

        internal RelMoveTo(Node parent)
        {
            this.m_Node = new RelMoveToNode(this, parent);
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
                       (m_Y.Ufe.F.Length > 0 && m_Y.Ufe.F != BinConst.Inh);
            }
        }
        #endregion

        #region Public properties

        internal override Node Node
        {
            get { return m_Node; }
        }

        internal string NodeName
        {
            get { return DGConst.GeomConst.RelMoveTo; }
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
                       m_Y.IsDefault;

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
	    ///X element represents the x-coordinate of the first vertex of a path. If the MoveTo element appears between two elements, the X element represents the x-coordinate of the first vertex after the break in the path
	    /// </summary>
	    public DoubleValue X
	    {
	        get { return m_X; }
            set { m_X = value; }
	    }

	    /// <summary>
	    ///Y element represents the y-coordinate of the first vertex of a path. If the MoveTo element appears between two elements, the Y element represents the y-coordinate of the first vertex after the break in the path.
	    /// </summary>
	    public DoubleValue Y
	    {
	        get { return m_Y; }
            set { m_Y = value; }
	    }

	    #endregion

        #region Internal Class

        internal class RelMoveToNode : Node
        {
            #region Private fields
            private RelMoveTo m_obj;
            #endregion

            #region Public Constructors
            internal RelMoveToNode(RelMoveTo obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal RelMoveToNode(RelMoveTo obj)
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
