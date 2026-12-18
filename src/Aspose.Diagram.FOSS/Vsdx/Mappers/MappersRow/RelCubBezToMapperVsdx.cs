namespace Aspose.Diagram
{

	/// <summary>
    /// Mapper for RelCubBezTo class (Vsdx).
	/// </summary>
    internal class RelCubBezToMapperVsdx : VsdxMapperRow
	{

		#region Private fields
        private RelCubBezTo m_RelCubBezTo;
		#endregion

		#region Public Constructors 
        public RelCubBezToMapperVsdx(RelCubBezTo relCubBezTo, VsdxXmlHelper xmlHelper)
            : base(relCubBezTo.Node, xmlHelper)
		{
            m_RelCubBezTo = relCubBezTo;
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

            m_RelCubBezTo.IX = XmlHelperR.ReadAttributeInt(DGConst.IX, m_RelCubBezTo.IX);
            m_RelCubBezTo.Del = XmlHelperR.ReadAttributeBool(DGConst.Del, m_RelCubBezTo.Del);

		}

		#endregion

		#region Private methods

        #region Load
        public void LoadX()
		{
			LoadValue(m_RelCubBezTo.X);
		}

		public void LoadY()
		{
			LoadValue(m_RelCubBezTo.Y);
		}

		public void LoadA()
		{
			LoadValue(m_RelCubBezTo.A);
		}

		public void LoadB()
		{
			LoadValue(m_RelCubBezTo.B);
		}

		public void LoadC()
		{
			LoadValue(m_RelCubBezTo.C);
		}

		public void LoadD()
		{
			LoadValue(m_RelCubBezTo.D);
        }
        #endregion

        #endregion

    }
}
