namespace Aspose.Diagram
{
	/// <summary>
    /// Mapper for StyleSheetCollection class (Vsdx).
	/// </summary>
    internal class StyleSheetsMapperVsdx : VsdxMapper
	{

		#region Private fields
        private StyleSheetCollection m_styleSheets;
        private Diagram m_diagram;
		#endregion

		#region Public Constructors 
        public StyleSheetsMapperVsdx(Diagram diagram,StyleSheetCollection styleSheets, VsdxXmlHelper xmlHelper)
            : base(styleSheets.Node, xmlHelper)
		{
            m_diagram = diagram;
            m_styleSheets = styleSheets;

		}
		#endregion

		#region Protected methods
        protected override void ReadChildElements()
        {
            NullableString element = new NullableString();
            element.Value = "";
            while (m_vsdxXmlHelperR.ReadElement(element, Node.NodeName))//some element exist 
            {
                if (element.Value == StyleSheetConst.StyleSheet)
                {
                    LoadStyleSheet();
                }
            }
            m_styleSheets.SetStyleSheetFromID();
        }
        

	    #endregion

        public void LoadStyleSheet()
        {
            StyleSheet styleSheet = new StyleSheet(m_styleSheets.Node);
            new StyleSheetMapperVsdx(m_diagram,styleSheet, XmlHelperR).Load();
            m_styleSheets.Add(styleSheet);
        }

	}
}
