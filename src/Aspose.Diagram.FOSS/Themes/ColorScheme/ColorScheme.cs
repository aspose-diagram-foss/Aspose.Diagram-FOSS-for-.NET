using System;
using System.Drawing;

namespace Aspose.Diagram.Themes
{
    /// <summary>
    /// Specifies a set of twelve color properties, as specified in [ISO/IEC29500-1:2011] section 20.1.6.2, and one additional color property extension, as specified in [ISO/IEC29500-1:2011] section 18.2.10.
    /// </summary>
    internal class ColorScheme
    {
        private static ColorScheme COLORSCHEME0;
        #region Private fields
        private Node m_Node;
        private string m_name;
        private int m_SchemeID;
        private Guid m_SchemeGUID;

        private Color m_dk1;
        private Color m_lt1;
        private Color m_dk2;
        private Color m_lt2;
        private Color m_accent1;
        private Color m_accent2;
        private Color m_accent3;
        private Color m_accent4;
        private Color m_accent5;
        private Color m_accent6;
        private Color m_hlink;
        private Color m_folHlink;
        private Color m_bkgnd;

        private VariationColorSchemeCollection m_VariationColorSchemeLst;
        #endregion

        #region Public Constructors

        internal ColorScheme(Node parent)
		{
            m_Node = new ColorSchemeNode(this, parent);
            m_VariationColorSchemeLst = new VariationColorSchemeCollection(Node);
        }
        #endregion Public Constructors

        #region Public properties
        
        public string Name
        {
            get { return m_name; }
            set { m_name = value; }
        }

        public int SchemeID
        {
            get { return m_SchemeID; }
            set { m_SchemeID = value; }
        }

        public Guid SchemeGUID
        {
            get { return m_SchemeGUID; }
            set { m_SchemeGUID = value; }
        }

        #region Colors

        public Color Dk1
        {
            get { return m_dk1; }
            set { m_dk1 = value; }
        }
        public Color Lt1
        {
            get { return m_lt1; }
            set { m_lt1 = value; }
        }
        public Color Dk2
        {
            get { return m_dk2; }
            set { m_dk2 = value; }
        }
        public Color Lt2
        {
            get { return m_lt2; }
            set { m_lt2 = value; }
        }
        public Color Accent1
        {
            get { return m_accent1; }
            set { m_accent1 = value; }
        }
        public Color Accent2
        {
            get { return m_accent2; }
            set { m_accent2 = value; }
        }
        public Color Accent3
        {
            get { return m_accent3; }
            set { m_accent3 = value; }
        }
        public Color Accent4
        {
            get { return m_accent4; }
            set { m_accent4 = value; }
        }
        public Color Accent5
        {
            get { return m_accent5; }
            set { m_accent5 = value; }
        }
        public Color Accent6
        {
            get { return m_accent6; }
            set { m_accent6 = value; }
        }
        public Color Hlink
        {
            get { return m_hlink; }
            set { m_hlink = value; }
        }
        public Color FolHlink
        {
            get { return m_folHlink; }
            set { m_folHlink = value; }
        }
        public Color Bkgnd
        {
            get { return m_bkgnd; }
            set { m_bkgnd = value; }
        }
        public VariationColorSchemeCollection VariationColorSchemeLst
        {
            get { return m_VariationColorSchemeLst; }
        }

        #endregion Colors

        #endregion Public properties

        #region Internal Class

        /// <summary>
        /// Is default state of object
        /// </summary>
        internal bool IsDefault
        {
            get
            {
                return m_name == null
                    && m_SchemeID == 0
                    && m_SchemeGUID == Guid.Empty
                    && m_dk1 == Color.Empty
                    && m_lt1 == Color.Empty
                    && m_dk2 == Color.Empty
                    && m_lt2 == Color.Empty
                    && m_accent1 == Color.Empty
                    && m_accent2 == Color.Empty
                    && m_accent3 == Color.Empty
                    && m_accent4 == Color.Empty
                    && m_accent5 == Color.Empty
                    && m_accent6 == Color.Empty
                    && m_hlink == Color.Empty
                    && m_folHlink == Color.Empty
                    && m_bkgnd == Color.Empty;
            }
        }

        internal Node Node
        {
            get { return m_Node; }
        }

        internal string NodeName
        {
            get { return VsdxConst.Themes.ClrScheme; }
        }

        internal class ColorSchemeNode : Node
        {
            #region Private fields
            private ColorScheme m_obj;
            #endregion

            #region Public Constructors
            internal ColorSchemeNode(ColorScheme obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal ColorSchemeNode(ColorScheme obj)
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
                return base.GetInternalPath() + String.Format(ShareConst.Index, m_obj.SchemeID);
            }
            #endregion
        }
        #endregion
    }
}
