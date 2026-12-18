namespace Aspose.Diagram.Themes
{
    /// <summary>
    /// This element specifies LinearShadeProperties in the gradFill.
    /// </summary>
    internal class Lin
    {
        #region Private fields
        private Node m_Node;
        private int m_ang;
        private BOOL m_scaled;
        #endregion Private fields

        #region Public Constructors
        public Lin(Node parent)
        {
            m_Node = new LinNode(this, parent);
        }
        #endregion Public Constructors

        #region Public properties

        public int Ang
        {
            get { return m_ang; }
            set { m_ang = value; }
        }
        public BOOL Scaled
        {
            get { return m_scaled; }
            set { m_scaled = value; }
        }
        #endregion Public properties

        #region Internal properties

        /// <summary>
        /// Is default state of object
        /// </summary>
        internal bool IsDefault
        {
            get
            {
                return false;
            }
        }

        internal Node Node
        {
            get { return m_Node; }
        }

        internal string NodeName
        {
            get { return VsdxConst.Themes.Lin; }
        }
        internal class LinNode : Node
        {
            #region Private fields
            private Lin m_obj;
            #endregion

            #region Public Constructors
            internal LinNode(Lin obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal LinNode(Lin obj)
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
                return base.GetInternalPath();
            }
            #endregion
        }
        #endregion
    }
}
