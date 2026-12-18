namespace Aspose.Diagram
{
	/// <summary>
    /// Mapper for DocumentProperty class (XML).
	/// </summary>
    internal class XFormMapperVsdx : VsdxMapper
	{

		#region Private fields
        private XForm m_xForm;
		#endregion

		#region Public Constructors 
        public XFormMapperVsdx(XForm xForm, VsdxXmlHelper xmlHelper)
            : base(xForm.Node, xmlHelper)
		{
            m_xForm = xForm;
		}
		#endregion

		#region Protected methods
        public void LoadChildElements(string value)
        {
            switch (value)
            {
                case DGConst.XFormConst.PinX:
                    LoadPinX();
                    break;
                case DGConst.XFormConst.PinY:
                    LoadPinY();
                    break;
                case DGConst.XFormConst.Width:
                    LoadWidth();
                    break;
                case DGConst.XFormConst.Height:
                    LoadHeight();
                    break;
                case DGConst.XFormConst.LocPinX:
                    LoadLocPinX();
                    break;
                case DGConst.XFormConst.LocPinY:
                    LoadLocPinY();
                    break;
                case DGConst.XFormConst.Angle:
                    LoadAngle();
                    break;
                case DGConst.XFormConst.FlipX:
                    LoadFlipX();
                    break;
                case DGConst.XFormConst.FlipY:
                    LoadFlipY();
                    break;
                case DGConst.XFormConst.ResizeMode:
                    LoadResizeMode();
                    break;
              
            }
        }
        

		#endregion

		#region Private methods

        #region Load
        public void LoadPinX()
        {
            this.m_xForm.HasPinX = true;
            LoadValue(m_xForm.PinX);
        }
        public void LoadPinY()
        {
            this.m_xForm.HasPinY = true;
            LoadValue(m_xForm.PinY);
        }
        public void LoadWidth()
        {
            this.m_xForm.HasWidth = true;
            LoadValue(m_xForm.Width);
        }
        public void LoadHeight()
        {
            this.m_xForm.HasHeight = true;
            LoadValue(m_xForm.Height);
        }
        public void LoadLocPinX()
        {
            this.m_xForm.HasLocPinX = true;
            LoadValue(m_xForm.LocPinX);
        }
        public void LoadLocPinY()
        {
            this.m_xForm.HasLocPinY = true;
            LoadValue(m_xForm.LocPinY);
        }
        public void LoadAngle()
        {
            this.m_xForm.HasAngle = true;
            LoadValue(m_xForm.Angle);
        }
        public void LoadFlipX()
        {
            this.m_xForm.HasFlipX = true;
            LoadValue(m_xForm.FlipX);
        }
        public void LoadFlipY()
        {
            this.m_xForm.HasLocPinY = true;
            LoadValue(m_xForm.FlipY);
        }
        public void LoadResizeMode()
        {
            this.m_xForm.HasResizeMode = true;
            LoadValue(m_xForm.ResizeMode.Ufe);
            m_xForm.ResizeMode.Value =
                (ResizeModeValue)XmlHelperR.ReadAttributeInt(VsdxConst.V, ShareConst.IntDefault);
        }
        #endregion

        
        #endregion

    }
}
