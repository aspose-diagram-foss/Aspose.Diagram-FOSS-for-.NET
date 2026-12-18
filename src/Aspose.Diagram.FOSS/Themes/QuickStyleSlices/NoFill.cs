using System;

namespace Aspose.Diagram.Themes
{
    /// <summary>
    /// This element specifies a solid color fill. The shape is filled entirely with the specified color.
    /// </summary>
    internal class NoFill : FillStyle
    {
        #region Private fields
        private Node m_Node;
        private int m_IX;
        #endregion Private fields

        #region Public Constructors
        public NoFill(Node parent)
        {
            m_Node = new NoFillNode(this, parent);
        }
        #endregion Public Constructors

        #region Public properties

        public new int IX
        {
            get { return m_IX; }
            set { m_IX = value; }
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
            get { return VsdxConst.Themes.NoFill; }
        }

        internal class NoFillNode : Node
        {
            #region Private fields
            private NoFill m_obj;
            #endregion

            #region Public Constructors
            internal NoFillNode(NoFill obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal NoFillNode(NoFill obj)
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
