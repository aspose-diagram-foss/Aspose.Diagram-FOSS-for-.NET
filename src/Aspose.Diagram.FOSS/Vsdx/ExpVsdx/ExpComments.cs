namespace Aspose.Diagram.OpenXML
{
    class ExpComments
    {
        private Diagram m_diagram;
        private XmlTextWriter m_writer;
        internal ExpComments(Diagram diagram, XmlTextWriter writer)
        {
            m_diagram = diagram;
            m_writer = writer;
   
        }
        internal void Write()
        {
            m_writer.WriteStartDocument(true);

            m_writer.WriteStartElement(VsdxConst.Comments.Comment);
            m_writer.WriteAttributeString(DiagramConst.xmlns, "http://schemas.microsoft.com/office/visio/2012/main");
            m_writer.WriteBoolAttribute(VsdxConst.Comments.ShowCommentTags, BOOL.True);
            WriteAuthor();
            WriteComment();

            m_writer.WriteEndElement();
            m_writer.WriteEndDocument();

            m_writer.Flush();
        }
        private void WriteAuthor()
        {
            m_writer.WriteStartElement(VsdxConst.Comments.AuthorList);
            foreach (Reviewer v in m_diagram.DocumentSheet.Reviewers)
            {
                m_writer.WriteStartElement(VsdxConst.Comments.AuthorEntry);
                m_writer.WriteAttributeString(DGConst.Name, v.Name.Value);
                m_writer.WriteAttribute(DGConst.ID, v.ReviewerID.Value);
                m_writer.WriteEndElement();
            }
            m_writer.WriteEndElement();
        }

        private void WriteComment()
        {
            int count = 1;
            m_writer.WriteStartElement(VsdxConst.Comments.CommentList);
            foreach (Page page in m_diagram.Pages)
            {    
                foreach(Annotation an in  page.PageSheet.Annotations)
                {
                    m_writer.WriteStartElement(VsdxConst.CommentEntry);
                    m_writer.WriteAttribute(VsdxConst.Comments.AuthorID, an.ReviewerID.Value);
                    m_writer.WriteAttribute(VsdxConst.Comments.PageID, page.ID);
                    if (an.ShapeID >= 0)
                    {
                        m_writer.WriteAttribute(VsdxConst.Comments.ShapeID, an.ShapeID);
                    }
                    m_writer.WriteAttributeDate(VsdxConst.Comments.Date, an.Date.Value);
                    m_writer.WriteAttributeDate(VsdxConst.Comments.EditDate, an.EditDate.Value);
                    m_writer.WriteAttribute(VsdxConst.Comments.CommentID, count);
                    count++;
                    m_writer.WriteString(an.Comment.Value);
                    m_writer.WriteEndElement();
                }
            }
            m_writer.WriteEndElement();
        }
    }
}
