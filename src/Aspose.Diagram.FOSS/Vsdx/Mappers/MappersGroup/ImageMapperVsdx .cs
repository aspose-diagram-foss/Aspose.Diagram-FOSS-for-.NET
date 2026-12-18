namespace Aspose.Diagram
{
	/// <summary>
    /// Mapper for Image class (Vsdx).
	/// </summary>
    internal class ImageMapperVsdx : VsdxMapper
	{

		#region Private fields
        private Image m_Image;
		#endregion

		#region Public Constructors 
        public ImageMapperVsdx(Image image, VsdxXmlHelper xmlHelper)
            : base(image.Node, xmlHelper)
		{
            m_Image = image;
		}
		#endregion

		#region Protected methods
        public void LoadChildElements(string value)
        {
            switch (value)
            {
                case DGConst.ImageConst.Gamma:
                    LoadGamma();
                    break;
                case DGConst.ImageConst.Contrast:
                    LoadContrast();
                    break;
                case DGConst.ImageConst.Brightness:
                    LoadBrightness();
                    break;
                case DGConst.ImageConst.Sharpen:
                    LoadSharpen();
                    break;
                case DGConst.ImageConst.Blur:
                    LoadBlur();
                    break;
                case DGConst.ImageConst.Denoise:
                    LoadDenoise();
                    break;
                case DGConst.ImageConst.Transparency:
                    LoadTransparency();
                    break;
            }
        }
        

        

		#endregion

		#region Private methods

        #region Load
        public void LoadGamma()
        {
            LoadValue(m_Image.Gamma);
        }

        public void LoadContrast()
        {
            LoadValue(m_Image.Contrast);
        }

        public void LoadBrightness()
        {
            LoadValue(m_Image.Brightness);
        }

        public void LoadSharpen()
        {
            LoadValue(m_Image.Sharpen);
        }

        public void LoadBlur()
        {
            LoadValue(m_Image.Blur);
        }

        public void LoadDenoise()
        {
            LoadValue(m_Image.Denoise);
        }

        public void LoadTransparency()
        {
            LoadValue(m_Image.Transparency);
        }
        #endregion

        

        #endregion




    }
}
