using System;
using Aspose.Diagram.Manipulation;

namespace Aspose.Diagram
{

	/// <summary>
	/// Contains a collection of Tab elements.
	/// </summary>
    public class Tab : ICloneable
    {
        #region Private fields
        private BOOL m_Del = ShareConst.BoolDefault;
        private int m_IX = ShareConst.IntDefault;
        private Node m_Node;

        private DoubleValue m_Position =  new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
        private Alignment m_Alignment = new Alignment(AlignmentValue.Undefined);

        private StrValue m_Leader = new StrValue(ShareConst.Empty);
	    
		#endregion

		#region Public Constructors 

        internal Tab(Node parent)
        {
            m_Node = new TabNode(this, parent);
            m_Position= new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
            m_Alignment = new Alignment(AlignmentValue.Undefined);
        }
        #endregion

        #region Public properties

        internal Node Node
        {
            get { return m_Node; }
        }

        internal string NodeName
        {
            get { return DGConst.TabsConst.Tab; }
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
                       //m_Position.IsDefault &&
                       //m_Alignment.IsDefault &&
                       m_Leader.IsDefault;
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
	    ///Specifies the position of a tab stop.
	    /// </summary>
	    public DoubleValue Position
	    {
	        get { return m_Position; }
            set { m_Position = value; }
	    }

	    /// <summary>
	    ///Specifies the tab alignment.
	    /// </summary>
	    public Alignment Alignment
	    {
	        get { return m_Alignment; }
            set { m_Alignment = value; }
	    }

	    /// <summary>
	    /// Specified the leader.
	    /// </summary>
	    public StrValue Leader
	    {
	        get { return m_Leader; }
            set { m_Leader = value; }
	    }



	    #endregion

        #region Internal Class

        internal class TabNode : Node
        {
            #region Private fields
            private Tab m_obj;
            #endregion

            #region Public Constructors
            internal TabNode(Tab obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal TabNode(Tab obj)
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
