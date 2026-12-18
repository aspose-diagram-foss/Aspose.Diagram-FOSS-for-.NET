namespace Aspose.Diagram.OpenXML
{
    class ExpDocumentSheet
    {
        private DocumentSheet m_doc;
        private XmlTextWriter m_writer;
        private VSDXWriterHelper m_helper;
        internal ExpDocumentSheet(DocumentSheet doc, XmlTextWriter writer)
        {
            m_doc = doc;
            m_writer = writer;
            m_helper = new VSDXWriterHelper(writer);

        }
        internal void Write()
        {
            m_writer.WriteStartElement(DocumentSheetConst.DocumentSheet);
            SaveAttributes();

            WriteDocProps();
            WriteScratchs();
            WriteConnections();
            WriteConnectionABCDs();
            WriteUsers();
            WriteProps();
            WriteHyperlinks();
            WriteReviewers();
            WriteAnnotations();
            m_writer.WriteEndElement();
        }
      

        private void SaveAttributes()
        {
            m_writer.WriteAttributeString(DocumentSheetConst.Name, m_doc.Name);
            m_writer.WriteAttributeString(DocumentSheetConst.NameU, m_doc.NameU);
            m_writer.WriteAttribute(DocumentSheetConst.UniqueID, m_doc.UniqueID);
            if (m_doc.LineStyle != null)
            {
                m_writer.WriteAttribute(DocumentSheetConst.LineStyle, m_doc.LineStyle.ID);
            }
            if (m_doc.FillStyle != null)
            {
                m_writer.WriteAttribute(DocumentSheetConst.FillStyle, m_doc.FillStyle.ID);
            }
            if (m_doc.TextStyle != null)
            {
                m_writer.WriteAttribute(DocumentSheetConst.TextStyle, m_doc.TextStyle.ID);
            }
        }

        public void WriteDocProps()
        {
            ExpDocProps expDoc = new ExpDocProps(m_doc.DocProps,m_writer);
            expDoc.Write();
        }

        public void WriteScratchs()
        {
            if (m_doc.Scratchs.Count == 0)
            {
                return;
            }
            m_helper.WriteStartElement(DGConst.ScratchConst.Scratch);
            foreach (Scratch scratch in m_doc.Scratchs)
            {
                ExpScratch expDoc = new ExpScratch(scratch, m_writer);
                expDoc.Write();
            }
            m_writer.WriteEndElement();
        }

        public void WriteConnections()
        {
            if (m_doc.Connections.Count == 0)
            {
                return;
            }
            m_helper.WriteStartElement(DGConst.ConnectionConst.Connection);
            foreach (Connection con in m_doc.Connections)
            {
                ExpConnection expCon = new ExpConnection(con, m_writer);
                expCon.Write();
            }
            m_writer.WriteEndElement();
        }

        public void WriteConnectionABCDs()
        {
            if (m_doc.ConnectionABCDs.Count == 0)
            {
                return;
            }
            m_helper.WriteStartElement(DGConst.ConnectionABCDConst.ConnectionABCD);
            foreach (ConnectionABCD con in m_doc.ConnectionABCDs)
            {
                ExpConnectionABCD expCon = new ExpConnectionABCD(con, m_writer);
                expCon.Write();
            }
            m_writer.WriteEndElement();
        }

        public void WriteUsers()
        {
            if (m_doc.Users.Count == 0)
            {
                return;
            }
            m_helper.WriteStartElement(DGConst.UserConst.User);
            foreach (User user in m_doc.Users)
            {
                ExpUser expUser = new ExpUser(user, m_writer,null);
                expUser.Write();
            }
            m_writer.WriteEndElement();
        }

        public void WriteProps()
        {
            if (m_doc.Props.Count == 0)
            {
                return;
            }
            m_helper.WriteStartElement(DGConst.PropConst.Property);
            foreach (Prop prop in m_doc.Props)
            {
                ExpProp expProp = new ExpProp(prop, m_writer,null);
                expProp.Write();
            }
            m_writer.WriteEndElement();
        }

        public void WriteHyperlinks()
        {
            if (m_doc.Hyperlinks.Count == 0)
            {
                return;
            }
            m_helper.WriteStartElement(DGConst.HyperlinkConst.Hyperlink);
            foreach (Hyperlink link in m_doc.Hyperlinks)
            {
                ExpHyperlink expHyperlink = new ExpHyperlink(link, m_writer);
                expHyperlink.Write();
            }
            m_writer.WriteEndElement();
        }

        public void WriteReviewers()
        {
            if (m_doc.Reviewers.Count == 0)
            {
                return;
            }
            m_helper.WriteStartElement(DGConst.ReviewerConst.Reviewer);
            foreach (Reviewer rev in m_doc.Reviewers)
            {
                ExpReviewer expReviewer = new ExpReviewer(rev, m_writer);
                expReviewer.Write();
            }
            m_writer.WriteEndElement();
        }

        public void WriteAnnotations()
        {
            if (m_doc.Annotations.Count == 0)
            {
                return;
            }
            m_helper.WriteStartElement(DGConst.AnnotationConst.Annotation);
            foreach (Annotation an in m_doc.Annotations)
            {
                ExpAnnotation expAn = new ExpAnnotation(an, m_writer);
                expAn.Write();
            }
            m_writer.WriteEndElement();
        }
    }
}
