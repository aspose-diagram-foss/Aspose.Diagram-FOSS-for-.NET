namespace Aspose.Diagram.OpenXML
{
    class ExpProp
    {
        private Prop m_prop;
        private Prop m_mastreProp;
        private XmlTextWriter m_writer;
        private VSDXWriterHelper m_helper;
        internal ExpProp(Prop prop, XmlTextWriter writer, Prop mastreProp)
        {
            m_prop = prop;
            m_mastreProp = mastreProp;
            m_writer = writer;
            m_helper = new VSDXWriterHelper(writer);
        }
        internal void Write()
        {
            m_writer.WriteStartElement(VsdxConst.Row);
            if (m_prop.Name.Length > 0)
            {
                m_writer.WriteAttributeString(VsdxConst.N, m_prop.Name);
            }
            else if (m_prop.NameU.Length > 0)
            {
                m_writer.WriteAttributeString(VsdxConst.N, m_prop.NameU);
            }
            m_writer.WriteBoolAttribute(DGConst.Del,m_prop.Del);
            if (m_mastreProp == null || !m_prop.Value.Equals(m_mastreProp.Value))
            {
                WriteValue();
            }
            if (m_mastreProp == null || !m_prop.Prompt.Equals(m_mastreProp.Prompt))
            {
                WritePrompt();
            }
            if (m_mastreProp == null || !m_prop.Label.Equals(m_mastreProp.Label))
            {
                WriteLabel();
            }
            if (m_mastreProp == null || !m_prop.Format.Equals(m_mastreProp.Format))
            {
                WriteFormat();
            }
            if (m_mastreProp == null || !m_prop.Type.Equals(m_mastreProp.Type))
            {
                WriteType();
            }
            if (m_mastreProp == null || !m_prop.SortKey.Equals(m_mastreProp.SortKey))
            {
                WriteSortKey();
            }
            if (m_mastreProp == null || !m_prop.Invisible.Equals(m_mastreProp.Invisible))
            {
                WriteInvisible();
            }
            if (m_mastreProp == null || !m_prop.Verify.Equals(m_mastreProp.Verify))
            {
                WriteVerify();
            }
            if (m_mastreProp == null || !m_prop.LangID.Equals(m_mastreProp.LangID))
            {
                WriteLangID();
            }
            if (m_mastreProp == null || !m_prop.Calendar.Equals(m_mastreProp.Calendar))
            {
                WriteCalendar();
            }
            m_writer.WriteEndElement();
        
        }
        internal void WriteValue()
        {
            if (m_prop.Type.Value == TypePropValue.String && m_prop.Value.Ufev != null)
            {
                m_prop.Value.Ufev.Unit = MeasureConst.STR;
            }
            m_writer.SaveValue(DGConst.PropConst.Value, m_prop.Value);
        }
        internal void WritePrompt()
        {
            m_writer.SaveValue(DGConst.PropConst.Prompt, m_prop.Prompt);
        }
        internal void WriteLabel()
        {
            m_writer.SaveValue(DGConst.PropConst.Label, m_prop.Label);
        }
        internal void WriteFormat()
        {
            m_writer.SaveValue(DGConst.PropConst.Format, m_prop.Format);
        }
        internal void WriteType()
        {
            m_writer.SaveValue(DGConst.PropConst.Type, m_prop.Type.Ufe,(int)m_prop.Type.Value);
        }
        internal void WriteSortKey()
        {
            m_writer.SaveValue(DGConst.PropConst.SortKey, m_prop.SortKey);
        }
        internal void WriteInvisible()
        {
            m_writer.SaveValue(DGConst.PropConst.Invisible, m_prop.Invisible);
        }
        internal void WriteVerify()
        {
            m_writer.SaveValue(DGConst.PropConst.Verify, m_prop.Verify);
        }
        internal void WriteLangID()
        {
            m_writer.SaveValue(DGConst.PropConst.LangID, m_prop.LangID);
        }
        internal void WriteCalendar()
        {
            m_writer.SaveValue(DGConst.PropConst.Calendar, m_prop.Calendar.Ufe, (int)m_prop.Calendar.Value);
        }

    }
}
