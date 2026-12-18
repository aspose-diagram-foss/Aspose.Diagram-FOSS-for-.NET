namespace Aspose.Diagram.OpenXML
{
    class ExpEvent
    {
        private Event m_event;
        private XmlTextWriter m_writer;
        internal ExpEvent(Event e, XmlTextWriter writer)
        {
            m_event = e;
            m_writer = writer;
        }
        internal void Write()
        {
            WriteTheData();
            WriteTheText();
            WriteEventDblClick();
            WriteEventXFMod();
            WriteEventDrop();
            WriteEventMultiDrop();
        }
        #region Write Event
        internal void WriteTheData()
        {
            m_writer.SaveValue(DGConst.EventConst.TheData, m_event.TheData);

        }

        internal void WriteTheText()
        {
            m_writer.SaveValue(DGConst.EventConst.TheText, m_event.TheText);
        }
        internal void WriteEventDblClick()
        {
            if (!m_event.EventDblClick.IsDefault)
            {
                m_writer.SaveValue(DGConst.EventConst.EventDblClick, m_event.EventDblClick);
            }
        }
        internal void WriteEventXFMod()
        {
            m_writer.SaveValue(DGConst.EventConst.EventXFMod, m_event.EventXFMod);
        }
        internal void WriteEventDrop()
        {
            m_writer.SaveValue(DGConst.EventConst.EventDrop, m_event.EventDrop);
        }
        internal void WriteEventMultiDrop()
        {
            m_writer.SaveValue(DGConst.EventConst.EventMultiDrop, m_event.EventMultiDrop);
        }
        #endregion
    }
}
