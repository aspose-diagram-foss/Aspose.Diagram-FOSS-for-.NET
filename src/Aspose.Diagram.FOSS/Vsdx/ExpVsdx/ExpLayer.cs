namespace Aspose.Diagram.OpenXML
{
    class ExpLayer
    {
        private Layer m_layer;
        private XmlTextWriter m_writer;
        internal ExpLayer(Layer layer, XmlTextWriter writer)
        {
            m_layer = layer;
            m_writer = writer;
        }
        internal void Write()
        {
            m_writer.WriteStartElement(VsdxConst.Row);
            m_writer.WriteAttribute(DGConst.IX, m_layer.IX);

            WriteName();
            WriteColor();
            WriteStatus();
            WriteVisible();
            WritePrint();
            WriteActive();
            WriteLock();
            WriteSnap();
            WriteGlue();
            WriteNameUniv();
            WriteColorTrans();

            m_writer.WriteEndElement();
        }
        internal void WriteName()
        {
            m_writer.SaveValue(DGConst.LayerConst.Name, m_layer.Name);
        }
        internal void WriteColor()
        {
            m_writer.SaveValue(DGConst.LayerConst.Color, m_layer.Color);
        }
        internal void WriteStatus()
        {
            m_writer.SaveValue(DGConst.LayerConst.Status, m_layer.Status);
        }
        internal void WriteVisible()
        {
            m_writer.SaveValue(DGConst.LayerConst.Visible, m_layer.Visible);
        }
        internal void WritePrint()
        {
            m_writer.SaveValue(DGConst.LayerConst.Print, m_layer.Print);

        }
        internal void WriteActive()
        {
            m_writer.SaveValue(DGConst.LayerConst.Active, m_layer.Active);
        }
        internal void WriteLock()
        {
            m_writer.SaveValue(DGConst.LayerConst.Lock, m_layer.Lock);
        }
        internal void WriteSnap()
        {
            m_writer.SaveValue(DGConst.LayerConst.Snap, m_layer.Snap);

        }
        internal void WriteGlue()
        {
            m_writer.SaveValue(DGConst.LayerConst.Glue, m_layer.Glue);
        }
        internal void WriteNameUniv()
        {
            m_writer.SaveValue(DGConst.LayerConst.NameUniv, m_layer.NameUniv);
        }
        internal void WriteColorTrans()
        {
            m_writer.SaveValue(DGConst.LayerConst.ColorTrans, m_layer.ColorTrans);
        }
    }
}
