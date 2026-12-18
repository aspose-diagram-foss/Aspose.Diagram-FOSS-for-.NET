using System;

namespace Aspose.Diagram.Themes
{
    /// <summary>
    /// This element defines a set of effects and 3D properties that can be applied to an object.
    /// </summary>
    internal class EffectStyle
    {
        #region Private fields
        private Node m_Node;

        private OuterShdw m_outerShdw;
        private int m_IX;
        #endregion Private fields

        #region Public Constructors
        public EffectStyle(Node parent)
        {
            m_Node = new EffectStyleNode(this, parent);
        }
        #endregion Public Constructors

        #region Public properties

        public OuterShdw OuterShdw
        {
            get { return m_outerShdw; }
            set { m_outerShdw = value; }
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
            get { return VsdxConst.Themes.EffectStyle; }
        }

        internal class EffectStyleNode : Node
        {
            #region Private fields
            private EffectStyle m_obj;
            #endregion

            #region Public Constructors
            internal EffectStyleNode(EffectStyle obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal EffectStyleNode(EffectStyle obj)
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
