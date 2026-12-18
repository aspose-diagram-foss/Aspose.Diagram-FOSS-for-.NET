using System;
using Aspose.Diagram.Manipulation;

namespace Aspose.Diagram
{
	/// <summary>
    /// Contains set of indexes which specify using of themes.
	/// </summary>
    internal class ThemeProps : ICloneable
    {
        #region Private Fields
        private BOOL m_Del = ShareConst.BoolDefault;
	    private Node m_Node;
        private IntValue m_ThemeIndex = new IntValue(ShareConst.IntDefault, MeasureConst.Undefined);
        private IntValue m_ColorSchemeIndex = new IntValue(ShareConst.IntDefault, MeasureConst.Undefined);
        private IntValue m_EffectSchemeIndex = new IntValue(ShareConst.IntDefault, MeasureConst.Undefined);
        private IntValue m_ConnectorSchemeIndex = new IntValue(ShareConst.IntDefault, MeasureConst.Undefined);
        private IntValue m_FontSchemeIndex = new IntValue(ShareConst.IntDefault, MeasureConst.Undefined);
        
        private IntValue m_VariationColorIndex = new IntValue(ShareConst.IntDefault, MeasureConst.Undefined);
        private IntValue m_VariationStyleIndex = new IntValue(ShareConst.IntDefault, MeasureConst.Undefined);

        private IntValue m_QuickStyleLineColor = new IntValue(ShareConst.IntDefault, MeasureConst.Undefined);
        private IntValue m_QuickStyleFillColor = new IntValue(ShareConst.IntDefault, MeasureConst.Undefined);
        private IntValue m_QuickStyleShadowColor = new IntValue(ShareConst.IntDefault, MeasureConst.Undefined);
        private IntValue m_QuickStyleFontColor = new IntValue(ShareConst.IntDefault, MeasureConst.Undefined);
        private IntValue m_QuickStyleLineMatrix = new IntValue(ShareConst.IntDefault, MeasureConst.Undefined);
        private IntValue m_QuickStyleFillMatrix = new IntValue(ShareConst.IntDefault, MeasureConst.Undefined);
        private IntValue m_QuickStyleEffectsMatrix = new IntValue(ShareConst.IntDefault, MeasureConst.Undefined);
        private IntValue m_QuickStyleFontMatrix = new IntValue(ShareConst.IntDefault, MeasureConst.Undefined);
        private IntValue m_QuickStyleType = new IntValue(ShareConst.IntDefault, MeasureConst.Undefined);
        private IntValue m_QuickStyleVariation = new IntValue(ShareConst.IntDefault, MeasureConst.Undefined);

        private IntValue m_SketchSeed = new IntValue(ShareConst.IntDefault, MeasureConst.Undefined);
        private BoolValue m_SketchEnabled = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
        private IntValue m_SketchAmount = new IntValue(ShareConst.IntDefault, MeasureConst.Undefined);
        private DoubleValue m_SketchLineWeight = new DoubleValue(ShareConst.DoubleDefault, MeasureConst.Undefined);
        private BoolValue m_SketchLineChange = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);
        private BoolValue m_SketchFillChange = new BoolValue(ShareConst.BoolDefault, MeasureConst.Undefined);


        #endregion

        #region Public Constructors 
        internal ThemeProps(Node parent)
        {
            m_Node = new ThemePropsNode(this, parent);
        }
        #endregion

        #region Public properties

        internal Node Node
        {
            get { return m_Node; }
        }

        internal string NodeName
        {
            get { return VsdxConst.ThemeProps.ThemeProp; }
        }

        /// <summary>
        /// Is default state of object
        /// </summary>
        internal bool IsDefault
        {
            get
            {
                return m_Del == ShareConst.BoolDefault &&
                       m_ThemeIndex.IsDefault &&
                       m_ColorSchemeIndex.IsDefault &&
                       m_EffectSchemeIndex.IsDefault &&
                       m_ConnectorSchemeIndex.IsDefault &&
                       m_FontSchemeIndex.IsDefault &&
                       m_VariationColorIndex.IsDefault &&
                       m_VariationStyleIndex.IsDefault &&
                       m_QuickStyleLineColor.IsDefault &&
                       m_QuickStyleFillColor.IsDefault &&
                       m_QuickStyleShadowColor.IsDefault &&
                       m_QuickStyleFontColor.IsDefault &&
                       m_QuickStyleLineMatrix.IsDefault &&
                       m_QuickStyleFillMatrix.IsDefault &&
                       m_QuickStyleEffectsMatrix.IsDefault &&
                       m_QuickStyleFontMatrix.IsDefault &&
                       m_QuickStyleType.IsDefault &&
                       m_QuickStyleVariation.IsDefault;

            }
        }
        /// <summary>
        /// A flag indicating whether the element has been deleted locally. A value of 1 indicates that the element was deleted locally.
        /// </summary>
        public BOOL Del
        {
            get { return m_Del; }
            set { m_Del = value; }
        }

	    /// <summary>
        /// Specifies the index of the primary scheme dynamic theme component
	    /// </summary>
        public IntValue ThemeIndex
	    {
            get { return m_ThemeIndex; }
            set { m_ThemeIndex = value; }
	    }
        /// <summary>
        /// Specifies the index of the color scheme dynamic theme component.
        /// </summary>
        public IntValue ColorSchemeIndex
        {
            get { return m_ColorSchemeIndex; }
            set { m_ColorSchemeIndex = value; }
        }
        /// <summary>
        /// Specifies the index of the connector scheme dynamic theme component.
        /// </summary>
        public IntValue ConnectorSchemeIndex
        {
            get { return m_ConnectorSchemeIndex; }
            set { m_ConnectorSchemeIndex = value; }
        }
        /// <summary>
        /// Specifies the index of the effect scheme dynamic theme component.
        /// </summary>
        public IntValue EffectSchemeIndex
        {
            get { return m_EffectSchemeIndex; }
            set { m_EffectSchemeIndex = value; }
        }
        /// <summary>
        /// Specifies the index of the font scheme dynamic theme component.
        /// </summary>
        public IntValue FontSchemeIndex
        {
            get { return m_FontSchemeIndex; }
            set { m_FontSchemeIndex = value; }
        }
        /// <summary>
        /// Specifies the index of the line color quick style slice.
        /// </summary>
        public IntValue QuickStyleLineColor
        {
            get { return m_QuickStyleLineColor; }
            set { m_QuickStyleLineColor = value; }
        }
        /// <summary>
        /// Specifies the index of the fill color quick style slice.
        /// </summary>
        public IntValue QuickStyleFillColor
        {
            get { return m_QuickStyleFillColor; }
            set { m_QuickStyleFillColor = value; }
        }
        /// <summary>
        /// Specifies the index of the shadow color quick style slice.
        /// </summary>
        public IntValue QuickStyleShadowColor
        {
            get { return m_QuickStyleShadowColor; }
            set { m_QuickStyleShadowColor = value; }
        }
        /// <summary>
        /// Specifies the index of the font color quick style slice.
        /// </summary>
        public IntValue QuickStyleFontColor
        {
            get { return m_QuickStyleFontColor; }
            set { m_QuickStyleFontColor = value; }
        }
        /// <summary>
        /// Specifies the index of the line matrix quick style slice.
        /// </summary>
        public IntValue QuickStyleLineMatrix
        {
            get { return m_QuickStyleLineMatrix; }
            set { m_QuickStyleLineMatrix = value; }
        }
        /// <summary>
        /// Specifies the index of the fill matrix quick style slice.
        /// </summary>
        public IntValue QuickStyleFillMatrix
        {
            get { return m_QuickStyleFillMatrix; }
            set { m_QuickStyleFillMatrix = value; }
        }
        /// <summary>
        /// Specifies the index of the effect matrix quick style slice.
        /// </summary>
        public IntValue QuickStyleEffectsMatrix
        {
            get { return m_QuickStyleEffectsMatrix; }
            set { m_QuickStyleEffectsMatrix = value; }
        }
        /// <summary>
        /// Specifies the index of the font matrix quick style slice.
        /// </summary>
        public IntValue QuickStyleFontMatrix
        {
            get { return m_QuickStyleFontMatrix; }
            set { m_QuickStyleFontMatrix = value; }
        }
        /// <summary>
        /// Specifies whether the QuickStyleLineMatrix, QuickStyleFillMatrix, and QuickStyleEffectsMatrix , master, or style refer to the effect scheme dynamic theme component or the connector scheme dynamic theme component regardless of whether the shape, master, or style is a connector.
        /// </summary>
        public IntValue QuickStyleType
        {
            get { return m_QuickStyleType; }
            set { m_QuickStyleType = value; }
        }
        /// <summary>
        /// The QuickStyleVariation can affect formula evaluation of the ThemeVal function token.
        /// </summary>
        public IntValue QuickStyleVariation
        {
            get { return m_QuickStyleVariation; }
            set { m_QuickStyleVariation = value; }
        }
        /// <summary>
        /// Specifies the index of the color scheme list of a dynamic theme variant.
        /// </summary>
        public IntValue VariationColorIndex
        {
            get { return m_VariationColorIndex; }
            set { m_VariationColorIndex = value; }
        }
        /// <summary>
        /// Specifies the index of the style scheme list of a dynamic theme variant.
        /// </summary>
        public IntValue VariationStyleIndex
        {
            get { return m_VariationStyleIndex; }
            set { m_VariationStyleIndex = value; }
        }

        /// <summary>
        /// Specifies the SketchSeed of a dynamic theme variant.
        /// </summary>
        public IntValue SketchSeed
        {
            get { return m_SketchSeed; }
            set { m_SketchSeed = value; }
        }


        /// <summary>
        /// Specifies the SketchEnabled of a dynamic theme variant.
        /// </summary>
        public BoolValue SketchEnabled
        {
            get { return m_SketchEnabled; }
            set { m_SketchEnabled = value; }
        }

        /// <summary>
        /// Specifies the SketchAmount of a dynamic theme variant.
        /// </summary>
        public IntValue SketchAmount
        {
            get { return m_SketchAmount; }
            set { m_SketchAmount = value; }
        }

        /// <summary>
        /// Specifies the SketchLineWeight of a dynamic theme variant.
        /// </summary>
        public DoubleValue SketchLineWeight
        {
            get { return m_SketchLineWeight; }
            set { m_SketchLineWeight = value; }
        }


        /// <summary>
        /// Specifies the SketchLineChange of a dynamic theme variant.
        /// </summary>
        public BoolValue SketchLineChange
        {
            get { return m_SketchLineChange; }
            set { m_SketchLineChange = value; }
        }

        /// <summary>
        /// Specifies the SketchFillChange of a dynamic theme variant.
        /// </summary>
        public BoolValue SketchFillChange
        {
            get { return m_SketchFillChange; }
            set { m_SketchFillChange = value; }
        }
        #endregion

        #region Internal Class

        internal class ThemePropsNode : Node
        {
            #region Private fields
            private ThemeProps m_obj;
            #endregion

            #region Public Constructors
            internal ThemePropsNode(ThemeProps obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal ThemePropsNode(ThemeProps obj)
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
        }
        #endregion

        #region ICloneable Members
        /// <summary>
        /// Creates deep copy of this instance.
        /// </summary>
        /// <returns></returns>
        public object Clone()
        {
            object copy = this.MemberwiseClone();
            CloneHelper.CreateDeepCopy(copy);
            return copy;
        }

        #endregion
    }
}
