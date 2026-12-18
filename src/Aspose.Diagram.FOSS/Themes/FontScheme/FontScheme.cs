using System;

namespace Aspose.Diagram.Themes
{
    /// <summary>
    /// Specifies a set of six font properties, as specified in [ISO/IEC29500-1:2011] section 20.1.4.1.18.
    /// </summary>
    internal class FontScheme
    {
        #region Private fields
        private Node m_Node;
        private string m_name;
        private int m_SchemeID;
        private Guid m_SchemeGUID;

        private MajorFontCollection m_majorFont;
        private MinorFontCollection m_minorFont;

        #endregion

        #region Public Constructors

        internal FontScheme(Node parent)
		{
            m_Node = new FontSchemeNode(this, parent);
            m_majorFont = new MajorFontCollection(Node);
            m_minorFont = new MinorFontCollection(Node);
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

        public TextFontCollection MajorFont
        {
            get { return m_majorFont; }
        }

        public TextFontCollection MinorFont
        {
            get { return m_minorFont; }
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
                return m_name == null
                    && m_SchemeID == 0
                    && m_SchemeGUID == Guid.Empty
                    && m_majorFont.Count == 0
                    && m_minorFont.Count == 0;
            }
        }

        internal Node Node
        {
            get { return m_Node; }
        }

        internal string NodeName
        {
            get { return VsdxConst.Themes.FontScheme; }
        }

        internal class FontSchemeNode : Node
        {
            #region Private fields
            private FontScheme m_obj;
            #endregion

            #region Public Constructors
            internal FontSchemeNode(FontScheme obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal FontSchemeNode(FontScheme obj)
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
