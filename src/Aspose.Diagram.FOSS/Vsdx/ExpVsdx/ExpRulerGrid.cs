namespace Aspose.Diagram.OpenXML
{
    class ExpRulerGrid
    {
        private RulerGrid m_grid;
        private XmlTextWriter m_writer;
   
        internal ExpRulerGrid(RulerGrid grid, XmlTextWriter writer)
        {
            m_grid = grid;
            m_writer = writer;

        }
        internal void Write()
        {
            WriteXRulerDensity();
            WriteYRulerDensity();
            WriteXRulerOrigin();
            WriteYRulerOrigin();
            WriteXGridDensity();
            WriteYGridDensity();
            WriteXGridSpacing();
            WriteYGridSpacing();
            WriteXGridOrigin();
            WriteYGridOrigin();
        }
     

        internal void WriteXRulerDensity()
        {
            m_writer.SaveValue(DGConst.RulerGridConst.XRulerDensity, m_grid.XRulerDensity.Ufe, (int)m_grid.XRulerDensity.Value);
        }
        internal void WriteYRulerDensity()
        {
            m_writer.SaveValue(DGConst.RulerGridConst.YRulerDensity, m_grid.YRulerDensity.Ufe, (int)m_grid.YRulerDensity.Value);
        }
        internal void WriteXRulerOrigin()
        {
            m_writer.SaveValue(DGConst.RulerGridConst.XRulerOrigin, m_grid.XRulerOrigin);
        }
        internal void WriteYRulerOrigin()
        {
            m_writer.SaveValue(DGConst.RulerGridConst.YRulerOrigin, m_grid.YRulerOrigin);
        }
        internal void WriteXGridDensity()
        {
            m_writer.SaveValue(DGConst.RulerGridConst.XGridDensity, m_grid.XGridDensity.Ufe, (int)m_grid.XGridDensity.Value);
        }
        internal void WriteYGridDensity()
        {
            m_writer.SaveValue(DGConst.RulerGridConst.YGridDensity, m_grid.YGridDensity.Ufe, (int)m_grid.YGridDensity.Value);
        }
        internal void WriteXGridSpacing()
        {
            m_writer.SaveValue(DGConst.RulerGridConst.XGridSpacing, m_grid.XGridSpacing);
        }
        internal void WriteYGridSpacing()
        {
            m_writer.SaveValue(DGConst.RulerGridConst.YGridSpacing, m_grid.YGridSpacing);
        }
        internal void WriteXGridOrigin()
        {
            m_writer.SaveValue(DGConst.RulerGridConst.XGridOrigin, m_grid.XGridOrigin);
        }
        internal void WriteYGridOrigin()
        {
            m_writer.SaveValue(DGConst.RulerGridConst.YGridOrigin, m_grid.YGridOrigin);
        }
    }
}
