namespace Aspose.Diagram
{

	/// <summary>
	/// Mapper for NURBSTo class (Vsdx).
	/// </summary>
    internal class NURBSToMapperVsdx : VsdxMapperRow
	{

		#region Private fields
		private NURBSTo m_NURBSTo;
		#endregion

		#region Public Constructors 
		public NURBSToMapperVsdx(NURBSTo nurbsto, VsdxXmlHelper xmlHelper)
            : base(nurbsto.Node, xmlHelper)
		{
			m_NURBSTo = nurbsto;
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
                else if (element.Value == DGConst.GeomConst.E)
                {
                    LoadE();
                }
            }
        }
		

		protected override void ReadAttributes()
		{
            m_NURBSTo.IX = XmlHelperR.ReadAttributeInt(DGConst.IX, m_NURBSTo.IX);
            m_NURBSTo.Del = XmlHelperR.ReadAttributeBool(DGConst.Del, m_NURBSTo.Del);

		}


		#endregion

		#region Private methods

        #region Load
        public void LoadX()
		{
			LoadValue(m_NURBSTo.X);
		}

		public void LoadY()
		{
			LoadValue(m_NURBSTo.Y);
		}

		public void LoadA()
		{
			LoadValue(m_NURBSTo.A);
		}

		public void LoadB()
		{
			LoadValue(m_NURBSTo.B);
		}

		public void LoadC()
		{
			LoadValue(m_NURBSTo.C);
		}

		public void LoadD()
		{
			LoadValue(m_NURBSTo.D);
		}

		public void LoadE()
		{
			LoadValue(m_NURBSTo.E);
		}
		#endregion

        

        #endregion

    }
}
