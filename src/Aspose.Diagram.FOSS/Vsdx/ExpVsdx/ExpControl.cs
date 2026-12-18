namespace Aspose.Diagram.OpenXML
{
    class ExpControl
    {
        private Control m_control;
        private XmlTextWriter m_writer;
        internal ExpControl(Control cn, XmlTextWriter writer)
        {
            m_control = cn;
            m_writer = writer;
        }
        internal void Write()
        {
            m_writer.WriteStartElement(VsdxConst.Row);
            m_writer.WriteAttributeString(VsdxConst.N,m_control.Name);

            WriteX();
            WriteY();
            WriteXDyn();
            WriteYDyn();
            WriteXCon();
            WriteYCon();
            WriteCanGlue();
            WritePrompt();
            m_writer.WriteEndElement();

        }
        internal void WriteX()
        {
            m_writer.SaveValue(DGConst.ControlConst.X, m_control.X);
        }
        internal void WriteY()
        {
            m_writer.SaveValue(DGConst.ControlConst.Y, m_control.Y);
        }
        internal void WriteXDyn()
        {
            m_writer.SaveValue(DGConst.ControlConst.XDyn, m_control.XDyn);
        }
        internal void WriteYDyn()
        {
            m_writer.SaveValue(DGConst.ControlConst.YDyn, m_control.YDyn);
        }

        internal void WriteXCon()
        {
            m_writer.SaveValue(DGConst.ControlConst.XCon, m_control.XCon.Ufe, (int)m_control.XCon.Value);
        }

        internal void WriteYCon()
        {
            m_writer.SaveValue(DGConst.ControlConst.YCon, m_control.YCon.Ufe, (int)m_control.YCon.Value);
        }
        internal void WriteCanGlue()
        {
            m_writer.SaveValue(DGConst.ControlConst.CanGlue, m_control.CanGlue);
        }
        internal void WritePrompt()
        {
            m_writer.SaveValue(DGConst.ControlConst.Prompt, m_control.Prompt);
        }
    }
}
