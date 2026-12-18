using System;
using System.Drawing;

namespace Aspose.Diagram.Themes
{
    /// <summary>
    /// This element specifies a gs(GradientStop) in the gradFill.
    /// </summary>
    internal class Gs
    {
        #region Private fields
        private int m_IX;
        private Node m_Node;
        private SchemeColor m_schemeClr;
        private Color m_rgbClr;
        private int m_pos;
        #endregion Private fields

        public Gs(Node parent)
        {
            this.m_Node = new GsNode(this, parent);
            m_schemeClr = new SchemeColor(Node);
        }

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
        public int Pos
        {
            get { return m_pos; }
            set { m_pos = value; }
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
        public int IX
        {
            get { return m_IX; }
            set { m_IX = value; }
        }
        internal Node Node
        {
            get { return m_Node; }
        }

        internal string NodeName
        {
            get { return VsdxConst.Themes.Gs; }
        }
        internal class GsNode : Node
        {
            #region Private fields
            private Gs m_obj;
            #endregion

            #region Public Constructors
            internal GsNode(Gs obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal GsNode(Gs obj)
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
