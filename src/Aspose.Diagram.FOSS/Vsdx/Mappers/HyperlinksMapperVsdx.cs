namespace Aspose.Diagram
{

    /// <summary>
    /// Mapper for Hyperlink class (Vsdx).
    /// </summary>
    internal class HyperlinksMapperVsdx : VsdxMapperSection
    {

        #region Private fields
        private HyperlinkCollection m_Hyperlinks;
        private Hyperlink m_Hyperlink;
        #endregion

        #region Public Constructors
        public HyperlinksMapperVsdx(Node parentNode, HyperlinkCollection hyperlinks, VsdxXmlHelper xmlHelper)
            : base(parentNode, xmlHelper)
        {
            m_Hyperlinks = hyperlinks;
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
                        NewHyperlink();
                        break;
                    case DGConst.HyperlinkConst.Description:
                        LoadDescription();
                        break;
                    case DGConst.HyperlinkConst.Address:
                        LoadAddress();
                        break;
                    case DGConst.HyperlinkConst.SubAddress:
                        LoadSubAddress();
                        break;
                    case DGConst.HyperlinkConst.ExtraInfo:
                        LoadExtraInfo();
                        break;
                    case DGConst.HyperlinkConst.Frame:
                        LoadFrame();
                        break;
                    case DGConst.HyperlinkConst.NewWindow:
                        LoadNewWindow();
                        break;
                    case DGConst.HyperlinkConst.Default:
                        LoadDefault();
                        break;
                    case DGConst.HyperlinkConst.Invisible:
                        LoadInvisible();
                        break;
                    case DGConst.HyperlinkConst.SortKey:
                        LoadSortKey();
                        break;
                }

            }
        }
        


        #endregion

        #region Private methods

        #region Load


        public void NewHyperlink()
        {
            

            m_Hyperlink = new Hyperlink(this.Node);
            m_Hyperlink.Name = XmlHelperR.ReadAttribute(VsdxConst.N, m_Hyperlink.Name);
            m_Hyperlink.Del = XmlHelperR.ReadAttributeBool(DGConst.Del, m_Hyperlink.Del);
            m_Hyperlinks.Add(m_Hyperlink);
   
        }

        public void LoadDescription()
        {
            LoadValue(m_Hyperlink.Description);
        }

        public void LoadAddress()
        {
            LoadValue(m_Hyperlink.Address);
        }

        public void LoadSubAddress()
        {
            LoadValue(m_Hyperlink.SubAddress);
        }

        public void LoadExtraInfo()
        {
            LoadValue(m_Hyperlink.ExtraInfo);
        }

        public void LoadFrame()
        {
            LoadValue(m_Hyperlink.Frame);
        }

        public void LoadNewWindow()
        {
            LoadValue(m_Hyperlink.NewWindow);
        }

        public void LoadDefault()
        {
            LoadValue(m_Hyperlink.Default);
        }

        public void LoadInvisible()
        {
            LoadValue(m_Hyperlink.Invisible);
        }

        public void LoadSortKey()
        {
            LoadValue(m_Hyperlink.SortKey);
        }
        #endregion

        
        #endregion

    }
}
