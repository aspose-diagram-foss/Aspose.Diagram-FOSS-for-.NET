namespace Aspose.Diagram
{

	/// <summary>
	/// Mapper for Char class (XML).
	/// </summary>
	internal class CharsMapperVsdx : VsdxMapperSection
	{

		#region Private fields
        private CharCollection m_Chars;
        private Char m_Char;
        private Diagram m_diagram;
		#endregion

		#region Public Constructors 
        public CharsMapperVsdx(Node parentNode, Diagram diagram,
            CharCollection chars, VsdxXmlHelper xmlHelper)
            : base(parentNode, xmlHelper)
		{
            m_diagram = diagram;
            m_Chars = chars;
		}
		#endregion

		#region Protected methods
        protected override void ReadChildElements()
        {
            NullableString element = new NullableString();
            element.Value = "";
            while (m_vsdxXmlHelperR.ReadSectionElement(element, VsdxConst.Section))
            {
                switch (element.Value)
                {
                    case VsdxConst.Row:
                        NewChar();
                        break;
                    case DGConst.CharConst.Font:
                        LoadFont();
                        break;
                    case DGConst.CharConst.Color:
                        LoadColor();
                        break;
                    case DGConst.CharConst.Style:
                        LoadStyle();
                        break;
                    case DGConst.CharConst.Case:
                        LoadCase();
                        break;
                    case DGConst.CharConst.Pos:
                        LoadPos();
                        break;
                    case DGConst.CharConst.FontScale:
                        LoadFontScale();
                        break;
                    case DGConst.CharConst.Locale:
                        LoadLocale();
                        break;
                    case DGConst.CharConst.Size:
                        LoadSize();
                        break;
                    case DGConst.CharConst.DblUnderline:
                        LoadDblUnderline();
                        break;
                    case DGConst.CharConst.Overline:
                        LoadOverline();
                        break;
                    case DGConst.CharConst.Strikethru:
                        LoadStrikethru();
                        break;
                    case DGConst.CharConst.Highlight:
                        LoadHighlight();
                        break;
                    case DGConst.CharConst.Perpendicular:
                        LoadPerpendicular();
                        break;
                    case DGConst.CharConst.DoubleStrikethrough:
                        LoadDoubleStrikethrough();
                        break;
                    case DGConst.CharConst.RTLText:
                        LoadRTLText();
                        break;
                    case DGConst.CharConst.UseVertical:
                        LoadUseVertical();
                        break;
                    case DGConst.CharConst.Letterspace:
                        LoadLetterspace();
                        break;
                    case DGConst.CharConst.ColorTrans:
                        LoadColorTrans();
                        break;
                    case DGConst.CharConst.AsianFont:
                        LoadAsianFont();
                        break;
                    case DGConst.CharConst.ComplexScriptFont:
                        LoadComplexScriptFont();
                        break;
                    case DGConst.CharConst.LocalizeFont:
                        LoadLocalizeFont();
                        break;
                    case DGConst.CharConst.ComplexScriptSize:
                        LoadComplexScriptSize();
                        break;
                    case DGConst.CharConst.LangID:
                        LoadLangID();
                        break;
                }

            }
        }
		

       

		#endregion

		#region Private methods

        #region Load

        public void NewChar()
        {
            int ix = XmlHelperR.ReadAttributeInt(DGConst.IX, ShareConst.IntDefault);

            if (m_Chars.IsExist(ix))
                m_Char = m_Chars[ix];
            else
            {
                m_Char = new Char(this.Node);
                m_Char.IX = ix;
                m_Char.Del = XmlHelperR.ReadAttributeBool(DGConst.Del, m_Char.Del);
                m_Chars.Add(m_Char);
            }
        }

        public void LoadFont()
		{
            StrValue strFont = new StrValue(string.Empty);
            LoadValue(m_Char.Font.Ufe);
            LoadValue(strFont);
            Font font = null;
            if (strFont.Value.Length > 0)
            {
                font = m_diagram.Fonts.GetFontByName(strFont.Value);
                if (font == null)
                {
                    if (strFont.Value.IndexOf("Themed") == -1)
                    {
                        font = new Font(m_diagram.Fonts.Node);
                        font.Name = strFont.Value;
                        font.ID = m_diagram.Fonts.Add(font) + 1;                       
                    }
                }
            }
            m_Char.Font.Value = font != null ? font.ID : m_Char.Font.Value;
           
            m_Char.FontName = strFont;
		}

		public void LoadColor()
		{
			LoadValue(m_Char.Color);
		}

		public void LoadStyle()
		{
			LoadValue(m_Char.Style.Ufe);
            m_Char.Style.Value = (StyleValue)XmlHelperR.ReadAttributeInt(
                VsdxConst.V, ShareConst.IntDefault);
		}

		public void LoadCase()
		{
			LoadValue(m_Char.Case.Ufe);
            m_Char.Case.Value = (CaseValue)XmlHelperR.ReadAttributeInt(
                VsdxConst.V, ShareConst.IntDefault);
		}

		public void LoadPos()
		{
			LoadValue(m_Char.Pos.Ufe);
            m_Char.Pos.Value = (PosValue)XmlHelperR.ReadAttributeInt(
                VsdxConst.V, ShareConst.IntDefault);
		}

		public void LoadFontScale()
		{
			LoadValue(m_Char.FontScale);
		}

		public void LoadLocale()
		{
			LoadValue(m_Char.Locale);
		}

		public void LoadSize()
		{
			LoadValue(m_Char.Size);
		}

		public void LoadDblUnderline()
		{
			LoadValue(m_Char.DblUnderline);
		}

		public void LoadOverline()
		{
			LoadValue(m_Char.Overline);
		}

		public void LoadStrikethru()
		{
			LoadValue(m_Char.Strikethru);
		}

        public void LoadHighlight()
		{
            LoadValue(m_Char.Highlight);
		}

		public void LoadPerpendicular()
		{
			LoadValue(m_Char.Perpendicular);
		}

		public void LoadDoubleStrikethrough()
		{
			LoadValue(m_Char.DoubleStrikethrough);
		}

		public void LoadRTLText()
		{
			LoadValue(m_Char.RTLText);
		}

		public void LoadUseVertical()
		{
			LoadValue(m_Char.UseVertical);
		}

		public void LoadLetterspace()
		{
			LoadValue(m_Char.Letterspace);
		}

		public void LoadColorTrans()
		{
			LoadValue(m_Char.ColorTrans);
		}

		public void LoadAsianFont()
		{
            LoadValue(m_Char.AsianFont.Ufe);
            StrValue strFont = new StrValue(string.Empty);
            LoadValue(strFont);
            if (VsdxUtils.IsInt(strFont.Value))
            {
                m_Char.AsianFont.Value = int.Parse(strFont.Value);
            }
            else
            {
                Font font = null;
                if (strFont.Value.Length > 0)
                {
                    font = m_diagram.Fonts.GetFontByName(strFont.Value);
                }
                m_Char.AsianFont.Value = font != null ? font.ID : m_Char.AsianFont.Value;
            }
            m_Char.AsianFontName = strFont;
		}

		public void LoadComplexScriptFont()
		{
            LoadValue(m_Char.ComplexScriptFont.Ufe);
            StrValue strFont = new StrValue(string.Empty);
            LoadValue(strFont);
            if (VsdxUtils.IsInt(strFont.Value))
            {
                m_Char.ComplexScriptFont.Value = int.Parse(strFont.Value);
            }
            else
            {
                Font font = null;
                if (strFont.Value.Length > 0)
                {
                    font = m_diagram.Fonts.GetFontByName(strFont.Value);
                }
                m_Char.ComplexScriptFont.Value = font != null ? font.ID : m_Char.ComplexScriptFont.Value;
            }
            m_Char.ComplexScriptFontName = strFont;
		}

		public void LoadLocalizeFont()
		{
			LoadValue(m_Char.LocalizeFont.Ufe);
            m_Char.LocalizeFont.Value = (LocalizeFontValue)XmlHelperR.ReadAttributeInt(
                VsdxConst.V, ShareConst.IntDefault);
		}

		public void LoadComplexScriptSize()
		{
			LoadValue(m_Char.ComplexScriptSize);
		}

		public void LoadLangID()
		{
            LoadValue(m_Char.LangID.Ufe);
            string cultureName = XmlHelperR.ReadAttribute(
                VsdxConst.V, string.Empty);
            m_Char.LangID.Value = VsdxUtils.CultureNameToLangID(cultureName);
            if (m_Char.LangID.IsDefault)
            {
                LoadValue(m_Char.Lang.Ufe);
                m_Char.Lang.Value = cultureName;
            }
		}
		#endregion

        

        #endregion


    }
}
