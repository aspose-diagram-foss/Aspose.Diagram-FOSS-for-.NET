using System;

namespace Aspose.Diagram.Themes
{
    /// <summary>
    /// This element specifies a gradient color fill. The properties of this class are read from theme{n}.xml
    /// </summary>
    internal class GradFill : FillStyle
    {
        #region Private fields
        private Node m_Node;
        private FlipValue m_flip;
        private BOOL m_rotWithShape;
        private GsLst m_gsLst;
        private Lin m_lin;
        private PathValue m_path;
        private TileRect m_tileRect;
        
        #endregion Private fields

        #region Public Constructors
        public GradFill(Node parent)
        {
            m_Node = new GradFillNode(this, parent);
            m_gsLst = new GsLst(Node);
        }
        #endregion Public Constructors

        #region Public properties
        
        public FlipValue Flip
        {
            get { return m_flip; }
            set { m_flip = value; }
        }

        public BOOL RotWithShape
        {
            get { return m_rotWithShape; }
            set { m_rotWithShape = value; }
        }
        public GsLst GsLst
        {
            get { return m_gsLst; }
        }
        public Lin Lin
        {
            get { return m_lin; }
            set { m_lin = value; }
        }
        public PathValue Path
        {
            get { return m_path; }
            set { m_path = value; }
        }
        public TileRect TileRect
        {
            get { return m_tileRect; }
            set { m_tileRect = value; }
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
            get { return VsdxConst.Themes.GradFill; }
        }

        internal class GradFillNode : Node
        {
            #region Private fields
            private GradFill m_obj;
            #endregion

            #region Public Constructors
            internal GradFillNode(GradFill obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal GradFillNode(GradFill obj)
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
