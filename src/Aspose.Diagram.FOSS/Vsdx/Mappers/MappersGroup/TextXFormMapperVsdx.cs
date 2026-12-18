namespace Aspose.Diagram
{
	/// <summary>
    /// Mapper for TextXForm class (XML).
	/// </summary>
    internal class TextXFormMapperVsdx : VsdxMapper
	{

		#region Private fields
        private TextXForm m_TextXForm;
		#endregion

		#region Public Constructors 
        public TextXFormMapperVsdx(TextXForm textXForm, VsdxXmlHelper xmlHelper)
            : base(textXForm.Node, xmlHelper)
		{
            m_TextXForm = textXForm;
		}
		#endregion

		#region Protected methods
        public void LoadChildElements(string value)
        {
            switch (value)
            {
                case DGConst.TextXFormConst.TxtPinX:
                    LoadTxtPinX();
                    break;
                case DGConst.TextXFormConst.TxtPinY:
                    LoadTxtPinY();
                    break;
                case DGConst.TextXFormConst.TxtWidth:
                    LoadTxtWidth();
                    break;
                case DGConst.TextXFormConst.TxtHeight:
                    LoadTxtHeight();
                    break;
                case DGConst.TextXFormConst.TxtLocPinX:
                    LoadTxtLocPinX();
                    break;
                case DGConst.TextXFormConst.TxtLocPinY:
                    LoadTxtLocPinY();
                    break;
                case DGConst.TextXFormConst.TxtAngle:
                    LoadTxtAngle();
                    break;
            }
        }
        

		#endregion

		#region Private methods
        #region Load
        public void LoadTxtPinX()
        {
            LoadValue(m_TextXForm.TxtPinX);
        }
        public void LoadTxtPinY()
        {
            LoadValue(m_TextXForm.TxtPinY);
        }
        public void LoadTxtWidth()
        {
            LoadValue(m_TextXForm.TxtWidth);
        }
        public void LoadTxtHeight()
        {
            LoadValue(m_TextXForm.TxtHeight);
        }
        public void LoadTxtLocPinX()
        {
            LoadValue(m_TextXForm.TxtLocPinX);
        }
        public void LoadTxtLocPinY()
        {
            LoadValue(m_TextXForm.TxtLocPinY);
        }
        public void LoadTxtAngle()
        {
            LoadValue(m_TextXForm.TxtAngle);
        }
        #endregion

        

        #endregion




    }
}
