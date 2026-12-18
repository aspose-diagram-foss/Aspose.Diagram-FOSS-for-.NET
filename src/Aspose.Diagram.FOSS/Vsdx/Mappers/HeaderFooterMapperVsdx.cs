namespace Aspose.Diagram
{
    /// <summary>
    /// Mapper for HeaderFooter class (vsdx).
    /// </summary>
    internal class HeaderFooterMapperVsdx : VsdxMapper
    {

        #region Private fields
        private HeaderFooter m_HeaderFooter;
        #endregion

        #region Public Constructors
        public HeaderFooterMapperVsdx(HeaderFooter headerFooter, VsdxXmlHelper xmlHelper)
            : base(headerFooter.Node, xmlHelper)
        {
            m_HeaderFooter = headerFooter;
        }
        #endregion

        #region Protected methods
        protected override void ReadChildElements()
        {
            NullableString element = new NullableString();
            element.Value = "";
            while (m_vsdxXmlHelperR.ReadElement(element, Node.NodeName))//some element exist 
            {
                switch (element.Value)
                {
                    case HeaderFooterConst.HeaderMargin:
                        LoadHeaderMargin();
                        break;
                    case HeaderFooterConst.FooterMargin:
                        LoadFooterMargin();
                        break;
                    case HeaderFooterConst.HeaderLeft:
                        LoadHeaderLeft();
                        break;
                    case HeaderFooterConst.HeaderCenter:
                        LoadHeaderCenter();
                        break;
                    case HeaderFooterConst.HeaderRight:
                        LoadHeaderRight();
                        break;
                    case HeaderFooterConst.FooterLeft:
                        LoadFooterLeft();
                        break;
                    case HeaderFooterConst.FooterCenter:
                        LoadFooterCenter();
                        break;
                    case HeaderFooterConst.FooterRight:
                        LoadFooterRight();
                        break;
                    case HeaderFooterConst.HeaderFooterFont:
                        LoadHeaderFooterFont();
                        break;
                }

            }
        }
        

        protected override void ReadAttributes()
        {
            m_HeaderFooter.HeaderFooterColor = MiscUtils.ColorFromString(XmlHelperR.ReadAttribute(HeaderFooterConst.HeaderFooterColor, ShareConst.ColorRGB));
        }

        #endregion

        #region Private methods

        #region Load
        public void LoadHeaderMargin()
        {
            m_HeaderFooter.HeaderMargin.Unit = MiscUtils.MeasureFromString(XmlHelperR.ReadAttribute(HeaderFooterConst.Unit, MiscUtils.StringFromMeasure(m_HeaderFooter.HeaderMargin.Unit)));
            m_HeaderFooter.HeaderMargin.Value = XmlHelperR.ReadDoubleValue();
        }
        public void LoadFooterMargin()
        {
            m_HeaderFooter.FooterMargin.Unit = MiscUtils.MeasureFromString(XmlHelperR.ReadAttribute(HeaderFooterConst.Unit, MiscUtils.StringFromMeasure(m_HeaderFooter.FooterMargin.Unit)));
            m_HeaderFooter.FooterMargin.Value = XmlHelperR.ReadDoubleValue();
        }
        public void LoadHeaderLeft()
        {
            m_HeaderFooter.HeaderLeft = XmlHelperR.ReadTextValue();
        }
        public void LoadHeaderCenter()
        {
            m_HeaderFooter.HeaderCenter = XmlHelperR.ReadTextValue();
        }
        public void LoadHeaderRight()
        {
            m_HeaderFooter.HeaderRight = XmlHelperR.ReadTextValue();
        }
        public void LoadFooterLeft()
        {
            m_HeaderFooter.FooterLeft = XmlHelperR.ReadTextValue();
        }
        public void LoadFooterCenter()
        {
            m_HeaderFooter.FooterCenter = XmlHelperR.ReadTextValue();
        }
        public void LoadFooterRight()
        {
            m_HeaderFooter.FooterRight = XmlHelperR.ReadTextValue();
        }
        public void LoadHeaderFooterFont()
        {
            HeaderFooterFont hff = m_HeaderFooter.HeaderFooterFont;
            hff.Height = XmlHelperR.ReadAttributeInt(HeaderFooterConst.Height, hff.Height);
            hff.Width = XmlHelperR.ReadAttributeInt(HeaderFooterConst.Width, hff.Width);
            hff.Escapement = XmlHelperR.ReadAttributeInt(HeaderFooterConst.Escapement, hff.Escapement);
            hff.Orientation = XmlHelperR.ReadAttributeInt(HeaderFooterConst.Orientation, hff.Orientation);
            hff.Weight = XmlHelperR.ReadAttributeInt(HeaderFooterConst.Weight, hff.Weight);
            hff.Italic = XmlHelperR.ReadAttributeBool(HeaderFooterConst.Italic, hff.Italic);
            hff.Underline = XmlHelperR.ReadAttributeBool(HeaderFooterConst.Underline, hff.Underline);
            hff.StrikeOut = XmlHelperR.ReadAttributeBool(HeaderFooterConst.StrikeOut, hff.StrikeOut);
            hff.CharSet = XmlHelperR.ReadAttributeInt(HeaderFooterConst.CharSet, hff.CharSet);
            hff.OutPrecision = XmlHelperR.ReadAttributeInt(HeaderFooterConst.OutPrecision, hff.OutPrecision);
            hff.ClipPrecision = XmlHelperR.ReadAttributeInt(HeaderFooterConst.ClipPrecision, hff.ClipPrecision);
            hff.Quality = XmlHelperR.ReadAttributeInt(HeaderFooterConst.Quality, hff.Quality);
            hff.PitchAndFamily = XmlHelperR.ReadAttributeInt(HeaderFooterConst.PitchAndFamily, hff.PitchAndFamily);
            hff.FaceName = XmlHelperR.ReadAttribute(HeaderFooterConst.FaceName, hff.FaceName);

        }
        #endregion


        #endregion
    }
}
