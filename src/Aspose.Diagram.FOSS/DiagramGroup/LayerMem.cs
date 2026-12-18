namespace Aspose.Diagram
{
	/// <summary>
    /// Contains the LayerMember element, which specifies each layer to which the shape is assigned.
	/// </summary>
    public class LayerMem
    {
        #region Private Fields
        private BOOL m_Del = ShareConst.BoolDefault;
        private Node m_Node;
        private Str2Value m_LayerMember = new Str2Value(ShareConst.Empty); 
		#endregion

		#region Public Constructors 
        internal LayerMem(Node parent)
        {
            m_Node = new LayerMemNode(this, parent);
        }
        #endregion

        #region Public properties

        internal Node Node
        {
            get { return m_Node; }
        }

        internal string NodeName
        {
            get { return DGConst.LayerMemConst.LayerMem; }
        }

        /// <summary>
        /// Is default state of object
        /// </summary>
        internal bool IsDefault
        {
            get
            {
                return m_Del == ShareConst.BoolDefault &&
                       m_LayerMember.IsDefault;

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
	    /// Specifies the layer or layers to which the shape is assigned. Layer assignment is specified based on the zero-based index of layers for the page. If a shape is assigned to more than one layer, each layer index appears separated by a semicolon.
	    /// </summary>
	    public Str2Value LayerMember
	    {
	        get { return m_LayerMember; }
	    }

        #endregion
        

        #region Internal Class

        internal class LayerMemNode : Node
        {
            #region Private fields
            private LayerMem m_obj;
            #endregion

            #region Public Constructors
            internal LayerMemNode(LayerMem obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal LayerMemNode(LayerMem obj)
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
            LayerMem copy = new LayerMem(Node);
            copy.m_LayerMember = new Str2Value(ShareConst.Empty);
            copy.m_LayerMember = (Str2Value)this.m_LayerMember.Clone();

            copy.m_Del = this.m_Del;
            return copy;
        }

        #endregion
    }
}
