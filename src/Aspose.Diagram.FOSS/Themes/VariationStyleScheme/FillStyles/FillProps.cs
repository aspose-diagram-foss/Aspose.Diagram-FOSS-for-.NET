using System;

namespace Aspose.Diagram.Themes
{
    internal class FillProps
    {
        #region Private fields
        private Node m_Node;
        private int m_Pattern = ShareConst.IntDefault;
        private int m_IX = ShareConst.IntDefault;
        #endregion Private fields

        #region Public Constructors
        public FillProps(Node parent)
        {
            m_Node = new FillPropsNode(this, parent);
        }
        #endregion Public Constructors

        #region Public properties

        public int Pattern
        {
            get { return m_Pattern; }
            set { m_Pattern = value; }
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
                return (m_Pattern == ShareConst.IntDefault)
                    && (m_IX == ShareConst.IntDefault);
            }
        }

        internal Node Node
        {
            get { return m_Node; }
        }

        internal string NodeName
        {
            get { return VsdxConst.Themes.FillProps; }
        }

        internal class FillPropsNode : Node
        {
            #region Private fields
            private FillProps m_obj;
            #endregion

            #region Public Constructors
            internal FillPropsNode(FillProps obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal FillPropsNode(FillProps obj)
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
