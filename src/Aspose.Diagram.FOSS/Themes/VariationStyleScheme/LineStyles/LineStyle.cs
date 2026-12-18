using System;

namespace Aspose.Diagram.Themes
{
    internal class LineStyle
    {
        #region Private fields
        private Node m_Node;
        //add Sketch
        private LineEx m_LineEx;
        private int m_IX;
        #endregion Private fields

        #region Public Constructors
        public LineStyle(Node parent)
        {
            m_Node = new LineStyleNode(this, parent);
            m_LineEx = new LineEx(Node);
        }
        #endregion Public Constructors

        #region Public properties

        public LineEx LineEx
        {
            get { return m_LineEx; }
        }

        public int IX
        {
            get { return m_IX; }
            set { m_IX = value; }
        }

        public static LineStyle DefaultLineStyle
        {
            get
            {
                LineStyle lineStyle = new LineStyle(null);
                LineEx lineEx = lineStyle.LineEx;
                lineEx.Rndg = 0;
                lineEx.Start = 0;
                lineEx.StartSize = ArrowSizeValue.Medium;
                lineEx.End = 0;
                lineEx.EndSize = ArrowSizeValue.Medium;
                lineEx.Pattern = 1;
                return lineStyle;
            }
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
            get { return VsdxConst.Themes.LineStyle; }
        }

        internal class LineStyleNode : Node
        {
            #region Private fields
            private LineStyle m_obj;
            #endregion

            #region Public Constructors
            internal LineStyleNode(LineStyle obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal LineStyleNode(LineStyle obj)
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
