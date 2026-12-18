namespace Aspose.Diagram.OpenXML
{
    class ExpEventItem
    {
        private EventItem m_EventItem;
        private XmlTextWriter m_writer;
        internal ExpEventItem(EventItem eventItem, XmlTextWriter writer)
        {
            m_EventItem = eventItem;
            m_writer = writer;
        }
        internal void Write()
        {
            m_writer.WriteStartElement(EventItemConst.EventItem);
            SaveAttributes();
            m_writer.WriteEndElement();


        }


        private void SaveAttributes()
        {
            m_writer.WriteAttribute(EventItemConst.ID, m_EventItem.ID);
            m_writer.WriteAttribute(EventItemConst.Action, m_EventItem.Action);
            m_writer.WriteAttribute(EventItemConst.EventCode, m_EventItem.EventCode);
            m_writer.WriteAttributeString(EventItemConst.Target, m_EventItem.Target);
            m_writer.WriteAttributeString(EventItemConst.TargetArgs, m_EventItem.TargetArgs);
            m_writer.WriteBoolAttribute(EventItemConst.Enabled, m_EventItem.Enabled);
                  }


    }
}
