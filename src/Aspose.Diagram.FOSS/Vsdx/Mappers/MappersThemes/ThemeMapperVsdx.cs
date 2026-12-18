using Aspose.Diagram.Themes;
using System;
using System.Xml;
namespace Aspose.Diagram
{
    /// <summary>
    /// Mapper for Theme class (Vsdx).
    /// </summary>
    internal class ThemeMapperVsdx : VsdxMapper
    {
        #region Private fields
        private Theme m_Theme;
        #endregion

        #region Public Constructors
        public ThemeMapperVsdx(Theme theme, VsdxXmlHelper xmlHelper)
            : base(theme.Node, xmlHelper)
        {
            m_Theme = theme;
        }
        #endregion

        #region Protected methods
        protected override void ReadChildElements()
        {
            NullableString element = new NullableString();
            element.Value = "";
            while (m_vsdxXmlHelperR.ReadElement(element, Node.NodeName))//some element exist 
            {
                if (element.Value == VsdxConst.Themes.Theme)
                {
                    m_Theme.Name = XmlHelperR.ReadAttribute(VsdxConst.Themes.Name, m_Theme.Name);
                }
                else if (element.Value == VsdxConst.Themes.ThemeScheme)
                {
                    LoadSchemeId();
                }
                else if (element.Value == VsdxConst.Themes.ClrScheme)
                {
                    LoadClrScheme();
                }
                else if (element.Value == VsdxConst.Themes.FontScheme)
                {
                    LoadFontScheme();
                }
                else if (element.Value == VsdxConst.Themes.EffectScheme)
                {
                    LoadEffectScheme();
                }
                else if (element.Value == VsdxConst.Themes.EffectSchemeEx)
                {
                    LoadEffectSchemeId();
                }
                else if (element.Value == VsdxConst.Themes.ConnectorScheme)
                {
                    LoadConnectorScheme();
                }
                else if (element.Value == VsdxConst.Themes.ConnectorSchemeEx)
                {
                    LoadConnectorSchemeId();
                }
                else if (element.Value == VsdxConst.Themes.VariationStyleSchemeLst)
                {
                    LoadVariationStyleSchemeLst();
                }
                else if (element.Value == VsdxConst.Themes.FillStyles)
                {
                    LoadFillStyles();
                }
                else if (element.Value == VsdxConst.Themes.FontStylesGroup)
                {
                    LoadFontStylesGroup();
                }
                else if (element.Value == VsdxConst.Themes.LineStyles)
                {
                    LoadLineStyles();
                }
            }
        }
        #endregion

        #region Load

        
        public void LoadSchemeId()
        {
            if (XmlHelperR.ReadElement(VsdxConst.Themes.SchemeID))
            {
                m_Theme.SchemeID = XmlHelperR.ReadAttributeInt(VsdxConst.Themes.SchemeEnum, ShareConst.IntDefault);
                m_Theme.SchemeGUID = XmlHelperR.ReadAttributeGuid(VsdxConst.Themes.SchemeGuid, Guid.Empty);
            }
        }
        public void LoadEffectSchemeId()
        {
            if (XmlHelperR.ReadElement(VsdxConst.Themes.SchemeID))
            {
                m_Theme.EffectScheme.SchemeID = XmlHelperR.ReadAttributeInt(VsdxConst.Themes.SchemeEnum, ShareConst.IntDefault);
                m_Theme.EffectScheme.SchemeGUID = XmlHelperR.ReadAttributeGuid(VsdxConst.Themes.SchemeGuid, Guid.Empty);
            }
        }
        public void LoadConnectorSchemeId()
        {
            if (XmlHelperR.ReadElement(VsdxConst.Themes.SchemeID))
            {
                m_Theme.ConnectorScheme.SchemeID = XmlHelperR.ReadAttributeInt(VsdxConst.Themes.SchemeEnum, ShareConst.IntDefault);
                m_Theme.ConnectorScheme.SchemeGUID = XmlHelperR.ReadAttributeGuid(VsdxConst.Themes.SchemeGuid, Guid.Empty);
            }
        }
        public void LoadClrScheme()
        {
            new ColorSchemeMapperVsdx(m_Theme.ColorScheme, XmlHelperR).Load();
        }

        public void LoadFontScheme()
        {
            new FontSchemeMapperVsdx(m_Theme.FontScheme, XmlHelperR).Load();
        }
        public void LoadEffectScheme()
        {
            new EffectSchemeMapperVsdx(m_Theme.EffectScheme, XmlHelperR).Load();
        }

        public void LoadConnectorScheme()
        {
            new ConnectorSchemeMapperVsdx(m_Theme.ConnectorScheme, XmlHelperR).Load();
        }

        public void LoadVariationStyleSchemeLst()
        {
            new VariationStyleSchemeLstMapperVsdx(m_Theme.VariationStyleSchemes, XmlHelperR).Load();
        }

        public void LoadFillStyles()
        {
            new FillStylesMapperVsdx(m_Theme.FillStyles, XmlHelperR).Load();
        }

        public void LoadFontStylesGroup()
        {
            new FontStylesGroupMapperVsdx(m_Theme.FontStylesGroup, XmlHelperR).Load();
        }

        public void LoadLineStyles()
        {
            new LineStylesMapperVsdx(m_Theme.LineStyles, XmlHelperR).Load();
        }

        #endregion Load 
    }
}
