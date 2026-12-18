namespace Aspose.Diagram
{

	/// <summary>
	/// Mapper for Tab class (XML).
	/// </summary>
    internal class TabsMapperVsdx : VsdxMapperSection
	{

		#region Private fields
        private TabsCollection m_tabs;
		#endregion

		#region Public Constructors 
        public TabsMapperVsdx(Node parentNode, TabsCollection tabs, VsdxXmlHelper xmlHelper)
            : base(parentNode, xmlHelper)
		{
            m_tabs = tabs;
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
                        NewTabs();
                        break;
                }
            }
        }
		

		#endregion

		#region Private methods

        #region Load
        public void NewTabs()
		{
            TabCollection tabs = new TabCollection(Node);
            tabs.IX = XmlHelperR.ReadAttributeInt(DGConst.IX, ShareConst.IntDefault);
            new TabMapperVsdx(tabs, XmlHelperR).Load();
            m_tabs.Add(tabs);
		}

        #endregion

       
        #endregion

    }
}
