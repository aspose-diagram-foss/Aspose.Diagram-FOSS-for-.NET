namespace Aspose.Diagram.OpenXML
{
    class ExpForeignData
    {
        private ForeignData m_data;
        private XmlTextWriter m_writer;
        internal ExpForeignData(ForeignData foreignData, XmlTextWriter writer)
        {
            m_data = foreignData;
            m_writer = writer;
        }
        internal void Write()
        {
            if (m_data == null || (m_data.ImageData == null &&m_data.ObjectData == null))
            {
                return;
            }
            m_writer.WriteStartElement(DGConst.ForeignDataConst.ForeignData);

            SaveAttributes();

            WriteRel();

            m_writer.WriteEndElement();

        }
       
        protected  void SaveAttributes()
        {
            m_writer.WriteAttributeString(DGConst.ForeignDataConst.ForeignType, MiscUtils.ForeignTypeToString(m_data.ForeignType));
            m_writer.WriteAttribute(DGConst.ForeignDataConst.ObjectType, (int)m_data.ObjectType);
            m_writer.WriteBoolAttribute(DGConst.ForeignDataConst.ShowAsIcon, m_data.ShowAsIcon);
            m_writer.WriteAttribute(DGConst.ForeignDataConst.ObjectWidth, m_data.ObjectWidth);
            m_writer.WriteAttribute(DGConst.ForeignDataConst.ObjectHeight, m_data.ObjectHeight);
            m_writer.WriteAttribute(DGConst.ForeignDataConst.MappingMode, m_data.MappingMode);
            m_writer.WriteAttribute(DGConst.ForeignDataConst.ExtentX, m_data.ExtentX);
            m_writer.WriteAttribute(DGConst.ForeignDataConst.ExtentY, m_data.ExtentY);
            if (m_data.CompressionType != CompressionType.No)
            {
                m_writer.WriteAttributeString(DGConst.ForeignDataConst.CompressionType, MiscUtils.CompressionTypeToString(m_data.CompressionType));
            }
            m_writer.WriteAttribute(DGConst.ForeignDataConst.CompressionLevel, m_data.CompressionLevel);      

        }
        private void WriteRel()
        {
            if (m_data.RelID == null)
            {
                return;
            }
            m_writer.WriteStartElement(VsdxConst.Rel);

            m_writer.WriteAttributeString(VsdxConst.RelId, m_data.RelID);
           
            m_writer.WriteEndElement();
        }
    }
}
