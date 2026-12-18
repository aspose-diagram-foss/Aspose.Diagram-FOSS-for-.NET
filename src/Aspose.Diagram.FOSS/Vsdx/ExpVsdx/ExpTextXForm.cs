namespace Aspose.Diagram.OpenXML
{
    class ExpTextXForm
    {
        private TextXForm m_TextXForm;
        private XmlTextWriter m_writer;
        internal ExpTextXForm(TextXForm textXForm, XmlTextWriter writer)
        {
            m_TextXForm = textXForm;
            m_writer = writer;
        }
        internal void Write()
        {

            WriteTxtPinX();
            WriteTxtPinY();
            WriteTxtWidth();
            WriteTxtHeight();
            WriteTxtLocPinX();
            WriteTxtLocPinY();
            WriteTxtAngle();
        }


        #region WriteTextXForm
        internal void WriteTxtPinX()
        {
            m_writer.SaveValue(DGConst.TextXFormConst.TxtPinX, m_TextXForm.TxtPinX);
        }

        internal void WriteTxtPinY()
        {
            m_writer.SaveValue(DGConst.TextXFormConst.TxtPinY, m_TextXForm.TxtPinY);
        }

        internal void WriteTxtWidth()
        {
            m_writer.SaveValue(DGConst.TextXFormConst.TxtWidth, m_TextXForm.TxtWidth);
        }

        internal void WriteTxtHeight()
        {
            m_writer.SaveValue(DGConst.TextXFormConst.TxtHeight, m_TextXForm.TxtHeight);
        }

        internal void WriteTxtLocPinX()
        {
            m_writer.SaveValue(DGConst.TextXFormConst.TxtLocPinX, m_TextXForm.TxtLocPinX);
        }
        internal void WriteTxtLocPinY()
        {
            m_writer.SaveValue(DGConst.TextXFormConst.TxtLocPinY, m_TextXForm.TxtLocPinY);
        }
        internal void WriteTxtAngle()
        {
            m_writer.SaveValue(DGConst.TextXFormConst.TxtAngle, m_TextXForm.TxtAngle);
        }
        #endregion
    }
}
