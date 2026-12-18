namespace Aspose.Diagram
{
	/// <summary>
    /// Mapper for DocumentProperties class (Vsdx).
	/// </summary>
    internal class DocumentPropertiesMapperVsdx : VsdxMapper
	{

		#region Private fields

        private DocumentProperties m_dp;
		#endregion

		#region Public Constructors 
        public DocumentPropertiesMapperVsdx(DocumentProperties dp, VsdxXmlHelper xmlHelper)
            : base(dp.Node, xmlHelper)
		{
            m_dp = dp;
		}
		#endregion

		#region Protected methods

        

	    #endregion

        public override void Load()
        {
            try
            {
                NullableString element = new NullableString();
                element.Value = "";

                if (XmlHelperR.ReadElement(element) == false ||
                    !(element.Value == VsdxConst.DocProperties || element.Value == VsdxConst.DocCoreProperties))
                    Except.DiagramException(Resource.GetString("noexpelem", VsdxConst.DocProperties));
                while (m_vsdxXmlHelperR.ReadElement(element, Node.NodeName))
                {
                    switch (element.Value)
                    {
                        case DocPropConst.Vsdx.Title:
                            LoadTitle();
                            break;
                        case DocPropConst.Vsdx.Subject:
                            LoadSubject();
                            break;
                        case DocPropConst.Vsdx.Creator:
                            LoadCreator();
                            break;
                        case DocPropConst.Vsdx.Keywords:
                            LoadKeywords();
                            break;
                        case DocPropConst.Vsdx.TimePrinted:
                            LoadTimePrinted();
                            break;
                        case DocPropConst.Vsdx.TimeCreated:
                            LoadTimeCreated();
                            break;
                        case DocPropConst.Vsdx.TimeSaved:
                            LoadTimeSaved();
                            break;
                        case DocPropConst.Vsdx.Category:
                            LoadCategory();
                            break;
                        case DocPropConst.Vsdx.Language:
                            LoadLanguage();
                            break;
                        case DocPropConst.Vsdx.Desc:
                            LoadDesc();
                            break;
                        case DocPropConst.Template:
                            LoadTemplate();
                            break;
                        case DocPropConst.Manager:
                            LoadManager();
                            break;
                        case DocPropConst.Company:
                            LoadCompany();
                            break;
                        case DocPropConst.HyperlinkBase:
                            LoadHyperlinkBase();
                            break;
                    }
                }
            }
            finally
            {
                XmlHelperR.Dispose();
            }
        }

		#region Private methods

        #region Load

        public void LoadTitle()
        {
            m_dp.Title = XmlHelperR.ReadTextValue();
        }
        public void LoadSubject()
        {
            m_dp.Subject = XmlHelperR.ReadTextValue();
        }
        public void LoadCreator()
        {
            m_dp.Creator = XmlHelperR.ReadTextValue();
        }
        public void LoadManager()
        {
            m_dp.Manager = XmlHelperR.ReadTextValue();
        }
        public void LoadLanguage()
        {
            m_dp.Language = XmlHelperR.ReadTextValue();
        }
        public void LoadCompany()
        {
            m_dp.Company = XmlHelperR.ReadTextValue();
        }
        public void LoadCategory()
        {
            m_dp.Category = XmlHelperR.ReadTextValue();
        }
        public void LoadKeywords()
        {
            m_dp.Keywords = XmlHelperR.ReadTextValue();
        }
        public void LoadHyperlinkBase()
        {
            m_dp.HyperlinkBase = XmlHelperR.ReadTextValue(); 
        }
        public void LoadTemplate()
        {
            m_dp.Template = XmlHelperR.ReadTextValue();
        }
        public void LoadTimeCreated()
        {
            m_dp.TimeCreated = XmlHelperR.ReadDateTimeUTCValue(m_dp.TimeCreated);
        }
        public void LoadTimeSaved()
        {
            m_dp.TimeSaved = XmlHelperR.ReadDateTimeUTCValue(m_dp.TimeSaved);
        }
        
        public void LoadTimePrinted()
        {
            m_dp.TimePrinted = XmlHelperR.ReadDateTimeUTCValue(m_dp.TimePrinted);
        }

        #region Not implemented yet
        public void LoadDesc()
        {
            m_dp.Desc = XmlHelperR.ReadTextValue();
        }

        
        #endregion Not implemented yet

        #endregion

        

        #endregion




    }
}
