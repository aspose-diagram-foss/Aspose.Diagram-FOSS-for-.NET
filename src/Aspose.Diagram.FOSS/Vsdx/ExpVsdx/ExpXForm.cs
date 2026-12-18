namespace Aspose.Diagram.OpenXML
{
    class ExpXForm
    {
        private XForm m_xform;
        private XmlTextWriter m_writer;
        internal ExpXForm(XForm xform, XmlTextWriter writer)
        {
            m_xform = xform;
            m_writer = writer;
        }
        internal void Write()
        {
            WritePinX();
            WritePinY();
            WriteWidth();
            WriteHeight();
            WriteLocPinX();
            WriteLocPinY();
            WriteAngle();
            WriteFlipX();
            WriteFlipY();
            WriteResizeMode();
        }
        internal void WritePinX()
        {
            if (!m_xform.SetMasterValue || m_xform.HasPinX)
            {
                m_writer.SaveValue(DGConst.XFormConst.PinX, m_xform.PinX);
            }
        }
        internal void WritePinY()
        {
            if (!m_xform.SetMasterValue || m_xform.HasPinY)
            {
                m_writer.SaveValue(DGConst.XFormConst.PinY, m_xform.PinY);
            }
        }
        internal void WriteWidth()
        {
            if (!m_xform.SetMasterValue || m_xform.HasWidth)
            {
                m_writer.SaveValue(DGConst.XFormConst.Width, m_xform.Width);
            }
        }
        internal void WriteHeight()
        {
            if (!m_xform.SetMasterValue || m_xform.HasHeight)
            {
                m_writer.SaveValue(DGConst.XFormConst.Height, m_xform.Height);
            }
        }
        internal void WriteLocPinX()
        {
            if (!m_xform.SetMasterValue || m_xform.HasLocPinX)
            {
                m_writer.SaveValue(DGConst.XFormConst.LocPinX, m_xform.LocPinX);
            }
        }
        internal void WriteLocPinY()
        {
            if (!m_xform.SetMasterValue || m_xform.HasLocPinY)
            {
                m_writer.SaveValue(DGConst.XFormConst.LocPinY, m_xform.LocPinY);
            }
        }
        internal void WriteAngle()
        {
            if (!m_xform.SetMasterValue || m_xform.HasAngle)
            {
                m_writer.SaveValue(DGConst.XFormConst.Angle, m_xform.Angle);
            }
        }
        internal void WriteFlipX()
        {
            if (!m_xform.SetMasterValue || m_xform.HasFlipX)
            {
                m_writer.SaveValue(DGConst.XFormConst.FlipX, m_xform.FlipX);
            }
        }
        internal void WriteFlipY()
        {
            if (!m_xform.SetMasterValue || m_xform.HasFlipY)
            {
                m_writer.SaveValue(DGConst.XFormConst.FlipY, m_xform.FlipY);
            }
        }
        internal void WriteResizeMode()
        {
            if (!m_xform.SetMasterValue || m_xform.HasResizeMode)
            {
                m_writer.SaveValue(DGConst.XFormConst.ResizeMode, m_xform.ResizeMode.Ufe, (int)m_xform.ResizeMode.Value);
            }
        }
    }
}
