namespace Aspose.Diagram
{

	/// <summary>
	/// Mapper for RelQuadBezTo class (Vsdx).
	/// </summary>
    internal class RelQuadBezToMapperVsdx : VsdxMapperRow
	{

		#region Private fields
        private RelQuadBezTo m_RelQuadBezTo;
		#endregion

		#region Public Constructors 
        public RelQuadBezToMapperVsdx(RelQuadBezTo relQuadBezTo, VsdxXmlHelper xmlHelper)
            : base(relQuadBezTo.Node, xmlHelper)
		{
            m_RelQuadBezTo = relQuadBezTo;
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
            }
        }
		

		protected override void ReadAttributes()
		{

            m_RelQuadBezTo.IX = XmlHelperR.ReadAttributeInt(DGConst.IX, m_RelQuadBezTo.IX);
            m_RelQuadBezTo.Del = XmlHelperR.ReadAttributeBool(DGConst.Del, m_RelQuadBezTo.Del);

		}

		#endregion

		#region Private methods

        #region Load
        public void LoadX()
		{
			LoadValue(m_RelQuadBezTo.X);
		}

		public void LoadY()
		{
			LoadValue(m_RelQuadBezTo.Y);
		}

		public void LoadA()
		{
			LoadValue(m_RelQuadBezTo.A);
		}

		public void LoadB()
		{
			LoadValue(m_RelQuadBezTo.B);
		}

        #endregion

        

        #endregion

    }
}
