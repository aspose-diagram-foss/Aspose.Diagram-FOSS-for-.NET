namespace Aspose.Diagram.Themes
{
    /// <summary>
    /// This element specifies a lin in the gradFill.
    /// </summary>
    internal class TileRect
    {
        #region Private fields
        private Node m_Node;
        private int m_l;
        private int m_t;
        private int m_r;
        private int m_b;
        #endregion Private fields

        #region Public properties

        public int L
        {
            get { return m_l; }
            set { m_l = value; }
        }
        public int T
        {
            get { return m_t; }
            set { m_t = value; }
        }
        public int R
        {
            get { return m_r; }
            set { m_r = value; }
        }
        public int B
        {
            get { return m_b; }
            set { m_b = value; }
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

        internal Node Node
        {
            get { return m_Node; }
        }

        internal string NodeName
        {
            get { return VsdxConst.Themes.TileRect; }
        }

        #endregion
    }
}
