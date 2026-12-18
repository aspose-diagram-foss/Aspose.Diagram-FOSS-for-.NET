using System;

namespace Aspose.Diagram.Themes
{
    /// <summary>
    /// Specifies a style scheme list of a dynamic theme variant.
    /// </summary>
    internal class VariationStyleScheme
    {
        public const int FILLIDX = 0;
        public const int LINEIDX = 1;
        public const int EFFECTIDX = 2;
        public const int FONTIDX = 3;

        #region Private fields
        private Node m_Node;
        private int m_IX;
        private int m_Embellishment;
        private VarStyleCollection m_VarStyles;
        #endregion

        #region Public Constructors

        internal VariationStyleScheme(Node parent)
		{
            m_Node = new VariationStyleSchemeNode(this, parent);
            m_VarStyles = new VarStyleCollection(Node);
        }
        #endregion Public Constructors

        #region Public properties

        public int IX
        {
            get { return m_IX; }
            set { m_IX = value; }
        }

        public int Embellishment
        {
            get { return m_Embellishment; }
            set { m_Embellishment = value; }
        }

        public VarStyleCollection VarStyles
        {
            get { return m_VarStyles; }
        }
        public int GetMatrix(int matrixIndex, int type)
        {
            if (matrixIndex >= 100 && matrixIndex <= 103)
                matrixIndex -= 100;
            else
                matrixIndex = 0;

            switch (type)
            {
                case FILLIDX:
                    return VarStyles[matrixIndex].FillIdx;
                case EFFECTIDX:
                    return VarStyles[matrixIndex].EffectIdx;
                case FONTIDX:
                    return VarStyles[matrixIndex].FontIdx;
                case LINEIDX:
                    return VarStyles[matrixIndex].LineIdx;
                default:
                    return 1;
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
            get { return VsdxConst.Themes.VariationStyleScheme; }
        }

        internal class VariationStyleSchemeNode : Node
        {
            #region Private fields
            private VariationStyleScheme m_obj;
            #endregion

            #region Public Constructors
            internal VariationStyleSchemeNode(VariationStyleScheme obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal VariationStyleSchemeNode(VariationStyleScheme obj)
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
