namespace Aspose.Diagram.OpenXML
{
    class ExpHyperlink
    {
        private Hyperlink m_link;
        private XmlTextWriter m_writer;
        private VSDXWriterHelper m_helper;
        internal ExpHyperlink(Hyperlink link, XmlTextWriter writer)
        {
            m_link = link;
            m_writer = writer;
            m_helper = new VSDXWriterHelper(writer);
        }
        internal void Write()
        {
            m_writer.WriteStartElement(VsdxConst.Row);
            m_writer.WriteAttributeString(VsdxConst.N, m_link.Name);
            m_writer.WriteBoolAttribute(DGConst.Del, m_link.Del);
            WriteDescription();
            WriteAddress();
            WriteSubAddress();
            WriteExtraInfo();
            WriteFrame();
            WriteNewWindow();
            WriteDefault();
            WriteInvisible();
            WriteSortKey();
            m_writer.WriteEndElement();
        
        }
        internal void WriteDescription()
        {
            m_writer.SaveValue(DGConst.HyperlinkConst.Description, m_link.Description);
        }

        internal void WriteAddress()
        {
            m_writer.SaveValue(DGConst.HyperlinkConst.Address, m_link.Address);
        }

        internal void WriteSubAddress()
        {
            m_writer.SaveValue(DGConst.HyperlinkConst.SubAddress, m_link.SubAddress);
        }

        internal void WriteExtraInfo()
        {
            m_writer.SaveValue(DGConst.HyperlinkConst.ExtraInfo, m_link.ExtraInfo);
        }

        internal void WriteFrame()
        {
            m_writer.SaveValue(DGConst.HyperlinkConst.Frame, m_link.Frame);
        }

        internal void WriteNewWindow()
        {
            m_writer.SaveValue(DGConst.HyperlinkConst.NewWindow, m_link.NewWindow);
        }
        internal void WriteDefault()
        {
            m_writer.SaveValue(DGConst.HyperlinkConst.Default, m_link.Default);
        }
        internal void WriteInvisible()
        {
            m_writer.SaveValue(DGConst.HyperlinkConst.Invisible, m_link.Invisible);
        }
        internal void WriteSortKey()
        {
            m_writer.SaveValue(DGConst.HyperlinkConst.SortKey, m_link.SortKey);
        }
    }
}
