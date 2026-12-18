namespace Aspose.Diagram
{
	/// <summary>
    /// Mapper for TextBlock class (Vsdx).
	/// </summary>
    internal class TextBlockMapperVsdx : VsdxMapper
	{

		#region Private fields
        private TextBlock m_TextBlock;
		#endregion

		#region Public Constructors 
        public TextBlockMapperVsdx(TextBlock textblock, VsdxXmlHelper xmlHelper)
            : base(textblock.Node, xmlHelper)
		{
            m_TextBlock = textblock;
		}
		#endregion

		#region Protected methods
        public void LoadChildElements(string value)
        {
            switch (value)
            {
                case DGConst.TextBlockConst.LeftMargin:
                    LoadLeftMargin();
                    break;
                case DGConst.TextBlockConst.RightMargin:
                    LoadRightMargin();
                    break;
                case DGConst.TextBlockConst.TopMargin:
                    LoadTopMargin();
                    break;
                case DGConst.TextBlockConst.BottomMargin:
                    LoadBottomMargin();
                    break;
                case DGConst.TextBlockConst.VerticalAlign:
                    LoadVerticalAlign();
                    break;
                case DGConst.TextBlockConst.TextBkgnd:
                    LoadTextBkgnd();
                    break;
                case DGConst.TextBlockConst.DefaultTabStop:
                    LoadDefaultTabStop();
                    break;
                case DGConst.TextBlockConst.TextDirection:
                    LoadTextDirection();
                    break;
                case DGConst.TextBlockConst.TextBkgndTrans:
                    LoadTextBkgndTrans();
                    break;
            }
        }
       

		#endregion

		#region Private methods
        #region Load
        public void LoadLeftMargin()
        {
            LoadValue(m_TextBlock.LeftMargin);
        }
        public void LoadRightMargin()
        {
            LoadValue(m_TextBlock.RightMargin);
        }
        public void LoadTopMargin()
        {
            LoadValue(m_TextBlock.TopMargin);
        }
        public void LoadBottomMargin()
        {
            LoadValue(m_TextBlock.BottomMargin);
        }
        public void LoadVerticalAlign()
        {
            LoadValue(m_TextBlock.VerticalAlign.Ufe);
            m_TextBlock.VerticalAlign.Value =
                (VerticalAlignValue)XmlHelperR.ReadAttributeInt(VsdxConst.V, ShareConst.IntDefault);

        }
        public void LoadTextBkgnd()
        {
            LoadValue(m_TextBlock.TextBkgnd);
        }
        public void LoadDefaultTabStop()
        {
            LoadValue(m_TextBlock.DefaultTabStop);
        }
        public void LoadTextDirection()
        {
            LoadValue(m_TextBlock.TextDirection.Ufe);
            m_TextBlock.TextDirection.Value =
                (TextDirectionValue)XmlHelperR.ReadAttributeInt(VsdxConst.V, ShareConst.IntDefault);

        }
        public void LoadTextBkgndTrans()
        {
            LoadValue(m_TextBlock.TextBkgndTrans);
        }

        #endregion

        

        #endregion




    }
}
