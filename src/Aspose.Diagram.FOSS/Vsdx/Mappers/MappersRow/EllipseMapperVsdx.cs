namespace Aspose.Diagram
{

	/// <summary>
	/// Mapper for Ellipse class (Vsdx).
	/// </summary>
    internal class EllipseMapperVsdx : VsdxMapperRow
	{

		#region Private fields
		private Ellipse m_Ellipse;
		#endregion

		#region Public Constructors 
		public EllipseMapperVsdx(Ellipse ellipse, VsdxXmlHelper xmlHelper)
		: base(ellipse.Node, xmlHelper)
		{
			m_Ellipse = ellipse;
		}
		#endregion

		#region Protected methods
        protected override void ReadChildElements()
        {
            NullableString element = new NullableString();
            element.Value = "";
            while (m_vsdxXmlHelperR.ReadSectionElement(element, VsdxConst.Row))
            {
                if (element.Value == DGConst.GeomConst.X)
                {
                    LoadX();
                }
                else if (element.Value == DGConst.GeomConst.Y)
                {
                    LoadY();
                }
                else if (element.Value == DGConst.GeomConst.A)
                {
                    LoadA();
                }
                else if (element.Value == DGConst.GeomConst.B)
                {
                    LoadB();
                }
                else if (element.Value == DGConst.GeomConst.C)
                {
                    LoadC();
                }
                else if (element.Value == DGConst.GeomConst.D)
                {
                    LoadD();
                }

            }
        }
		

		protected override void ReadAttributes()
		{

            m_Ellipse.IX = XmlHelperR.ReadAttributeInt(DGConst.IX, m_Ellipse.IX);
            m_Ellipse.Del = XmlHelperR.ReadAttributeBool(DGConst.Del, m_Ellipse.Del);

		}

		#endregion

		#region Private methods

        #region Load
        public void LoadX()
		{
			LoadValue(m_Ellipse.X);
		}

		public void LoadY()
		{
			LoadValue(m_Ellipse.Y);
		}

		public void LoadA()
		{
			LoadValue(m_Ellipse.A);
		}

		public void LoadB()
		{
			LoadValue(m_Ellipse.B);
		}

		public void LoadC()
		{
			LoadValue(m_Ellipse.C);
		}

		public void LoadD()
		{
			LoadValue(m_Ellipse.D);
        }
        #endregion

        

        #endregion

    }
}
