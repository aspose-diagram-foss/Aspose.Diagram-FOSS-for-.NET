namespace Aspose.Diagram.OpenXML
{
    class ExpImage
    {
        private Image m_image;
        private XmlTextWriter m_writer;
        internal ExpImage(Image image, XmlTextWriter writer)
        {
            m_image = image;
            m_writer = writer;
        }
        internal void Write()
        {
            WriteGamma();
            WriteContrast();
            WriteBrightness();
            WriteSharpen();
            WriteBlur();
            WriteDenoise();
            WriteTransparency();
        }


        #region WriteImage
        internal void WriteGamma()
        {
            m_writer.SaveValue(DGConst.ImageConst.Gamma, m_image.Gamma);
        }
        internal void WriteContrast()
        {
            m_writer.SaveValue(DGConst.ImageConst.Contrast, m_image.Contrast);
        }
        internal void WriteBrightness()
        {
            m_writer.SaveValue(DGConst.ImageConst.Brightness, m_image.Brightness);
        }
        internal void WriteSharpen()
        {
            m_writer.SaveValue(DGConst.ImageConst.Sharpen, m_image.Sharpen);
        }
        internal void WriteBlur()
        {
            m_writer.SaveValue(DGConst.ImageConst.Blur, m_image.Blur);
        }
        internal void WriteDenoise()
        {
            m_writer.SaveValue(DGConst.ImageConst.Denoise, m_image.Denoise);
        }
        internal void WriteTransparency()
        {
            m_writer.SaveValue(DGConst.ImageConst.Transparency, m_image.Transparency);
        }
        #endregion
    }
}
