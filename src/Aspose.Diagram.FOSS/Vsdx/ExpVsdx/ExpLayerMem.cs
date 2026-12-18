namespace Aspose.Diagram.OpenXML
{
    class ExpLayerMem
    {
        private LayerMem m_LayerMem;
        private XmlTextWriter m_writer;
        internal ExpLayerMem(LayerMem LayerMem, XmlTextWriter writer)
        {
            m_LayerMem = LayerMem;
            m_writer = writer;
        }
        internal void Write()
        {
            WriteLayerMember();            
        }


        #region WriteLayermem
        internal void WriteLayerMember()
        {
            m_writer.SaveValue(DGConst.LayerMemConst.LayerMember, m_LayerMem.LayerMember);
        }

       
        #endregion
    }
}
