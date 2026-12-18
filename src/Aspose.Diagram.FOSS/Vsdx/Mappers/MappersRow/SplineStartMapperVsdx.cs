namespace Aspose.Diagram
{

	/// <summary>
	/// Mapper for SplineStart class (Vsdx).
	/// </summary>
    internal class SplineStartMapperVsdx : VsdxMapperRow
	{

		#region Private fields
		private SplineStart m_SplineStart;
		#endregion

		#region Public Constructors 
		public SplineStartMapperVsdx(SplineStart splinestart, VsdxXmlHelper xmlHelper)
            : base(splinestart.Node, xmlHelper)
		{
			m_SplineStart = splinestart;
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

            m_SplineStart.IX = XmlHelperR.ReadAttributeInt(DGConst.IX, m_SplineStart.IX);
            m_SplineStart.Del = XmlHelperR.ReadAttributeBool(DGConst.Del, m_SplineStart.Del);

		}

        
		#endregion

		#region Private methods

        #region Load
        public void LoadX()
		{
			LoadValue(m_SplineStart.X);
		}

		public void LoadY()
		{
			LoadValue(m_SplineStart.Y);
		}

		public void LoadA()
		{
			LoadValue(m_SplineStart.A);
		}

		public void LoadB()
		{
			LoadValue(m_SplineStart.B);
		}

		public void LoadC()
		{
			LoadValue(m_SplineStart.C);
		}

		public void LoadD()
		{
			LoadValue(m_SplineStart.D);
        }
        #endregion


        #endregion

    }
}
