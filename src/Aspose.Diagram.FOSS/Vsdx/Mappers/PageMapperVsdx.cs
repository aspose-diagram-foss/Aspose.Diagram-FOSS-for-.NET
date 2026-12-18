namespace Aspose.Diagram
{
	/// <summary>
	/// Mapper for Page object.
	/// </summary>
    internal class PageMapperVsdx : VsdxMapper
	{
		#region Private fields
        private Page m_Page;

	    private Diagram m_diagram;
		#endregion

		#region Public Constructors 
        public PageMapperVsdx(Diagram diagram, Page page, VsdxXmlHelper xmlHelper)
            : base(page.Node, xmlHelper)
        {
            m_diagram = diagram;
            m_Page = page;

		}
		#endregion

		#region Protected methods
        protected override void ReadChildElements()
        {
            NullableString element = new NullableString();
            element.Value = "";
            while (m_vsdxXmlHelperR.ReadElement(element, Node.NodeName))//some element exist 
            {
                if (element.Value == PageSheetConst.PageSheet)
                {
                    LoadPageSheet();
                }
                else if (element.Value == VsdxConst.Rel)
                {
                    LoadRelId();
                }

            }
        }
        

        protected override void ReadAttributes()
        {
            m_Page.ID = XmlHelperR.ReadAttributeInt(PageConst.ID, m_Page.ID);
            m_Page.Name = XmlHelperR.ReadAttribute(PageConst.Name, m_Page.Name);
            m_Page.NameU = XmlHelperR.ReadAttribute(PageConst.NameU, m_Page.NameU);
            m_Page.Background = XmlHelperR.ReadAttributeBool(PageConst.Background, m_Page.Background);
            m_Page.BackPageID = XmlHelperR.ReadAttributeInt(PageConst.BackPage, ShareConst.IntDefault_);  
            m_Page.ViewScale = XmlHelperR.ReadAttributeDouble(PageConst.ViewScale, m_Page.ViewScale);
            m_Page.ViewCenterX = XmlHelperR.ReadAttributeDouble(PageConst.ViewCenterX, m_Page.ViewCenterX);
            m_Page.ViewCenterY = XmlHelperR.ReadAttributeDouble(PageConst.ViewCenterY, m_Page.ViewCenterY);
            m_Page.ReviewerID = XmlHelperR.ReadAttributeInt(PageConst.ReviewerID, m_Page.ReviewerID);

            
        }

        

		#endregion

		#region Private methods

        #region Load

        public void LoadPageSheet()
        {
            new PageSheetMapperVsdx(m_diagram, m_Page.PageSheet, XmlHelperR).Load();
            m_Page.Theme = m_diagram.Themes.GetThemeByThemeProps(
                m_Page.PageSheet.ThemeProps);
        }


        public void LoadRelId()
        {
            m_Page.RelId = XmlHelperR.ReadAttribute(VsdxConst.RelId, string.Empty);
        }

        #endregion Load


        
        #endregion



    }
}
