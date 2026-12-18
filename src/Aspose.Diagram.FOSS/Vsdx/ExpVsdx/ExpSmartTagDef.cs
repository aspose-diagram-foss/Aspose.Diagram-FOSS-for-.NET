namespace Aspose.Diagram.OpenXML
{
    class ExpSmartTagDef
    {
        private SmartTagDef m_SmartTagDef;
        private XmlTextWriter m_writer;
        internal ExpSmartTagDef(SmartTagDef SmartTagDef, XmlTextWriter writer)
        {
            m_SmartTagDef = SmartTagDef;
            m_writer = writer;
        }
        internal void Write()
        {
            m_writer.WriteStartElement(VsdxConst.Row);
            m_writer.WriteAttribute(DGConst.IX, m_SmartTagDef.ID);
            m_writer.WriteAttributeString(VsdxConst.N, m_SmartTagDef.NameU);
            WriteX();
            WriteY();
            WriteTagName();
            WriteXJustify();
            WriteYJustify();
            WriteDisplayMode();
            WriteButtonFace();
            WriteDisabled();
            WriteDescription();
            m_writer.WriteEndElement();
        }
        internal void WriteX()
        {
            m_writer.SaveValue(DGConst.SmartTagDefConst.X, m_SmartTagDef.X);
        }
        internal void WriteY()
        {
            m_writer.SaveValue(DGConst.SmartTagDefConst.Y, m_SmartTagDef.Y);
        }
        internal void WriteTagName()
        {
            m_writer.SaveValue(DGConst.SmartTagDefConst.TagName, m_SmartTagDef.TagName);
        }
        internal void WriteXJustify()
        {
            m_writer.SaveValue(DGConst.SmartTagDefConst.XJustify, m_SmartTagDef.XJustify.Ufe,(int)m_SmartTagDef.XJustify.Value);
        }
        internal void WriteYJustify()
        {
            m_writer.SaveValue(DGConst.SmartTagDefConst.YJustify, m_SmartTagDef.YJustify.Ufe, (int)m_SmartTagDef.YJustify.Value);
        }
        internal void WriteDisplayMode()
        {
            m_writer.SaveValue(DGConst.SmartTagDefConst.DisplayMode, m_SmartTagDef.DisplayMode.Ufe, (int)m_SmartTagDef.DisplayMode.Value);
        }
        internal void WriteButtonFace()
        {
            m_writer.SaveValue(DGConst.SmartTagDefConst.ButtonFace, m_SmartTagDef.ButtonFace);
        }
        internal void WriteDisabled()
        {
            m_writer.SaveValue(DGConst.SmartTagDefConst.Disabled, m_SmartTagDef.Disabled);
        }
        internal void WriteDescription()
        {
            m_writer.SaveValue(DGConst.SmartTagDefConst.Description, m_SmartTagDef.Description);
        }
    }
}
