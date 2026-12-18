namespace Aspose.Diagram
{
	/// <summary>
    /// Mapper for ThemeProps class (Vsdx).
	/// </summary>
    internal class ThemePropsMapperVsdx : VsdxMapper
	{

		#region Private fields
        private ThemeProps m_ThemeProps;
		#endregion

		#region Public Constructors 
        public ThemePropsMapperVsdx(ThemeProps themeProps,VsdxXmlHelper xmlHelper)
            : base(themeProps.Node, xmlHelper)
		{
            m_ThemeProps = themeProps;

		}
		#endregion

		#region Protected methods
        public  void LoadChildElements(string value)
        {
            switch (value)
            {
                case VsdxConst.ThemeProps.ThemeIndex:
                    LoadThemeIndex();
                    break;
                case VsdxConst.ThemeProps.ColorSchemeIndex:
                    LoadColorSchemeIndex();
                    break;
                case VsdxConst.ThemeProps.ConnectorSchemeIndex:
                    LoadConnectorSchemeIndex();
                    break;
                case VsdxConst.ThemeProps.EffectSchemeIndex:
                    LoadEffectSchemeIndex();
                    break;
                case VsdxConst.ThemeProps.FontSchemeIndex:
                    LoadFontSchemeIndex();
                    break;
                case VsdxConst.ThemeProps.QuickStyleLineColor:
                    LoadQuickStyleLineColor();
                    break;
                case VsdxConst.ThemeProps.QuickStyleFillColor:
                    LoadQuickStyleFillColor();
                    break;
                case VsdxConst.ThemeProps.QuickStyleShadowColor:
                    LoadQuickStyleShadowColor();
                    break;
                case VsdxConst.ThemeProps.QuickStyleFontColor:
                    LoadQuickStyleFontColor();
                    break;
                case VsdxConst.ThemeProps.QuickStyleLineMatrix:
                    LoadQuickStyleLineMatrix();
                    break;
                case VsdxConst.ThemeProps.QuickStyleFillMatrix:
                    LoadQuickStyleFillMatrix();
                    break;
                case VsdxConst.ThemeProps.QuickStyleEffectsMatrix:
                    LoadQuickStyleEffectsMatrix();
                    break;
                case VsdxConst.ThemeProps.QuickStyleFontMatrix:
                    LoadQuickStyleFontMatrix();
                    break;
                case VsdxConst.ThemeProps.QuickStyleType:
                    LoadQuickStyleType();
                    break;
                case VsdxConst.ThemeProps.QuickStyleVariation:
                    LoadQuickStyleVariation();
                    break;
                case VsdxConst.ThemeProps.VariationColorIndex:
                    LoadVariationColorIndex();
                    break;
                case VsdxConst.ThemeProps.VariationStyleIndex:
                    LoadVariationStyleIndex();
                    break;
                case VsdxConst.ThemeProps.SketchAmount:
                    LoadSketchAmount();
                    break;
                case VsdxConst.ThemeProps.SketchSeed:
                    LoadSketchSeed();
                    break;
                case VsdxConst.ThemeProps.SketchEnabled:
                    LoadSketchEnabled();
                    break;
                case VsdxConst.ThemeProps.SketchLineWeight:
                    LoadSketchLineWeight();
                    break;
                case VsdxConst.ThemeProps.SketchLineChange:
                    LoadSketchLineChange();
                    break;
                case VsdxConst.ThemeProps.SketchFillChange:
                    LoadSketchFillChange();
                    break;
            }
        }
        

		#endregion

		#region Private methods

        #region Load

        public void LoadThemeIndex()
        {
            LoadValue(m_ThemeProps.ThemeIndex);
        }
        public void LoadColorSchemeIndex()
        {
            LoadValue(m_ThemeProps.ColorSchemeIndex);
        }
        public void LoadConnectorSchemeIndex()
        {
            LoadValue(m_ThemeProps.ConnectorSchemeIndex);
        }
        public void LoadEffectSchemeIndex()
        {
            LoadValue(m_ThemeProps.EffectSchemeIndex);
        }
        public void LoadFontSchemeIndex()
        {
            LoadValue(m_ThemeProps.FontSchemeIndex);
        }
        public void LoadQuickStyleLineColor()
        {
            LoadValue(m_ThemeProps.QuickStyleLineColor);
        }
        public void LoadQuickStyleFillColor()
        {
            LoadValue(m_ThemeProps.QuickStyleFillColor);
        }
        public void LoadQuickStyleShadowColor()
        {
            LoadValue(m_ThemeProps.QuickStyleShadowColor);
        }
        public void LoadQuickStyleFontColor()
        {
            LoadValue(m_ThemeProps.QuickStyleFontColor);
        }
        public void LoadQuickStyleLineMatrix()
        {
            LoadValue(m_ThemeProps.QuickStyleLineMatrix);
        }
        public void LoadQuickStyleFillMatrix()
        {
            LoadValue(m_ThemeProps.QuickStyleFillMatrix);
        }
        public void LoadQuickStyleEffectsMatrix()
        {
            LoadValue(m_ThemeProps.QuickStyleEffectsMatrix);
        }
        public void LoadQuickStyleFontMatrix()
        {
            LoadValue(m_ThemeProps.QuickStyleFontMatrix);
        }
        public void LoadQuickStyleType()
        {
            LoadValue(m_ThemeProps.QuickStyleType);
        }
        public void LoadQuickStyleVariation()
        {
            LoadValue(m_ThemeProps.QuickStyleVariation);
        }
        public void LoadVariationColorIndex()
        {
            LoadValue(m_ThemeProps.VariationColorIndex);
        }
        public void LoadVariationStyleIndex()
        {
            LoadValue(m_ThemeProps.VariationStyleIndex);
        }

        public void LoadSketchSeed()
        {
            LoadValue(m_ThemeProps.SketchSeed);
        }

        public void LoadSketchAmount()
        {
            LoadValue(m_ThemeProps.SketchAmount);
        }

        public void LoadSketchEnabled()
        {
            LoadValue(m_ThemeProps.SketchEnabled);
        }

        public void LoadSketchLineWeight()
        {
            LoadValue(m_ThemeProps.SketchLineWeight);
        }

        public void LoadSketchLineChange()
        {
            LoadValue(m_ThemeProps.SketchLineChange);
        }

        public void LoadSketchFillChange()
        {
            LoadValue(m_ThemeProps.SketchFillChange);
        }
        #endregion

        

        #endregion




    }
}
