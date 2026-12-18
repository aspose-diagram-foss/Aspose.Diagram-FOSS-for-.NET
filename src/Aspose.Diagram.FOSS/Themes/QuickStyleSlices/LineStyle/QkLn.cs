using System;
using System.Drawing;

namespace Aspose.Diagram.Themes
{
    internal class QkLn
    {
        #region Private fields
        private Node m_Node;
        private LineCapValue m_cap;
        private CompoundLineTypeValue m_CompoundLineType;
        private DashTypeValue m_PrstDashType;
        private int m_lineWidth;
        private SolidFill m_SolidFill;
        private int m_IX;
        #endregion Private fields

        #region Public Constructors
        public QkLn(Node parent)
        {
            m_Node = new LnNode(this, parent);
            m_SolidFill = new SolidFill(Node);
        }
        #endregion Public Constructors

        #region Public properties

        public int LineWidth
        {
            get { return m_lineWidth; }
            set { m_lineWidth = value; }
        }

        public LineCapValue LineCap
        {
            get { return m_cap; }
            set { m_cap = value; }
        }

        public SolidFill SolidFill
        {
            get { return m_SolidFill; }
            set { m_SolidFill = value; }
        }
        public DashTypeValue PrstDashType
        {
            get { return m_PrstDashType; }
            set { m_PrstDashType = value; }
        }
        public CompoundLineTypeValue CompoundLineType
        {
            get { return m_CompoundLineType; }
            set { m_CompoundLineType = value; }
        }

        public int IX
        {
            get { return m_IX; }
            set { m_IX = value; }
        }

        public static QkLn DefaultQkLn
        {
            get
            {
                QkLn qkLn = new QkLn(null);
                qkLn.LineWidth = 10000;
                qkLn.LineCap = LineCapValue.Flat;
                qkLn.PrstDashType = DashTypeValue.Solid;
                qkLn.SolidFill.RgbClr = Color.Black;
                qkLn.CompoundLineType = CompoundLineTypeValue.Sng;
                return qkLn;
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
            get { return VsdxConst.Themes.Ln; }
        }

        internal class LnNode : Node
        {
            #region Private fields
            private QkLn m_obj;
            #endregion

            #region Public Constructors
            internal LnNode(QkLn obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal LnNode(QkLn obj)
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
