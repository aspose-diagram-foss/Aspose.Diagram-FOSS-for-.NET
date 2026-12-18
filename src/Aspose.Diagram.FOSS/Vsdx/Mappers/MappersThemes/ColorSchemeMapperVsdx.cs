using Aspose.Diagram.Themes;
namespace Aspose.Diagram
{
    /// <summary>
    /// Mapper for ClrScheme class (Vsdx).
    /// </summary>
    internal class ColorSchemeMapperVsdx : VsdxMapper
    {
        #region Private fields
        private ColorScheme m_ClrScheme;
        #endregion

        #region Public Constructors
        public ColorSchemeMapperVsdx(ColorScheme clrScheme, VsdxXmlHelper xmlHelper)
            : base(clrScheme.Node, xmlHelper)
        {
            m_ClrScheme = clrScheme;
        }
        #endregion

        #region Protected methods

        protected override void ReadAttributes()
        {
            m_ClrScheme.Name = XmlHelperR.ReadAttribute(VsdxConst.Themes.Name, m_ClrScheme.Name);
        }

        protected override void ReadChildElements()
        {
            NullableString element = new NullableString();
            element.Value = "";
            while (m_vsdxXmlHelperR.ReadElement(element, Node.NodeName))//some element exist 
            {
                if (element.Value == VsdxConst.Themes.SchemeID)
                {
                    LoadSchemeId();
                }
                else if (element.Value == VsdxConst.Themes.Dk1)
                {
                    LoadDk1();
                }
                else if (element.Value == VsdxConst.Themes.Lt1)
                {
                    LoadLt1();
                }
                else if (element.Value == VsdxConst.Themes.Dk2)
                {
                    LoadDk2();
                }
                else if (element.Value == VsdxConst.Themes.Lt2)
                {
                    LoadLt2();
                }
                else if (element.Value == VsdxConst.Themes.Accent1)
                {
                    LoadAccent1();
                }
                else if (element.Value == VsdxConst.Themes.Accent2)
                {
                    LoadAccent2();
                }
                else if (element.Value == VsdxConst.Themes.Accent3)
                {
                    LoadAccent3();
                }
                else if (element.Value == VsdxConst.Themes.Accent4)
                {
                    LoadAccent4();
                }
                else if (element.Value == VsdxConst.Themes.Accent5)
                {
                    LoadAccent5();
                }
                else if (element.Value == VsdxConst.Themes.Accent6)
                {
                    LoadAccent6();
                }
                else if (element.Value == VsdxConst.Themes.Hlink)
                {
                    LoadHlink();
                }
                else if (element.Value == VsdxConst.Themes.FolHlink)
                {
                    LoadFolHlink();
                }
                else if (element.Value == VsdxConst.Themes.Bkgnd)
                {
                    LoadBkgnd();
                }
                else if (element.Value == VsdxConst.Themes.VariationClrSchemeLst)
                {
                    LoadVariationClrSchemeLst();
                }
            }
        }

        

        #endregion

        #region Load

        public void LoadSchemeId()
        {
            m_ClrScheme.SchemeID = XmlHelperR.ReadAttributeInt(VsdxConst.Themes.SchemeEnum, ShareConst.IntDefault);
            string guid = XmlHelperR.ReadAttribute(VsdxConst.Themes.SchemeGuid, ShareConst.Empty);
            m_ClrScheme.SchemeGUID = new System.Guid(guid);
        }

        public void LoadVariationClrSchemeLst()
        {
            new VariationClrSchemeMapperVsdx(m_ClrScheme.VariationColorSchemeLst, XmlHelperR).Load();
        }

        public void LoadDk1()
        {
            m_ClrScheme.Dk1 = XmlHelperR.LoadSRGBColor();
        }
        public void LoadLt1()
        {
            m_ClrScheme.Lt1 = XmlHelperR.LoadSRGBColor();
        }
        public void LoadDk2()
        {
            m_ClrScheme.Dk2 = XmlHelperR.LoadSRGBColor();
        }
        public void LoadLt2()
        {
            m_ClrScheme.Lt2 = XmlHelperR.LoadSRGBColor();
        }
        public void LoadAccent1()
        {
            m_ClrScheme.Accent1 = XmlHelperR.LoadSRGBColor();
        }
        public void LoadAccent2()
        {
            m_ClrScheme.Accent2 = XmlHelperR.LoadSRGBColor();
        }
        public void LoadAccent3()
        {
            m_ClrScheme.Accent3 = XmlHelperR.LoadSRGBColor();
        }
        public void LoadAccent4()
        {
            m_ClrScheme.Accent4 = XmlHelperR.LoadSRGBColor();
        }
        public void LoadAccent5()
        {
            m_ClrScheme.Accent5 = XmlHelperR.LoadSRGBColor();
        }
        public void LoadAccent6()
        {
            m_ClrScheme.Accent6 = XmlHelperR.LoadSRGBColor();
        }
        public void LoadHlink()
        {
            m_ClrScheme.Hlink = XmlHelperR.LoadSRGBColor();
        }
        public void LoadFolHlink()
        {
            m_ClrScheme.FolHlink = XmlHelperR.LoadSRGBColor();
        }
        public void LoadBkgnd()
        {
            m_ClrScheme.Bkgnd = XmlHelperR.LoadSRGBColor();
        }
        #endregion Load
    }
}