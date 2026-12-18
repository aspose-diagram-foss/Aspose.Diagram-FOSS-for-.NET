namespace Aspose.Diagram
{
	/// <summary>
    /// Mapper for DocumentSheetMapperXML class (Vsdx).
	/// </summary>
    internal class DocumentSheetMapperVsdx : VsdxMapperDiagram
	{

		#region Private fields
        private Diagram m_diagram;
        private DocumentSheet m_DocumentSheet;
		#endregion

		#region Public Constructors 
        public DocumentSheetMapperVsdx(Diagram diagram, VsdxXmlHelper xmlHelper)
            : base(diagram.DocumentSheet.Node, xmlHelper)
        {
            m_diagram = diagram;
            m_DocumentSheet = diagram.DocumentSheet;
		}
		#endregion

		#region Protected methods
        protected override void ReadChildElements()
        {
            new DocPropsMapperVsdx(m_DocumentSheet, m_vsdxXmlHelperR).Load();              
        }
        

        protected override void ReadAttributes()
        {
            m_DocumentSheet.Name = XmlHelperR.ReadAttribute(DocumentSheetConst.Name, m_DocumentSheet.Name);
            m_DocumentSheet.NameU = XmlHelperR.ReadAttribute(DocumentSheetConst.NameU, m_DocumentSheet.NameU);
            m_DocumentSheet.UniqueID = XmlHelperR.ReadAttributeGuid(DocumentSheetConst.UniqueID, m_DocumentSheet.UniqueID);

            int FillStyleID = XmlHelperR.ReadAttributeInt(DocumentSheetConst.FillStyle, ShareConst.IntDefault_);
            int LineStyleID = XmlHelperR.ReadAttributeInt(DocumentSheetConst.LineStyle, ShareConst.IntDefault_);
            int TextStyleID = XmlHelperR.ReadAttributeInt(DocumentSheetConst.TextStyle, ShareConst.IntDefault_);

            m_DocumentSheet.FillStyle = m_diagram.StyleSheets.GetStyleSheet(FillStyleID);
            m_DocumentSheet.LineStyle = m_diagram.StyleSheets.GetStyleSheet(LineStyleID);
            m_DocumentSheet.TextStyle = m_diagram.StyleSheets.GetStyleSheet(TextStyleID); 

        }

		#endregion

        
	}
}
