namespace Aspose.Diagram
{

	/// <summary>
	/// Mapper for ArcTo class (Vsdx).
	/// </summary>
    internal class ArcToMapperVsdx : VsdxMapperRow
	{

		#region Private fields
		private ArcTo m_ArcTo;
		#endregion

		#region Public Constructors 
		public ArcToMapperVsdx(ArcTo arcto, VsdxXmlHelper xmlHelper)
		: base(arcto.Node, xmlHelper)
		{
			m_ArcTo = arcto;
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

            }
        }

		protected override void ReadAttributes()
		{

            m_ArcTo.IX = XmlHelperR.ReadAttributeInt(DGConst.IX, m_ArcTo.IX);
            m_ArcTo.Del = XmlHelperR.ReadAttributeBool(DGConst.Del, m_ArcTo.Del);
		}


		#endregion

		#region Private methods
        #region Load
        public void LoadX()
		{
			LoadValue(m_ArcTo.X);
		}

		public void LoadY()
		{
			LoadValue(m_ArcTo.Y);
		}

		public void LoadA()
		{
			LoadValue(m_ArcTo.A);
        }
        #endregion

        

        #endregion

    }
}
