using System;
using System.Drawing;

namespace Aspose.Diagram.Themes
{
    /// <summary>
    /// This element specifies a solid color fill. The shape is filled entirely with the specified color.
    /// </summary>
    internal class PattFill : FillStyle
    {
        #region Private fields
        private Node m_Node;
        private SchemeColor m_fgClr_SchemeColor;
        private SchemeColor m_bgClr_SchemeColor;
        private Color m_fgClr_Color;
        private Color m_bgClr_Color;
        private PresetPatternValue m_prst;
        #endregion Private fields

        #region Public Constructors
        public PattFill(Node parent)
        {
            m_Node = new PattFillNode(this, parent);
            m_fgClr_SchemeColor = new SchemeColor(Node);
            m_bgClr_SchemeColor = new SchemeColor(Node);
        }
        #endregion Public Constructors

        #region Public properties
        
        public SchemeColor FgClr_SchemeColor
        {
            get { return m_fgClr_SchemeColor; }
        }
        public SchemeColor BgClr_SchemeColor
        {
            get { return m_bgClr_SchemeColor; }
        }
        public Color FgClr_Color
        {
            get { return m_fgClr_Color; }
            set { m_fgClr_Color = value; }
        }
        public Color BgClr_Color
        {
            get { return m_bgClr_Color; }
            set { m_bgClr_Color = value; }
        }
        public PresetPatternValue Prst
        {
            get { return m_prst; }
            set { m_prst = value; }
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
            get { return VsdxConst.Themes.PattFill; }
        }

        internal class PattFillNode : Node
        {
            #region Private fields
            private PattFill m_obj;
            #endregion

            #region Public Constructors
            internal PattFillNode(PattFill obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal PattFillNode(PattFill obj)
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
