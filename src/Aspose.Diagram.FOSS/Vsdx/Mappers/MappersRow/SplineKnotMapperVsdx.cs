namespace Aspose.Diagram
{

	/// <summary>
	/// Mapper for SplineKnot class (Vsdx).
	/// </summary>
    internal class SplineKnotMapperVsdx : VsdxMapperRow
	{

		#region Private fields
		private SplineKnot m_SplineKnot;
		#endregion

		#region Public Constructors 
		public SplineKnotMapperVsdx(SplineKnot splineknot, VsdxXmlHelper xmlHelper)
            : base(splineknot.Node, xmlHelper)
		{
			m_SplineKnot = splineknot;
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
            m_SplineKnot.IX = XmlHelperR.ReadAttributeInt(DGConst.IX, m_SplineKnot.IX);
            m_SplineKnot.Del = XmlHelperR.ReadAttributeBool(DGConst.Del, m_SplineKnot.Del);

		}

        

		#endregion

		#region Private methods

        #region Load
        public void LoadX()
		{
			LoadValue(m_SplineKnot.X);
		}

		public void LoadY()
		{
			LoadValue(m_SplineKnot.Y);
		}

		public void LoadA()
		{
			LoadValue(m_SplineKnot.A);
        }
        #endregion


        #endregion

    }
}
