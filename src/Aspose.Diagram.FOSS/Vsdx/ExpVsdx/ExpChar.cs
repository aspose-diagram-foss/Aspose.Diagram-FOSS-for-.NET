namespace Aspose.Diagram.OpenXML
{
    class ExpChar
    {
        private Char m_char;
        private XmlTextWriter m_writer;
        internal ExpChar(Char ch, XmlTextWriter writer)
        {
            m_char = ch;
            m_writer = writer;
        }
        internal void Write()
        {
            m_writer.WriteStartElement(VsdxConst.Row);
            if (m_char.IX == ShareConst.IntDefault)
            {
                m_char.IX = 0;
            }
            m_writer.WriteAttribute(DGConst.IX, m_char.IX);
            m_writer.WriteBoolAttribute(DGConst.Del, m_char.Del);
            if (m_char.Del == BOOL.True)
            {
                m_writer.WriteEndElement();
                return;
            }
            WriteFont();
            WriteColor();
            WriteStyle();
            WriteCase();
            WritePos();
            WriteFontScale();
            WriteSize();
            WriteDblUnderline();
            WriteOverline();
            WriteStrikethru();
            WriteHighlight();
            WritePerpendicular();
            WriteDoubleStrikethrough();
            WriteRTLText();
            WriteUseVertical();

            WriteLetterspace();
            WriteColorTrans();
            WriteAsianFont();
            WriteComplexScriptFont();
            WriteLocalizeFont();
            WriteComplexScriptSize();
            WriteLangID();

            m_writer.WriteEndElement();
        }
        internal void WriteFont()
        {
            if (m_char.Font.Value == 3 && !m_char.Color.Ufe.IsDefault && m_char.FontName.Value.Length == 0 && m_char.LangID.Value == 1033)
            {
                m_writer.SaveValue(DGConst.CharConst.Font, "Wingdings");
            }
            else
            {
                if (!m_char.Font.Ufe.IsDefault)
                {
                    m_writer.SaveValue(DGConst.CharConst.Font, m_char.Font.Ufe, m_char.FontName.Value);
                }
                else
                {
                    m_writer.SaveValue(DGConst.CharConst.Font, m_char.FontName.Value);
                }
            }
        }
        internal void WriteStyle()
        {
            m_writer.SaveValue(DGConst.CharConst.Style, m_char.Style.Ufe,(int)m_char.Style.Value);
        }
        internal void WriteColor()
        {
            m_writer.SaveValue(DGConst.CharConst.Color, m_char.Color);
        }
        internal void WriteCase()
        {
            m_writer.SaveValue(DGConst.CharConst.Case, m_char.Case.Ufe, (int)m_char.Case.Value);
        }
        internal void WritePos()
        {
            m_writer.SaveValue(DGConst.CharConst.Pos, m_char.Pos.Ufe, (int)m_char.Pos.Value);
        }
        internal void WriteFontScale()
        {
            m_writer.SaveValue(DGConst.CharConst.FontScale, m_char.FontScale);            
        }
        internal void WriteSize()
        {
            m_writer.SaveValue(DGConst.CharConst.Size, m_char.Size);
        }
        internal void WriteDblUnderline()
        {
            m_writer.SaveValue(DGConst.CharConst.DblUnderline, m_char.DblUnderline);
        }
        internal void WriteOverline()
        {
            m_writer.SaveValue(DGConst.CharConst.Overline, m_char.Overline);
        }
        internal void WriteStrikethru()
        {
            m_writer.SaveValue(DGConst.CharConst.Strikethru, m_char.Strikethru);
        }
        internal void WriteHighlight()
        {
            if (m_char.Highlight.Value == BOOL.True)
            {
                m_writer.SaveValue(DGConst.CharConst.Highlight, m_char.Highlight);
            }
        }
        internal void WritePerpendicular()
        {
            m_writer.SaveValue(DGConst.CharConst.Perpendicular, m_char.Perpendicular);
        }
        internal void WriteDoubleStrikethrough()
        {
            m_writer.SaveValue(DGConst.CharConst.DoubleStrikethrough, m_char.DoubleStrikethrough);
        }
        internal void WriteRTLText()
        {
            if (m_char.RTLText.Value == BOOL.True)
            {
                m_writer.SaveValue(DGConst.CharConst.RTLText, m_char.RTLText);
            }
        }
        internal void WriteUseVertical()
        {
            if (m_char.UseVertical.Value == BOOL.True)
            {
                m_writer.SaveValue(DGConst.CharConst.UseVertical, m_char.UseVertical);
            }
        }
        internal void WriteLetterspace()
        {
            m_writer.SaveValue(DGConst.CharConst.Letterspace, m_char.Letterspace);
        }
        internal void WriteColorTrans()
        {
            m_writer.SaveValue(DGConst.CharConst.ColorTrans, m_char.ColorTrans);
        }
        internal void WriteAsianFont()
        {
            m_writer.SaveValue(DGConst.CharConst.AsianFont, m_char.AsianFontName);
        }
        internal void WriteComplexScriptFont()
        {
            m_writer.SaveValue(DGConst.CharConst.ComplexScriptFont, m_char.ComplexScriptFontName);
        }
        internal void WriteLocalizeFont()
        {
            if (m_char.LocalizeFont.Value != LocalizeFontValue.LocalizeFontOnlyArialSymbol)
            {
                m_writer.SaveValue(DGConst.CharConst.LocalizeFont, m_char.LocalizeFont.Ufe, (int)m_char.LocalizeFont.Value);
            }
        }
        internal void WriteComplexScriptSize()
        {
            m_writer.SaveValue(DGConst.CharConst.ComplexScriptSize, m_char.ComplexScriptSize);
        }
        internal void WriteLangID()
        {
            if (m_char.LangID.IsDefault && m_char.Lang.Value != "")
            {
                m_writer.SaveValue(DGConst.CharConst.LangID, m_char.Lang);
            }
            else
            {
                m_writer.SaveValue(DGConst.CharConst.LangID, m_char.LangID);
            }
        }
    }
}
