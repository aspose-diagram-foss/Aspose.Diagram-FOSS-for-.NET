namespace Aspose.Diagram.OpenXML
{
    class ExpDocProps
    {
        private DocProps m_docProps;
        private XmlTextWriter m_writer;
        internal ExpDocProps(DocProps doc, XmlTextWriter writer)
        {
            m_docProps = doc;
            m_writer = writer;
        }
        internal void Write()
        {
            WriteOutputFormat();
            WriteLockPreview();
            WriteAddMarkup();
            WriteViewMarkup();
            WritePreviewQuality();
            WritePreviewScope();
            WriteDocLangID();
        }
        internal void WriteOutputFormat()
        {
            m_writer.SaveValue(DGConst.DocPropsConst.OutputFormat, m_docProps.OutputFormat.Ufe,(int)m_docProps.OutputFormat.Value);
        }
        internal void WriteLockPreview()
        {
            m_writer.SaveValue(DGConst.DocPropsConst.LockPreview, m_docProps.LockPreview);
        }
        internal void WriteAddMarkup()
        {
            m_writer.SaveValue(DGConst.DocPropsConst.AddMarkup, m_docProps.AddMarkup);
        }
        internal void WriteViewMarkup()
        {
            m_writer.SaveValue(DGConst.DocPropsConst.ViewMarkup, m_docProps.ViewMarkup);
        }
        internal void WritePreviewQuality()
        {
            m_writer.SaveValue(DGConst.DocPropsConst.PreviewQuality, m_docProps.PreviewQuality);
        }
        internal void WritePreviewScope()
        {
            m_writer.SaveValue(DGConst.DocPropsConst.PreviewScope, m_docProps.PreviewScope.Ufe, (int)m_docProps.PreviewScope.Value);
        }
        internal void WriteDocLangID()
        {
            m_writer.SaveValue(DGConst.DocPropsConst.DocLangID, VsdxUtils.CultureNameFromLangID(m_docProps.DocLangID.Value));
        }
    }
}
