namespace Aspose.Diagram.Themes
{
    internal class LineEx
    {
        private Node m_Node;

        private int m_Rndg = ShareConst.IntDefault;
        private int m_Start = ShareConst.IntDefault;
        private ArrowSizeValue m_StartSize = ArrowSizeValue.Undefined;
        private int m_End = ShareConst.IntDefault;
        private ArrowSizeValue m_EndSize = ArrowSizeValue.Undefined;
        private int m_Pattern = ShareConst.IntDefault;


        #region Public Constructors
        public LineEx(Node parent)
        {
            m_Node = new LineExNode(this, parent);
        }
        #endregion Public Constructors

        public int Rndg
        {
            get { return m_Rndg; }
            set { m_Rndg = value; }
        }
        public int Start
        {
            get { return m_Start; }
            set { m_Start = value; }
        }
        public ArrowSizeValue StartSize
        {
            get { return m_StartSize; }
            set { m_StartSize = value; }
        }
        public int End
        {
            get { return m_End; }
            set { m_End = value; }
        }
        public ArrowSizeValue EndSize
        {
            get { return m_EndSize; }
            set { m_EndSize = value; }
        }
        public int Pattern
        {
            get { return m_Pattern; }
            set { m_Pattern = value; }
        }

        #region Internal Class

        /// <summary>
        /// Is default state of object
        /// </summary>
        internal bool IsDefault
        {
            get
            {
                return (m_Rndg == ShareConst.IntDefault)
                    && (m_Start == ShareConst.IntDefault)
                    && (m_StartSize == ArrowSizeValue.Undefined)
                    && (m_End == ShareConst.IntDefault)
                    && (m_EndSize == ArrowSizeValue.Undefined)
                    && (m_Pattern == ShareConst.IntDefault);
            }
        }

        internal Node Node
        {
            get { return m_Node; }
        }

        internal string NodeName
        {
            get { return VsdxConst.Themes.LineEx; }
        }

        internal class LineExNode : Node
        {
            #region Private fields
            private LineEx m_obj;
            #endregion

            #region Public Constructors
            internal LineExNode(LineEx obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal LineExNode(LineEx obj)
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
                return base.GetInternalPath() + NodeName;
            }
            #endregion
        }
        #endregion
    }
}
