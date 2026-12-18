namespace Aspose.Diagram.OpenXML
{
    class ExpMaster
    {
        private Master m_master;
        private XmlTextWriter m_writer;
        internal ExpMaster(Master master, XmlTextWriter writer)
        {
            m_master = master;
            m_writer = writer;
        }
        internal void Write()
        {
            m_writer.WriteStartElement(MasterConst.Master);
            SaveAttributes();
            WritePageSheet();
            WriteIcon();
            WriteRel();
            m_writer.WriteEndElement();
        }


        #region WriteMaster

        private void SaveAttributes()
        {
            m_writer.WriteAttribute(MasterConst.ID, m_master.ID);
            m_writer.WriteAttribute(MasterConst.BaseID, m_master.BaseID);
            m_writer.WriteAttribute(MasterConst.UniqueID, m_master.UniqueID);
            m_writer.WriteBoolAttribute(MasterConst.MatchByName, m_master.MatchByName);
            m_writer.WriteAttributeString(MasterConst.Name, m_master.Name);
            m_writer.WriteAttributeString(MasterConst.NameU, m_master.NameU);
            m_writer.WriteAttribute(MasterConst.IconSize,(int) m_master.IconSize);
            m_writer.WriteAttribute(MasterConst.PatternFlags, m_master.PatternFlags);
            m_writer.WriteAttributeString(MasterConst.Prompt, m_master.Prompt);
            m_writer.WriteBoolAttribute(MasterConst.Hidden, m_master.Hidden);
            m_writer.WriteBoolAttribute(MasterConst.IconUpdate, m_master.IconUpdate);
            m_writer.WriteAttribute(MasterConst.AlignName, (int)m_master.AlignName);
            m_writer.WriteAttribute(MasterConst.MasterType, m_master.MasterType);
        }
        public void WritePageSheet()
        {
            new ExpPageSheet(m_master.PageSheet, m_writer).Write();
        }

        public void WriteIcon()
        {
            byte[] icon = m_master.Icon;
            m_writer.WriteElementValue(MasterConst.Icon,icon);

        }

        private void WriteRel()
        {
            m_writer.WriteStartElement(VsdxConst.Rel);
            m_writer.WriteAttributeString(VsdxConst.RelId, m_master.RelId);
            m_writer.WriteEndElement();
        }
        #endregion
    }
}
