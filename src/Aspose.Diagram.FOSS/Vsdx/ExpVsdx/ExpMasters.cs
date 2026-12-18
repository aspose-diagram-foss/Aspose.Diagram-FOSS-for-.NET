namespace Aspose.Diagram.OpenXML
{
    class ExpMasters
    {
        private MasterCollection m_masters;
        private XmlTextWriter m_writer;
        internal ExpMasters(MasterCollection masters, XmlTextWriter writer)
        {
            m_masters = masters;
            m_writer = writer;
        }
        internal void Write()
        {
            m_writer.WriteStartDocument(false);
            m_writer.WriteStartElement(DiagramConst.Masters);
            VSDXWriterHelper.WriteNameSpaceAttribute(m_writer);
            foreach (Master master in this.m_masters)
            {
                new ExpMaster(master, m_writer).Write();
            }

            m_writer.WriteEndElement();
        }


        #region WriteMasters

        #endregion
    }
}
