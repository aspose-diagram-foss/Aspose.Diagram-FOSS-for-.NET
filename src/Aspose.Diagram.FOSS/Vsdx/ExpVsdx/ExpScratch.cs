namespace Aspose.Diagram.OpenXML
{
    class ExpScratch
    {
        private Scratch m_scratch;
        private XmlTextWriter m_writer;
        internal ExpScratch(Scratch cn, XmlTextWriter writer)
        {
            m_scratch = cn;
            m_writer = writer;
        }
        internal void Write()
        {
            m_writer.WriteStartElement(VsdxConst.Row);
            m_writer.WriteAttribute(DGConst.IX, m_scratch.IX);

            WriteX();
            WriteY();
            WriteA();
            WriteB();
            WriteC();
            WriteD();
            m_writer.WriteEndElement();


        }
        internal void WriteX()
        {
            m_writer.SaveValue(DGConst.ScratchConst.X, m_scratch.X);
        }
        internal void WriteY()
        {
            m_writer.SaveValue(DGConst.ScratchConst.Y, m_scratch.Y);
        }
        internal void WriteA()
        {
            m_writer.SaveValue(DGConst.ScratchConst.A, m_scratch.A);
        }

        internal void WriteB()
        {
            m_writer.SaveValue(DGConst.ScratchConst.B, m_scratch.B);
        }
        internal void WriteC()
        {
            m_writer.SaveValue(DGConst.ScratchConst.C, m_scratch.C);
        }
        internal void WriteD()
        {
            m_writer.SaveValue(DGConst.ScratchConst.D, m_scratch.D);
        }
    }
}
