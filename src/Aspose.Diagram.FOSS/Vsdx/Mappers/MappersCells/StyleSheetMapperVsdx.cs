namespace Aspose.Diagram
{
	/// <summary>
    /// Mapper for StyleSheet class (Vsdx).
	/// </summary>
    internal class StyleSheetMapperVsdx : VsdxMapperDiagram
	{

		#region Private fields
        
        private StyleSheet m_StyleSheet;
        private Diagram m_diagram;

		#endregion

		#region Public Constructors 
        public StyleSheetMapperVsdx(Diagram diagram,StyleSheet styleSheet, VsdxXmlHelper xmlHelper)
            : base(styleSheet.Node, xmlHelper)
		{
            m_diagram = diagram;
            m_StyleSheet = styleSheet;
		}
		#endregion

		#region Protected methods
        protected override void ReadChildElements()
        {
            StylePropMapperVsdx stylePropv = new StylePropMapperVsdx(m_StyleSheet.StyleProp, m_vsdxXmlHelperR);
            LineMapperVsdx linev = new LineMapperVsdx(m_StyleSheet.Line, m_vsdxXmlHelperR);
            FillMapperVsdx fillv = new FillMapperVsdx(m_StyleSheet.Fill, XmlHelperR);

            GradientLineMapperVsdx gradientLinev = new GradientLineMapperVsdx(m_StyleSheet.Line, XmlHelperR);
            GradientFillMapperVsdx gradientFillv = new GradientFillMapperVsdx(m_StyleSheet.Fill, XmlHelperR);
            GroupMapperVsdx groupv = new GroupMapperVsdx(m_StyleSheet.Group, XmlHelperR);
            EventMapperVsdx eventv = new EventMapperVsdx(m_StyleSheet.Event, XmlHelperR);
            HelpMapperVsdx helpv = new HelpMapperVsdx(m_StyleSheet.Help, XmlHelperR);
            LayoutMapperVsdx layoutv = new LayoutMapperVsdx(m_StyleSheet.Layout, XmlHelperR);
            TextBlockMapperVsdx textblockv = new TextBlockMapperVsdx(m_StyleSheet.TextBlock, XmlHelperR);
            ThemePropsMapperVsdx themev = new ThemePropsMapperVsdx(m_StyleSheet.ThemeProps, XmlHelperR);
            MiscMapperVsdx miscv = new MiscMapperVsdx(m_StyleSheet.Misc, XmlHelperR);

            ImageMapperVsdx imagev = new ImageMapperVsdx(m_StyleSheet.Image, XmlHelperR);
            ProtectionMapperVsdx protectionv = new ProtectionMapperVsdx(m_StyleSheet.Protection, XmlHelperR);
            RulerGridMapperVsdx rulerv = new RulerGridMapperVsdx(m_StyleSheet.RulerGrid, XmlHelperR);
            PageLayoutMapperVsdx pagelayoutv = new PageLayoutMapperVsdx(m_StyleSheet.PageLayout, XmlHelperR);

            PrintPropsMapperVsdx printv = new PrintPropsMapperVsdx(m_StyleSheet.PrintProps, XmlHelperR);

            NullableString element = new NullableString();
            element.Value = "";
            while (m_vsdxXmlHelperR.ReadCellElement(element, Node.NodeName))//some element exist 
            {
                stylePropv.LoadChildElements(element.Value);
                linev.LoadChildElements(element.Value);
                fillv.LoadChildElements(element.Value);
                gradientLinev.LoadChildElements(element.Value);
                gradientFillv.LoadChildElements(element.Value);
                groupv.LoadChildElements(element.Value);
                eventv.LoadChildElements(element.Value);
                helpv.LoadChildElements(element.Value);
                layoutv.LoadChildElements(element.Value);
                textblockv.LoadChildElements(element.Value);
                themev.LoadChildElements(element.Value);
                miscv.LoadChildElements(element.Value);
                imagev.LoadChildElements(element.Value);
                protectionv.LoadChildElements(element.Value);
                rulerv.LoadChildElements(element.Value);
                pagelayoutv.LoadChildElements(element.Value);
                printv.LoadChildElements(element.Value);
                switch (element.Value)
                {
                    case DGConst.CharConst.CharVsdx:
                        LoadChars();
                        break;
                    case DGConst.ParaConst.ParaVsdx:
                        LoadParas();
                        break;
                    case DGConst.TabsConst.Tabs:
                        LoadTabs();
                        break;
                }

            }
        }

        
        protected override void ReadAttributes()
        {
            m_StyleSheet.ID = XmlHelperR.ReadAttributeInt(StyleSheetConst.ID, m_StyleSheet.ID);
            m_StyleSheet.Name = XmlHelperR.ReadAttribute(StyleSheetConst.Name, m_StyleSheet.Name);
            m_StyleSheet.NameU = XmlHelperR.ReadAttribute(StyleSheetConst.NameU, m_StyleSheet.NameU);
            m_StyleSheet.FillStyle_ = XmlHelperR.ReadAttributeInt(StyleSheetConst.FillStyle, m_StyleSheet.FillStyle_);
            m_StyleSheet.LineStyle_ = XmlHelperR.ReadAttributeInt(StyleSheetConst.LineStyle, m_StyleSheet.LineStyle_);
            m_StyleSheet.TextStyle_ = XmlHelperR.ReadAttributeInt(StyleSheetConst.TextStyle, m_StyleSheet.TextStyle_);  
        }

        

	    #endregion

        #region Private methods

        #region Load


        public void LoadChars()
        {
            new CharsMapperVsdx(m_StyleSheet.Node,m_diagram, m_StyleSheet.Chars, m_vsdxXmlHelperR).Load();
        }

        public void LoadParas()
        {
            new ParasMapperVsdx(m_StyleSheet.Node, m_StyleSheet.Paras,m_diagram, m_vsdxXmlHelperR).Load();
        }

        public void LoadTabs()
        {
            new TabsMapperVsdx(m_StyleSheet.Node, m_StyleSheet.TabsCollection, m_vsdxXmlHelperR).Load();
        }

        #endregion Load


        #endregion
	}
}
