using System;

namespace Aspose.Diagram.Themes
{
    /// <summary>
    /// this class is obsolete, should be deleted in next version
    /// Specifies a set of six quick style slices of fill, line, and effect properties, as specified in [ISO/IEC29500-1:2011] section 20.1.4.1.14. These formats are used in connector shapes, masters, and styles.
    /// </summary>
    internal class ConnectorScheme
    {
        #region Private fields
        private Node m_Node;
        private string m_name;
        private int m_SchemeID;
        private Guid m_SchemeGUID;

        private LineStyleLst m_LineStyleLst;
        private FillStyleLst m_FillStyleLst;
        private EffectStyleLst m_EffectStyleLst;
        private FillStyleLst m_BgFillStyleLst;
        #endregion

        #region Public Constructors

        internal ConnectorScheme(Node parent)
		{
            m_Node = new ConnectorSchemeNode(this, parent);
            m_LineStyleLst = new LineStyleLst(Node);
            m_FillStyleLst = new FillStyleLst(Node);
            m_EffectStyleLst = new EffectStyleLst(Node);
            m_BgFillStyleLst = new FillStyleLst(Node, true);
        }
        #endregion Public Constructors

        #region Public properties

        public string Name
        {
            get { return m_name; }
            set { m_name = value; }
        }

        public int SchemeID
        {
            get { return m_SchemeID; }
            set { m_SchemeID = value; }
        }

        public Guid SchemeGUID
        {
            get { return m_SchemeGUID; }
            set { m_SchemeGUID = value; }
        }

        public LineStyleLst LineStyleLst
        {
            get { return m_LineStyleLst; }
        }

        public FillStyleLst FillStyleLst
        {
            get { return m_FillStyleLst; }
        }

        public EffectStyleLst EffectStyleLst
        {
            get { return m_EffectStyleLst; }
        }

        public FillStyleLst BgFillStyleLst
        {
            get { return m_BgFillStyleLst; }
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
            get { return VsdxConst.Themes.ConnectorScheme; }
        }

        internal class ConnectorSchemeNode : Node
        {
            #region Private fields
            private ConnectorScheme m_obj;
            #endregion

            #region Public Constructors
            internal ConnectorSchemeNode(ConnectorScheme obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal ConnectorSchemeNode(ConnectorScheme obj)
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
                return base.GetInternalPath() + String.Format(ShareConst.Index, m_obj.SchemeID);
            }
            #endregion
        }
        #endregion
    }
}
