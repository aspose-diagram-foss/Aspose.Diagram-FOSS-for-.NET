namespace Aspose.Diagram
{
	/// <summary>
    /// Mapper for DocProps class (XML).
	/// </summary>
    internal class DocPropsMapperVsdx : VsdxMapper
	{

		#region Private fields
        private DocProps m_DocProps;
        private DocumentSheet m_DocumentSheet;
		#endregion

		#region Public Constructors 
        public DocPropsMapperVsdx(DocumentSheet documentSheet, VsdxXmlHelper xmlHelper)
            : base(documentSheet.DocProps.Node, xmlHelper)
		{
            m_DocumentSheet =documentSheet;
            m_DocProps = documentSheet.DocProps;
            //FillKeyFunc();
		}
		#endregion

		#region Protected methods
        protected override void ReadChildElements()
        {
            NullableString element = new NullableString();
            element.Value = "";
            while (m_vsdxXmlHelperR.ReadCellElement(element, DiagramConst.DocumentSheet))//some element exist 
            {
                if (element.Value == DGConst.DocPropsConst.OutputFormat)
                {
                    LoadOutputFormat();
                }
                else if (element.Value == DGConst.DocPropsConst.LockPreview)
                {
                    LoadLockPreview();
                }
                else if (element.Value == DGConst.DocPropsConst.AddMarkup)
                {
                    LoadAddMarkup();
                }
                else if (element.Value == DGConst.DocPropsConst.ViewMarkup)
                {
                    LoadViewMarkup();
                }
                else if (element.Value == DGConst.DocPropsConst.PreviewQuality)
                {
                    LoadPreviewQuality();
                }
                else if (element.Value == DGConst.DocPropsConst.PreviewScope)
                {
                    LoadPreviewScope();
                }
                else if (element.Value == DGConst.DocPropsConst.DocLangID)
                {
                    LoadDocLangID();
                }
                else if (element.Value == DGConst.UserConst.User)
                {
                    new UsersMapperVsdx(m_DocumentSheet.Node, m_DocumentSheet.Users, m_vsdxXmlHelperR).Load();
                }
                else if (element.Value == DGConst.PropConst.Property)
                {
                    new PropsMapperVsdx(m_DocumentSheet.Node, m_DocumentSheet.Props, m_vsdxXmlHelperR).Load();
                }
                else if (element.Value == DGConst.ReviewerConst.Reviewer)
                {
                    new ReviewersMapperVsdx(m_DocumentSheet.Node, m_DocumentSheet.Reviewers, m_vsdxXmlHelperR).Load();
                }

            }
        }
        

        
		#endregion

		#region Private methods

        #region Load
        public void LoadOutputFormat()
        {
            LoadValue(m_DocProps.OutputFormat.Ufe);
            m_DocProps.OutputFormat.Value = (OutputFormatValue)XmlHelperR.ReadAttributeInt(
                VsdxConst.V, ShareConst.IntDefault);
        }

        public void LoadLockPreview()
        {
            LoadValue(m_DocProps.LockPreview);
        }

        public void LoadAddMarkup()
        {
            LoadValue(m_DocProps.AddMarkup);
        }

        public void LoadViewMarkup()
        {
            LoadValue(m_DocProps.ViewMarkup);
        }

        public void LoadPreviewQuality()
        {
            LoadValue(m_DocProps.PreviewQuality);
        }

        public void LoadPreviewScope()
        {
            LoadValue(m_DocProps.PreviewScope.Ufe);
            m_DocProps.PreviewScope.Value = (PreviewScopeValue)XmlHelperR.ReadAttributeInt(
                VsdxConst.V, ShareConst.IntDefault);
        }

        public void LoadDocLangID()
        {
            LoadValue(m_DocProps.DocLangID.Ufe);
            string cultureName = XmlHelperR.ReadAttribute(
                VsdxConst.V, string.Empty);
            m_DocProps.DocLangID.Value = VsdxUtils.CultureNameToLangID(cultureName);
            Diagram.DiagramNode diagramNode =(Diagram.DiagramNode)this.Node.Parent.Parent;
            Diagram d = (Diagram)diagramNode.Obj;
            if (d!= null && d.DocLangID < 0)
            {
                d.DocLangID = m_DocProps.DocLangID.Value;
            }
        }

        #endregion

       

        #endregion




    }
}
