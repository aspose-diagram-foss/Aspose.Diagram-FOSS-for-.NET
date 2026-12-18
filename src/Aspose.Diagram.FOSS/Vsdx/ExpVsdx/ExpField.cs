namespace Aspose.Diagram.OpenXML
{
    class ExpField
    {
        private Field m_field;
        private XmlTextWriter m_writer;
        internal ExpField(Field field, XmlTextWriter writer)
        {
            m_field = field;
            m_writer = writer;
        }
        internal void Write()
        {
            m_writer.WriteStartElement(VsdxConst.Row);
            m_writer.WriteAttribute(DGConst.IX, m_field.IX);

            WriteValue();

            WriteFormat();
            WriteType();
            WriteUICat();
            WriteUICod();
            WriteUIFmt();
            WriteCalendar();
            WriteObjectKind();
            m_writer.WriteEndElement();

        }
        internal void WriteValue()
        {         

            m_writer.SaveValue(DGConst.FieldConst.Value, m_field.Value);
        }
        internal void WriteEditMode()
        {
            m_writer.SaveValue(DGConst.FieldConst.EditMode, m_field.EditMode);
        }

        internal void WriteFormat()
        {
            m_writer.SaveValue(DGConst.FieldConst.Format, m_field.Format);
        }

        internal void WriteType()
        {
            m_writer.SaveValue(DGConst.FieldConst.Type, m_field.Type.Ufe,(int)m_field.Type.Value);
        }

        internal void WriteUICat()
        {
            m_writer.SaveValue(DGConst.FieldConst.UICat, m_field.UICat);
        }
        internal void WriteUICod()
        {
            m_writer.SaveValue(DGConst.FieldConst.UICod, m_field.UICod);
        }
        internal void WriteUIFmt()
        {
            m_writer.SaveValue(DGConst.FieldConst.UIFmt, m_field.UIFmt);
        }
        internal void WriteCalendar()
        {
            m_writer.SaveValue(DGConst.FieldConst.Calendar, m_field.Calendar.Ufe, (int)m_field.Calendar.Value);
        }
        internal void WriteObjectKind()
        {
            m_writer.SaveValue(DGConst.FieldConst.ObjectKind, m_field.ObjectKind.Ufe, (int)m_field.ObjectKind.Value);
        }
    
    }
}
