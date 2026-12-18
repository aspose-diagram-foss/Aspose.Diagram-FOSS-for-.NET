namespace Aspose.Diagram.OpenXML
{
    class ExpReviewer
    {
        private Reviewer m_rev;
        private XmlTextWriter m_writer;
        private VSDXWriterHelper m_helper;
        internal ExpReviewer(Reviewer rev, XmlTextWriter writer)
        {
            m_rev = rev;
            m_writer = writer;
            m_helper = new VSDXWriterHelper(writer);
        }
        internal void Write()
        {
            m_writer.WriteStartElement(VsdxConst.Row);
            m_writer.WriteAttribute(DGConst.IX, m_rev.IX);
            WriteName();
            WriteInitials();
            WriteColor();
            WriteReviewerID();
            WriteCurrentIndex();
            m_writer.WriteEndElement();
        }
        internal void WriteName()
        {
            m_writer.SaveValue(DGConst.ReviewerConst.Name, m_rev.Name);
        }
        internal void WriteInitials()
        {
            m_writer.SaveValue(DGConst.ReviewerConst.Initials, m_rev.Initials);
        }
        internal void WriteColor()
        {
            m_writer.SaveValue(DGConst.ReviewerConst.Color, m_rev.Color);
        }
        internal void WriteReviewerID()
        {
            m_writer.SaveValue(DGConst.ReviewerConst.ReviewerID, m_rev.ReviewerID);
        }
        internal void WriteCurrentIndex()
        {
            m_writer.SaveValue(DGConst.ReviewerConst.CurrentIndex, m_rev.CurrentIndex);
        }
       
    }
}
