namespace Aspose.Diagram.OpenXML
{
    class ExpTab
    {
        private Tab m_tab;
        private XmlTextWriter m_writer;
        private VSDXWriterHelper m_helper;
        internal ExpTab(Tab tab, XmlTextWriter writer)
        {
            m_tab = tab;
            m_writer = writer;
            m_helper = new VSDXWriterHelper(writer);
        }
        internal void Write(int num)
        {

            WritePositions(num);
            WriteAlignments(num);          
            WriteLeader();

        }
        internal void WritePositions(int i)
        {
            m_writer.SaveValue(DGConst.TabsConst.Position+i, m_tab.Position);
            
        }
        internal void WriteAlignments(int i)
        {
            m_writer.SaveValue(DGConst.TabsConst.Alignment+i, m_tab.Alignment.Ufe, (int)m_tab.Alignment.Value);
          
        }
        internal void WriteLeader()
        {
            m_writer.SaveValue(DGConst.TabsConst.Leader, m_tab.Leader);
        }
    
    }
}
