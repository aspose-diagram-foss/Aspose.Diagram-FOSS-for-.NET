namespace Aspose.Diagram.OpenXML
{
    class ExpXForm1D
    {
        private XForm1D m_XForm1D;
        private XmlTextWriter m_writer;
        internal ExpXForm1D(XForm1D XForm1D, XmlTextWriter writer)
        {
            m_XForm1D = XForm1D;
            m_writer = writer;
        }
        internal void Write()
        {
            WriteBeginX();
            WriteBeginY();
            WriteEndX();
            WriteEndY();
        }
        #region WriteXForm1D
        internal void WriteBeginX()
        {
            m_writer.SaveValue(DGConst.XForm1DConst.BeginX, m_XForm1D.BeginX);

        }

        internal void WriteBeginY()
        {
            m_writer.SaveValue(DGConst.XForm1DConst.BeginY, m_XForm1D.BeginY);

        }


        internal void WriteEndX()
        {
            m_writer.SaveValue(DGConst.XForm1DConst.EndX, m_XForm1D.EndX);

        }


        internal void WriteEndY()
        {
            m_writer.SaveValue(DGConst.XForm1DConst.EndY, m_XForm1D.EndY);

        }


       
        #endregion
    }
}
