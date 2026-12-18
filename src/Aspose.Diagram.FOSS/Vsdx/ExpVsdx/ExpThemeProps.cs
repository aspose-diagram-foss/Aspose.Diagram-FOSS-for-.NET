namespace Aspose.Diagram.OpenXML
{
    class ExpThemeProps
    {
        private ThemeProps m_ThemeProps;
        private XmlTextWriter m_writer;
        internal ExpThemeProps(ThemeProps ts, XmlTextWriter writer)
        {
            m_ThemeProps = ts;
            m_writer = writer;
        }
        internal void Write()
        {
            WriteThemeIndex();
            WriteColorSchemeIndex();
            WriteConnectorSchemeIndex();
            WriteEffectSchemeIndex();
            WriteFontSchemeIndex();
            WriteQuickStyleLineColor();
            WriteQuickStyleFillColor();
            WriteQuickStyleShadowColor();
            WriteQuickStyleFontColor();
            WriteQuickStyleLineMatrix();
            WriteQuickStyleFillMatrix();
            WriteQuickStyleEffectsMatrix();
            WriteQuickStyleFontMatrix();
            WriteQuickStyleType();
            WriteQuickStyleVariation();
            WriteVariationColorIndex();
            WriteVariationStyleIndex();


            WriteSketchSeed();
            WriteSketchAmount();
            WriteSketchEnabled();
            WriteSketchLineWeight();
            WriteSketchLineChange();
            WriteSketchFillChange();
        }
        #region WriteThemeProps
        internal void WriteThemeIndex()
        {
            m_writer.SaveValue(VsdxConst.ThemeProps.ThemeIndex, m_ThemeProps.ThemeIndex);
        }
        internal void WriteColorSchemeIndex()
        {
            m_writer.SaveValue(VsdxConst.ThemeProps.ColorSchemeIndex, m_ThemeProps.ColorSchemeIndex);
        }

        internal void WriteConnectorSchemeIndex()
        {
            m_writer.SaveValue(VsdxConst.ThemeProps.ConnectorSchemeIndex, m_ThemeProps.ConnectorSchemeIndex);
        }

        internal void WriteEffectSchemeIndex()
        {
            m_writer.SaveValue(VsdxConst.ThemeProps.EffectSchemeIndex, m_ThemeProps.EffectSchemeIndex);
        }

        internal void WriteFontSchemeIndex()
        {
            m_writer.SaveValue(VsdxConst.ThemeProps.FontSchemeIndex, m_ThemeProps.FontSchemeIndex);
        }

        internal void WriteQuickStyleLineColor()
        {
            m_writer.SaveValue(VsdxConst.ThemeProps.QuickStyleLineColor, m_ThemeProps.QuickStyleLineColor);
        }

        internal void WriteQuickStyleFillColor()
        {
            m_writer.SaveValue(VsdxConst.ThemeProps.QuickStyleFillColor, m_ThemeProps.QuickStyleFillColor);
        }
        internal void WriteQuickStyleShadowColor()
        {
            m_writer.SaveValue(VsdxConst.ThemeProps.QuickStyleShadowColor, m_ThemeProps.QuickStyleShadowColor);
        }
        internal void WriteQuickStyleFontColor()
        {
            m_writer.SaveValue(VsdxConst.ThemeProps.QuickStyleFontColor, m_ThemeProps.QuickStyleFontColor);
        }

        internal void WriteQuickStyleLineMatrix()
        {
            m_writer.SaveValue(VsdxConst.ThemeProps.QuickStyleLineMatrix, m_ThemeProps.QuickStyleLineMatrix);
        }

        internal void WriteQuickStyleFillMatrix()
        {
            m_writer.SaveValue(VsdxConst.ThemeProps.QuickStyleFillMatrix, m_ThemeProps.QuickStyleFillMatrix);
        }
        internal void WriteQuickStyleEffectsMatrix()
        {
            m_writer.SaveValue(VsdxConst.ThemeProps.QuickStyleEffectsMatrix, m_ThemeProps.QuickStyleEffectsMatrix);
        }
        internal void WriteQuickStyleFontMatrix()
        {
            m_writer.SaveValue(VsdxConst.ThemeProps.QuickStyleFontMatrix, m_ThemeProps.QuickStyleFontMatrix);
        }
        internal void WriteQuickStyleType()
        {
            m_writer.SaveValue(VsdxConst.ThemeProps.QuickStyleType, m_ThemeProps.QuickStyleType);
        }
        internal void WriteQuickStyleVariation()
        {
            m_writer.SaveValue(VsdxConst.ThemeProps.QuickStyleVariation, m_ThemeProps.QuickStyleVariation);
        }
        internal void WriteVariationColorIndex()
        {
            m_writer.SaveValue(VsdxConst.ThemeProps.VariationColorIndex, m_ThemeProps.VariationColorIndex);
        }
        internal void WriteVariationStyleIndex()
        {
            m_writer.SaveValue(VsdxConst.ThemeProps.VariationStyleIndex, m_ThemeProps.VariationStyleIndex);
        }

        internal void WriteSketchSeed()
        {
            m_writer.SaveValue(VsdxConst.ThemeProps.SketchSeed, m_ThemeProps.SketchSeed);
        }

        internal void WriteSketchAmount()
        {
            m_writer.SaveValue(VsdxConst.ThemeProps.SketchAmount, m_ThemeProps.SketchAmount);
        }

        internal void WriteSketchEnabled()
        {
            m_writer.SaveValue(VsdxConst.ThemeProps.SketchEnabled, m_ThemeProps.SketchEnabled);
        }

        internal void WriteSketchLineWeight()
        {
            m_writer.SaveValue(VsdxConst.ThemeProps.SketchLineWeight, m_ThemeProps.SketchLineWeight);
        }

        internal void WriteSketchLineChange()
        {
            m_writer.SaveValue(VsdxConst.ThemeProps.SketchLineChange, m_ThemeProps.SketchLineChange);
        }

        internal void WriteSketchFillChange()
        {
            m_writer.SaveValue(VsdxConst.ThemeProps.SketchFillChange, m_ThemeProps.SketchFillChange);
        }

        #endregion
    }
}
