namespace Aspose.Diagram.OpenXML
{
    class ExpDocumentSettings
    {
        private DocumentSettings m_settings;
        private XmlTextWriter m_writer;
        internal ExpDocumentSettings(DocumentSettings settings, XmlTextWriter writer)
        {
            m_settings = settings;
            m_writer = writer;
        }
        internal void Write()
        {
            m_writer.WriteStartElement(DocSetConst.DocumentSettings);
            SaveAttributes( );

            m_writer.WriteElementValue(DocSetConst.GlueSettings, (int)m_settings.GlueSettings);
            m_writer.WriteElementValue(DocSetConst.SnapSettings, (int)m_settings.SnapSettings);
            m_writer.WriteElementValue(DocSetConst.SnapExtensions, (int)m_settings.SnapExtensions);
            SaveSnapAngles();
            m_writer.WriteElementBool(DocSetConst.DynamicGridEnabled, m_settings.DynamicGridEnabled);
            m_writer.WriteElementBool(DocSetConst.ProtectStyles, m_settings.ProtectStyles);
            m_writer.WriteElementBool(DocSetConst.ProtectShapes, m_settings.ProtectShapes);
            m_writer.WriteElementBool(DocSetConst.ProtectMasters, m_settings.ProtectMasters);
            m_writer.WriteElementBool(DocSetConst.ProtectBkgnds, m_settings.ProtectBkgnds);
            m_writer.WriteElementString(DocSetConst.CustomMenusFile, m_settings.CustomMenusFile);
            m_writer.WriteElementString(DocSetConst.CustomToolbarsFile, m_settings.CustomToolbarsFile);
            m_writer.WriteElementValue(DocSetConst.AttachedToolbars, m_settings.AttachedToolbars);

            m_writer.WriteEndElement();
        }
        public void SaveSnapAngles()
        {
            if (!m_settings.SnapAngles.IsDefault)
            {
                m_writer.WriteStartElement(DocSetConst.SnapAngles);
                foreach (double value in m_settings.SnapAngles)
                {
                    m_writer.WriteElementValue(DocSetConst.SnapAngle, value);
                }
                m_writer.WriteEndElement();
            }
        }

        private void SaveAttributes()
        {
            m_writer.WriteAttribute(DocSetConst.TopPage, m_settings.TopPage);
            m_writer.WriteAttribute(DocSetConst.DefaultTextStyle, m_settings.DefaultTextStyle);
            m_writer.WriteAttribute(DocSetConst.DefaultLineStyle, m_settings.DefaultLineStyle);
            m_writer.WriteAttribute(DocSetConst.DefaultFillStyle, m_settings.DefaultFillStyle);
            m_writer.WriteAttribute(DocSetConst.DefaultGuideStyle, m_settings.DefaultGuideStyle);
 
        
        }




    }
}
