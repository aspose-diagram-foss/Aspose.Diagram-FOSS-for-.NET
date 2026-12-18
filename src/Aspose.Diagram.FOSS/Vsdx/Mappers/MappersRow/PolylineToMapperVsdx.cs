namespace Aspose.Diagram
{

	/// <summary>
	/// Mapper for PolylineTo class (Vsdx).
	/// </summary>
    internal class PolylineToMapperVsdx : VsdxMapperRow
	{

		#region Private fields
		private PolylineTo m_PolylineTo;
		#endregion

		#region Public Constructors 
		public PolylineToMapperVsdx(PolylineTo polylineto, VsdxXmlHelper xmlHelper)
            : base(polylineto.Node, xmlHelper)
		{
			m_PolylineTo = polylineto;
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

            m_PolylineTo.IX = XmlHelperR.ReadAttributeInt(DGConst.IX, m_PolylineTo.IX);
            m_PolylineTo.Del = XmlHelperR.ReadAttributeBool(DGConst.Del, m_PolylineTo.Del);

		}

		#endregion

		#region Private methods

        #region Load
        public void LoadX()
		{
			LoadValue(m_PolylineTo.X);
		}

		public void LoadY()
		{
			LoadValue(m_PolylineTo.Y);
		}

		public void LoadA()
		{
			LoadValue(m_PolylineTo.A);
        }
        #endregion

        

        #endregion

    }
}
