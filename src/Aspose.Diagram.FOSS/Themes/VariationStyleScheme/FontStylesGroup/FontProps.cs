using System;
using System.Drawing;

namespace Aspose.Diagram.Themes
{
    /// <summary>
    /// Specifies properties used to format a text run.
    /// </summary>
    internal class FontProps
    {
        #region Private fields
        private Node m_Node;
        private StyleValue m_Style;
        private SchemeColor m_schemeClr;
        private Color m_rgbClr;
        private int m_IX;
        #endregion Private fields

        #region Public Constructors
        public FontProps(Node parent)
        {
            m_Node = new FontPropsNode(this, parent);
            m_schemeClr = new SchemeColor(Node);
        }
        #endregion Public Constructors

        #region Public properties
        
        public SchemeColor SchemeColor
        {
            get { return m_schemeClr; }
        }

        public Color RgbClr
        {
            get { return m_rgbClr; }
            set { m_rgbClr = value; }
        }

        public StyleValue Style
        {
            get { return m_Style; }
            set { m_Style = value; }
        }

        public int IX
        {
            get { return m_IX; }
            set { m_IX = value; }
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
            get { return VsdxConst.Themes.FontProps; }
        }

        internal class FontPropsNode : Node
        {
            #region Private fields
            private FontProps m_obj;
            #endregion

            #region Public Constructors
            internal FontPropsNode(FontProps obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal FontPropsNode(FontProps obj)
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
