namespace Aspose.Diagram
{
	/// <summary>
    /// Mapper for XForm1DMapperXML class (Vsdx).
	/// </summary>
    internal class XForm1DMapperVsdx : VsdxMapper
	{

		#region Private fields
        private XForm1D m_XForm1D;
		#endregion

		#region Public Constructors 
        public XForm1DMapperVsdx(XForm1D xForm1D, VsdxXmlHelper xmlHelper)
            : base(xForm1D.Node, xmlHelper)
		{
            m_XForm1D = xForm1D;
		}
		#endregion

		#region Protected methods
        public void LoadChildElements(string value)
        {
            switch (value)
            {
                case DGConst.XForm1DConst.BeginX:
                    LoadBeginX();
                    break;
                case DGConst.XForm1DConst.BeginY:
                    LoadBeginY();
                    break;
                case DGConst.XForm1DConst.EndX:
                    LoadEndX();
                    break;
                case DGConst.XForm1DConst.EndY:
                    LoadEndY();
                    break;
            }
        }
        


		#endregion

		#region Private methods
        #region Load
        public void LoadBeginX()
        {
            LoadValue(m_XForm1D.BeginX);
        }
        public void LoadBeginY()
        {
            LoadValue(m_XForm1D.BeginY);
        }
        public void LoadEndX()
        {
            LoadValue(m_XForm1D.EndX);
        }
        public void LoadEndY()
        {
            LoadValue(m_XForm1D.EndY);
        }
        #endregion

        
        #endregion




    }
}
