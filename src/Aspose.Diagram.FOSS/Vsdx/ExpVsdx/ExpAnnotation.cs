namespace Aspose.Diagram.OpenXML
{
    class ExpAnnotation
    {
        private Annotation m_an;
        private XmlTextWriter m_writer;
        private VSDXWriterHelper m_helper;
        internal ExpAnnotation(Annotation an, XmlTextWriter writer)
        {
            m_an = an;
            m_writer = writer;
            m_helper = new VSDXWriterHelper(writer);
        }
        internal void Write()
        {
            m_writer.WriteStartElement(VsdxConst.Row);
            m_writer.WriteAttribute(DGConst.IX, m_an.IX);
            WriteX();
            WriteY();
            WriteReviewerID();
            WriteMarkerIndex();
            WriteComment();
            WriteLangID();
            m_writer.WriteEndElement();

        }
        internal void WriteX()
        {
            m_writer.SaveValue(DGConst.AnnotationConst.X, m_an.X);
        }
        internal void WriteY()
        {
            m_writer.SaveValue(DGConst.AnnotationConst.Y, m_an.Y);
        }
        internal void WriteReviewerID()
        {
            m_writer.SaveValue(DGConst.AnnotationConst.ReviewerID, m_an.ReviewerID);
        }
        internal void WriteMarkerIndex()
        {
            m_writer.SaveValue(DGConst.AnnotationConst.MarkerIndex, m_an.MarkerIndex);
        }
        internal void WriteDate()
        {
            m_writer.SaveValue(DGConst.AnnotationConst.Date, m_an.Date);
        }
        internal void WriteComment()
        {
            m_writer.SaveValue(DGConst.AnnotationConst.Comment, m_an.Comment);
        }
        internal void WriteLangID()
        {
            m_writer.SaveValue(DGConst.AnnotationConst.LangID, m_an.LangID);
        }
    }
}
