using System.Drawing;

namespace Aspose.Diagram.Themes
{
    /// <summary>
    /// Specifies a color bound to a user's theme. As with all elements which define a color, it is possible to apply a list of color transforms to the base color defined.
    /// </summary>
    internal class SchemeColor
    {
        #region Private fields
        private Node m_Node;
        //TODO:need add ColorTransform
        private SchemeColorValue m_schemeClr;
        private Color m_rgbClr;
        private int m_alpha;
        private int m_satMod;
        private int m_lumMod;
        private int m_shade;
        private int m_tint;
        #endregion Private fields

        #region Public Constructors
        public SchemeColor(Node parent)
        {
            m_Node = new SchemeColorNode(this, parent);
        }
        #endregion Public Constructors

        #region Public properties

        public SchemeColorValue SchemeClr
        {
            get { return m_schemeClr; }
            set { m_schemeClr = value; }
        }

        public Color RgbClr
        {
            get { return m_rgbClr; }
            set { m_rgbClr = value; }
        }

        public int Alpha
        {
            get { return m_alpha; }
            set { m_alpha = value; }
        }

        public int SatMod
        {
            get { return m_satMod; }
            set { m_satMod = value; }
        }

        public int LumMod
        {
            get { return m_lumMod; }
            set { m_lumMod = value; }
        }

        public int Shade
        {
            get { return m_shade; }
            set { m_shade = value; }
        }

        public int Tint
        {
            get { return m_tint; }
            set { m_tint = value; }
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
            get { return VsdxConst.Themes.SchemeColor; }
        }

        internal class SchemeColorNode : Node
        {
            #region Private fields
            private SchemeColor m_obj;
            #endregion

            #region Public Constructors
            internal SchemeColorNode(SchemeColor obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal SchemeColorNode(SchemeColor obj)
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
