namespace Aspose.Diagram.Themes
{
    internal class LineStyles
    {
        #region Private fields
        private Node m_Node;

        private LineStyleCollection m_FmtSchemeLineStyles;
        private LineStyleCollection m_FmtConnectorSchemeLineStyles;
        #endregion

        #region Public Constructors

        internal LineStyles(Node parent)
		{
            m_Node = new LineStylesNode(this, parent);
            m_FmtSchemeLineStyles = new FmtSchemeLineStyles(Node);
            m_FmtConnectorSchemeLineStyles = new FmtConnectorSchemeLineStyles(Node);
        }
        #endregion Public Constructors

        #region Public properties

        public LineStyleCollection FmtSchemeLineStyles
        {
            get { return m_FmtSchemeLineStyles; }
        }

        public LineStyleCollection FmtConnectorSchemeLineStyles
        {
            get { return m_FmtConnectorSchemeLineStyles; }
        }

        #endregion Public properties

        #region Internal Class

        /// <summary>
        /// Is default state of object
        /// </summary>
        internal bool IsDefault
        {
            get
            {
                return m_FmtSchemeLineStyles.Count == 0 && m_FmtConnectorSchemeLineStyles.Count == 0;
            }
        }

        internal Node Node
        {
            get { return m_Node; }
        }

        internal string NodeName
        {
            get { return VsdxConst.Themes.LineStyles; }
        }

        internal class LineStylesNode : Node
        {
            #region Private fields
            private LineStyles m_obj;
            #endregion

            #region Public Constructors
            internal LineStylesNode(LineStyles obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal LineStylesNode(LineStyles obj)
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
            //protected override string GetPath()
            //{
            //    return base.GetPath() + String.Format(ShareConst.Index, m_obj.IX);
            //}
            #endregion
        }
        #endregion
    }
}
