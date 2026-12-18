namespace Aspose.Diagram
{
	/// <summary>
    /// Mapper for PageSheetMapperVsdx class (Vsdx).
	/// </summary>
    internal class PageSheetMapperVsdx : VsdxMapperDiagram
	{

		#region Private fields
        private Diagram m_Diagram;
        private PageSheet m_PageSheet;
		#endregion

		#region Public Constructors 
        public PageSheetMapperVsdx(Diagram diagram,PageSheet pageSheet, VsdxXmlHelper xmlHelper)
            : base(pageSheet.Node, xmlHelper)
        {
            m_PageSheet = pageSheet;
            m_Diagram = diagram;
		}
		#endregion

		#region Protected methods
        protected override void ReadChildElements()
        {
            PagePropsMapperVsdx pagePropv = new PagePropsMapperVsdx(m_PageSheet.PageProps, XmlHelperR);
            PageLayoutMapperVsdx pageLayoutv = new PageLayoutMapperVsdx(m_PageSheet.PageLayout, XmlHelperR);
            PrintPropsMapperVsdx printv = new PrintPropsMapperVsdx(m_PageSheet.PrintProps, XmlHelperR);
            ThemePropsMapperVsdx themev = new ThemePropsMapperVsdx(m_PageSheet.ThemeProps, XmlHelperR);
            RulerGridMapperVsdx rulerv = new RulerGridMapperVsdx(m_PageSheet.RulerGrid, XmlHelperR);
            NullableString element = new NullableString();
            element.Value = "";
            while (m_vsdxXmlHelperR.ReadCellElement(element, Node.NodeName))//some element exist 
            {
                pagePropv.LoadChildElements(element.Value);
                pageLayoutv.LoadChildElements(element.Value);
                printv.LoadChildElements(element.Value);
                themev.LoadChildElements(element.Value);
                rulerv.LoadChildElements(element.Value);
                switch (element.Value)
                {
                    case DGConst.UserConst.User:
                        LoadUsers();
                        break;
                    case DGConst.LayerConst.Layer:
                        LoadLayers();
                        break;
                    case DGConst.PropConst.Property:
                        LoadProps();
                        break;
                    case DGConst.SmartTagDefConst.SmartTagDef:
                        LoadSmartTagDefs();
                        break;
                }
        
            }
        }


        

        protected override void ReadAttributes()
        {
            m_PageSheet.UniqueID = XmlHelperR.ReadAttributeGuid(PageSheetConst.UniqueID, m_PageSheet.UniqueID);
            int FillStyleID = XmlHelperR.ReadAttributeInt(PageSheetConst.FillStyle, ShareConst.IntDefault_);
            int LineStyleID = XmlHelperR.ReadAttributeInt(PageSheetConst.LineStyle, ShareConst.IntDefault_);
            int TextStyleID = XmlHelperR.ReadAttributeInt(PageSheetConst.TextStyle, ShareConst.IntDefault_);

            m_PageSheet.FillStyle = m_Diagram.StyleSheets.GetStyleSheet(FillStyleID);
            m_PageSheet.LineStyle = m_Diagram.StyleSheets.GetStyleSheet(LineStyleID);
            m_PageSheet.TextStyle = m_Diagram.StyleSheets.GetStyleSheet(TextStyleID);
        }

        

		#endregion

        #region Private methods

        #region Load
                    
        public void LoadUsers()
        {
            new UsersMapperVsdx(this.Node, m_PageSheet.Users, XmlHelperR).Load();
        }
        public void LoadSmartTagDefs()
        {
            new SmartTagDefsMapperVsdx(this.Node, m_PageSheet.SmartTagDefs, XmlHelperR).Load();
        }

        public void LoadProps()
        {
            new PropsMapperVsdx(this.Node, m_PageSheet.Props, XmlHelperR).Load();
        }

        public void LoadLayers()
        {
            new LayersMapperVsdx(this.Node, m_PageSheet.Layers, XmlHelperR).Load();
        }

        
        #endregion

        #endregion

	}
}
