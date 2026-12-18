namespace Aspose.Diagram.Themes
{
    /// <summary>
    /// Specifies the properties used to format a text run in shapes.
    /// </summary>
    internal class FontStylesGroup
    {
        #region Private fields
        private Node m_Node;

        private FontPropsCollection m_FontStyles;
        private FontPropsCollection m_ConnectorFontStyles;
        #endregion

        #region Public Constructors

        internal FontStylesGroup(Node parent)
		{
            m_Node = new FontStylesGroupNode(this, parent);
            m_FontStyles = new FontStyles(Node);
            m_ConnectorFontStyles = new ConnectorFontStyles(Node);
        }
        #endregion Public Constructors

        #region Public properties

        public FontPropsCollection FontStyles
        {
            get { return m_FontStyles; }
        }

        public FontPropsCollection ConnectorFontStyles
        {
            get { return m_ConnectorFontStyles; }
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
                return false;
            }
        }

        internal Node Node
        {
            get { return m_Node; }
        }

        internal string NodeName
        {
            get { return VsdxConst.Themes.FontStylesGroup; }
        }

        internal class FontStylesGroupNode : Node
        {
            #region Private fields
            private FontStylesGroup m_obj;
            #endregion

            #region Public Constructors
            internal FontStylesGroupNode(FontStylesGroup obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal FontStylesGroupNode(FontStylesGroup obj)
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
