namespace Aspose.Diagram.OpenXML
{
    class ExpAct
    {
        private Act m_act;
        private XmlTextWriter m_writer;
        internal ExpAct(Act act, XmlTextWriter writer)
        {
            m_act = act;
            m_writer = writer;
        }
        internal void Write()
        {
            m_writer.WriteStartElement(VsdxConst.Row);
            m_writer.WriteAttributeString(VsdxConst.N, m_act.Name);
            m_writer.WriteBoolAttribute(DGConst.Del, m_act.Del);
            WriteMenu();
            WriteAction();
            WriteChecked();
            WriteDisabled();
            WriteReadOnly();
            WriteInvisible();
            WriteBeginGroup();
            WriteTagName();
            WriteButtonFace();
            WriteSortKey();
            m_writer.WriteEndElement();
        }
        internal void WriteMenu()
        {
            m_writer.SaveValue(DGConst.ActConst.Menu, m_act.Menu);
        }
        internal void WriteAction()
        {
            m_writer.SaveValue(DGConst.ActConst.Action, m_act.Action);
        }
        internal void WriteChecked()
        {
            m_writer.SaveValue(DGConst.ActConst.Checked, m_act.Checked);
        }
        internal void WriteDisabled()
        {
            m_writer.SaveValue(DGConst.ActConst.Disabled, m_act.Disabled);
        }
        internal void WriteReadOnly()
        {
            m_writer.SaveValue(DGConst.ActConst.ReadOnly, m_act.ReadOnly);
        }
        internal void WriteInvisible()
        {
            m_writer.SaveValue(DGConst.ActConst.Invisible, m_act.Invisible);
        }
        internal void WriteBeginGroup()
        {
            m_writer.SaveValue(DGConst.ActConst.BeginGroup, m_act.BeginGroup);
        }
        internal void WriteTagName()
        {
            m_writer.SaveValue(DGConst.ActConst.TagName, m_act.TagName);
        }
        internal void WriteButtonFace()
        {
            m_writer.SaveValue(DGConst.ActConst.ButtonFace, m_act.ButtonFace);
        }
        internal void WriteSortKey()
        {
            m_writer.SaveValue(DGConst.ActConst.SortKey, m_act.SortKey);
        }
    }
}
