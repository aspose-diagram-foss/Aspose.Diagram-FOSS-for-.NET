using System;
using System.Drawing;

namespace Aspose.Diagram.Themes
{
    /// <summary>
    /// This element specifies a solid color fill. The shape is filled entirely with the specified color.
    /// </summary>
    internal class SolidFill : FillStyle
    {
        #region Private fields
        private Node m_Node;
        private SchemeColor m_schemeClr;
        private Color m_rgbClr;
        #endregion Private fields

        #region Public Constructors
        public SolidFill(Node parent)
        {
            m_Node = new SolidFillNode(this, parent);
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

        #endregion Public properties

        #region Internal Class

        /// <summary>
        /// Is default state of object
        /// </summary>
        internal new bool IsDefault
        {
            get
            {
                return false;
            }
        }

        internal override Node Node
        {
            get { return m_Node; }
        }

        internal override string NodeName
        {
            get { return VsdxConst.Themes.SolidFill; }
        }

        internal class SolidFillNode : Node
        {
            #region Private fields
            private SolidFill m_obj;
            #endregion

            #region Public Constructors
            internal SolidFillNode(SolidFill obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal SolidFillNode(SolidFill obj)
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
