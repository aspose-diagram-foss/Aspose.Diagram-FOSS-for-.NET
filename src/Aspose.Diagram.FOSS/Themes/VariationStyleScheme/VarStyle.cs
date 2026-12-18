using System;

namespace Aspose.Diagram.Themes
{
    /// <summary>
    /// Specifies a style property of a style scheme list of a dynamic theme variant.
    /// </summary>
    internal class VarStyle
    {
        #region Private fields
        private Node m_Node;
        private int m_IX = ShareConst.IntDefault_;
        private int m_fillIdx = ShareConst.IntDefault_;
        private int m_lineIdx = ShareConst.IntDefault_;
        private int m_effectIdx = ShareConst.IntDefault_;
        private int m_fontIdx = ShareConst.IntDefault_;
        #endregion Private fields

        #region Public Constructors
        public VarStyle(Node parent)
        {
            m_Node = new VarStyleNode(this, parent);
        }
        #endregion Public Constructors

        #region Public properties
        
        public int IX
        {
            get { return m_IX; }
            set { m_IX = value; }
        }

        public int FillIdx
        {
            get { return m_fillIdx; }
            set { m_fillIdx = value; }
        }
        public int LineIdx
        {
            get { return m_lineIdx; }
            set { m_lineIdx = value; }
        }
        public int EffectIdx
        {
            get { return m_effectIdx; }
            set { m_effectIdx = value; }
        }
        public int FontIdx
        {
            get { return m_fontIdx; }
            set { m_fontIdx = value; }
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
                return  m_IX == ShareConst.IntDefault_
                    && m_fillIdx == ShareConst.IntDefault_
                    && m_lineIdx == ShareConst.IntDefault_
                    && m_effectIdx == ShareConst.IntDefault_
                    && m_fontIdx == ShareConst.IntDefault_;
            }
        }

        internal Node Node
        {
            get { return m_Node; }
        }

        internal string NodeName
        {
            get { return VsdxConst.Themes.VarStyle; }
        }

        internal class VarStyleNode : Node
        {
            #region Private fields
            private VarStyle m_obj;
            #endregion

            #region Public Constructors
            internal VarStyleNode(VarStyle obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal VarStyleNode(VarStyle obj)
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
