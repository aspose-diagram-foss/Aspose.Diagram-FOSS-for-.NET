namespace Aspose.Diagram
{

	/// <summary>
	/// Mapper for PrintProps class (Vsdx).
	/// </summary>
	internal class PrintPropsMapperVsdx : VsdxMapper
	{

		#region Private fields
		private PrintProps m_PrintProps;
		#endregion

		#region Public Constructors 
        public PrintPropsMapperVsdx(PrintProps printprops, VsdxXmlHelper xmlHelper)
            : base(printprops.Node, xmlHelper)
		{
			m_PrintProps = printprops;
		}
		#endregion

		#region Protected methods
        public void LoadChildElements(string value)
        {
            switch (value)
            {
                case DGConst.PrintPropsConst.PageLeftMargin:
                    LoadPageLeftMargin();
                    break;
                case DGConst.PrintPropsConst.PageRightMargin:
                    LoadPageRightMargin();
                    break;
                case DGConst.PrintPropsConst.PageTopMargin:
                    LoadPageTopMargin();
                    break;
                case DGConst.PrintPropsConst.PageBottomMargin:
                    LoadPageBottomMargin();
                    break;
                case DGConst.PrintPropsConst.ScaleX:
                    LoadScaleX();
                    break;
                case DGConst.PrintPropsConst.ScaleY:
                    LoadScaleY();
                    break;
                case DGConst.PrintPropsConst.PagesX:
                    LoadPagesX();
                    break;
                case DGConst.PrintPropsConst.PagesY:
                    LoadPagesY();
                    break;
                case DGConst.PrintPropsConst.CenterX:
                    LoadCenterX();
                    break;
                case DGConst.PrintPropsConst.CenterY:
                    LoadCenterY();
                    break;
                case DGConst.PrintPropsConst.OnPage:
                    LoadOnPage();
                    break;
                case DGConst.PrintPropsConst.PrintGrid:
                    LoadPrintGrid();
                    break;
                case DGConst.PrintPropsConst.PrintPageOrientation:
                    LoadPrintPageOrientation();
                    break;
                case DGConst.PrintPropsConst.PaperKind:
                    LoadPaperKind();
                    break;
                case DGConst.PrintPropsConst.PaperSource:
                    LoadPaperSource();
                    break;
                 
            }
        }

		

		#endregion

		#region Private methods

        #region Load
        public void LoadPageLeftMargin()
		{
			LoadValue(m_PrintProps.PageLeftMargin);
		}

		public void LoadPageRightMargin()
		{
			LoadValue(m_PrintProps.PageRightMargin);
		}

		public void LoadPageTopMargin()
		{
			LoadValue(m_PrintProps.PageTopMargin);
		}

		public void LoadPageBottomMargin()
		{
			LoadValue(m_PrintProps.PageBottomMargin);
		}

		public void LoadScaleX()
		{
			LoadValue(m_PrintProps.ScaleX);
		}

		public void LoadScaleY()
		{
			LoadValue(m_PrintProps.ScaleY);
		}

		public void LoadPagesX()
		{
			LoadValue(m_PrintProps.PagesX);
		}

		public void LoadPagesY()
		{
			LoadValue(m_PrintProps.PagesY);
		}

		public void LoadCenterX()
		{
			LoadValue(m_PrintProps.CenterX);
		}

		public void LoadCenterY()
		{
			LoadValue(m_PrintProps.CenterY);
		}

		public void LoadOnPage()
		{
			LoadValue(m_PrintProps.OnPage);
		}

		public void LoadPrintGrid()
		{
			LoadValue(m_PrintProps.PrintGrid);
		}

		public void LoadPrintPageOrientation()
		{
			LoadValue(m_PrintProps.PrintPageOrientation.Ufe);

            m_PrintProps.PrintPageOrientation.setPrintPageOrientationValue((PrintPageOrientationValue)XmlHelperR.ReadAttributeInt(VsdxConst.V, ShareConst.IntDefault));
 
		}

		public void LoadPaperKind()
		{
			LoadValue(m_PrintProps.PaperKind);
		}

		public void LoadPaperSource()
		{
			LoadValue(m_PrintProps.PaperSource);
		}
		#endregion

        


        #endregion

    }
}
