namespace Aspose.Diagram
{

	/// <summary>
	/// Mapper for EllipticalArcTo class (Vsdx).
	/// </summary>
    internal class EllipticalArcToMapperVsdx : VsdxMapperRow
	{

		#region Private fields
		private EllipticalArcTo m_EllipticalArcTo;
		#endregion

		#region Public Constructors 
		public EllipticalArcToMapperVsdx(EllipticalArcTo ellipticalarcto, VsdxXmlHelper xmlHelper)
		: base(ellipticalarcto.Node, xmlHelper)
		{
			m_EllipticalArcTo = ellipticalarcto;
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

            m_EllipticalArcTo.IX = XmlHelperR.ReadAttributeInt(DGConst.IX, m_EllipticalArcTo.IX);
            m_EllipticalArcTo.Del = XmlHelperR.ReadAttributeBool(DGConst.Del, m_EllipticalArcTo.Del);

		}

       
		#endregion

		#region Private methods

        #region Load
        public void LoadX()
		{
			LoadValue(m_EllipticalArcTo.X);
		}

		public void LoadY()
		{
			LoadValue(m_EllipticalArcTo.Y);
		}

		public void LoadA()
		{
			LoadValue(m_EllipticalArcTo.A);
		}

		public void LoadB()
		{
			LoadValue(m_EllipticalArcTo.B);
		}

		public void LoadC()
		{
			LoadValue(m_EllipticalArcTo.C);
		}

		public void LoadD()
		{
			LoadValue(m_EllipticalArcTo.D);
        }
        #endregion

        
        #endregion

    }
}
