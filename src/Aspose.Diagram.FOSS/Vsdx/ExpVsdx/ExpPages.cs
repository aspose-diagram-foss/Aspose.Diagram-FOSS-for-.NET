namespace Aspose.Diagram.OpenXML
{
    class ExpPages
    {
        private Diagram m_diagram;
        private XmlTextWriter m_writer;
        private VSDXWriterHelper m_helper;
        internal ExpPages(Diagram diagram, XmlTextWriter writer)
        {
            m_diagram = diagram;
            m_writer = writer;
            m_helper = new VSDXWriterHelper(writer);
        }
        internal void Write()
        {
            m_writer.WriteStartDocument(false);
            m_writer.WriteStartElement(DiagramConst.Pages);
            VSDXWriterHelper.WriteNameSpaceAttribute(m_writer);
            WritePages();
            m_writer.WriteEndElement();

        }
        private void WritePages()
        {
            for (int i = 0; i < m_diagram.Pages.Count; i++)
            {
                Page page = m_diagram.Pages[i];
                WritePage(page);
            }
        }
        private void WritePage(Page page)
        {
            m_writer.WriteStartElement(PageConst.Page);
            SaveAttributes(page);

            WritePageSheet(page.PageSheet);
            WriteRel(page);
            m_writer.WriteEndElement();
        }

        private void SaveAttributes(Page page)
        {
            m_writer.WriteAttribute(PageConst.ID, page.ID);
            m_writer.WriteAttributeString(PageConst.Name, page.Name);
            m_writer.WriteAttributeString(PageConst.NameU, page.NameU);
            m_writer.WriteBoolAttribute(PageConst.Background, page.Background);
            if (page.BackPage != null)
            {
                m_writer.WriteAttribute(PageConst.BackPage, page.BackPage.ID);
            }
            m_writer.WriteAttribute(PageConst.ViewScale, page.ViewScale);
            m_writer.WriteAttribute(PageConst.ViewCenterX, page.ViewCenterX);
            m_writer.WriteAttribute(PageConst.ViewCenterY, page.ViewCenterY);
            if (page.ReviewerID != ShareConst.IntDefault_)
            {
                m_writer.WriteAttribute(PageConst.ReviewerID, page.ReviewerID);
            }
            if (page.AssociatedPage != null)
            {
                m_writer.WriteAttribute(PageConst.AssociatedPage, page.AssociatedPage.ID);
            }
        }

        private void WritePageSheet(PageSheet ps)
        {
            ExpPageSheet expPageSheet = new ExpPageSheet(ps, m_writer);
            expPageSheet.Write();
        }

        private void WriteRel(Page page)
        {
            m_writer.WriteStartElement(VsdxConst.Rel);
 
            string relId = "rId"+(page.Index+1);

            m_writer.WriteAttributeString(VsdxConst.RelId, relId);
            m_writer.WriteEndElement();
        }
    }
}
