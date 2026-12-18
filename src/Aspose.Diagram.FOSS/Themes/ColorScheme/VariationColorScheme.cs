using System;
using System.Drawing;

namespace Aspose.Diagram.Themes
{
    /// <summary>
    /// Specifies a color scheme list of a dynamic theme variant.
    /// </summary>
    internal class VariationColorScheme
    {
        #region Private fields
        private Node m_Node;
        private int m_IX;
        private bool m_monotone = false;
        private Color m_varColor1;
        private Color m_varColor2;
        private Color m_varColor3;
        private Color m_varColor4;
        private Color m_varColor5;
        private Color m_varColor6;
        private Color m_varColor7;

        #endregion

        #region Public Constructors

        internal VariationColorScheme(Node parent)
		{
            m_Node = new VariationColorSchemeNode(this, parent);
        }
        #endregion Public Constructors

        #region Public properties
        
        public int IX
        {
            get { return m_IX; }
            set { m_IX = value; }
        }
        public Color VarColor1
        {
            get { return m_varColor1; }
            set { m_varColor1 = value; }
        }
        public Color VarColor2
        {
            get { return m_varColor2; }
            set { m_varColor2 = value; }
        }
        public Color VarColor3
        {
            get { return m_varColor3; }
            set { m_varColor3 = value; }
        }
        public Color VarColor4
        {
            get { return m_varColor4; }
            set { m_varColor4 = value; }
        }
        public Color VarColor5
        {
            get { return m_varColor5; }
            set { m_varColor5 = value; }
        }
        public Color VarColor6
        {
            get { return m_varColor6; }
            set { m_varColor6 = value; }
        }
        public Color VarColor7
        {
            get { return m_varColor7; }
            set { m_varColor7 = value; }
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
                return m_IX == 0
                    && m_varColor1 == Color.Empty
                    && m_varColor2 == Color.Empty
                    && m_varColor3 == Color.Empty
                    && m_varColor4 == Color.Empty
                    && m_varColor5 == Color.Empty
                    && m_varColor6 == Color.Empty
                    && m_varColor7 == Color.Empty;
            }
        }

        internal bool IsMonotone
        {
            get
            {
                return m_monotone;
            }
            set
            {
                m_monotone = value;
            }
        }

        internal Node Node
        {
            get { return m_Node; }
        }

        internal string NodeName
        {
            get { return VsdxConst.Themes.VariationClrScheme; }
        }

        internal class VariationColorSchemeNode : Node
        {
            #region Private fields
            private VariationColorScheme m_obj;
            #endregion

            #region Public Constructors
            internal VariationColorSchemeNode(VariationColorScheme obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal VariationColorSchemeNode(VariationColorScheme obj)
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
