namespace Aspose.Diagram
{

	/// <summary>
	/// Mapper for LineTo class (Vsdx).
	/// </summary>
    internal class LineToMapperVsdx : VsdxMapperRow
	{

		#region Private fields
		private LineTo m_LineTo;
		#endregion

		#region Public Constructors 
		public LineToMapperVsdx(LineTo lineto, VsdxXmlHelper xmlHelper)
            : base(lineto.Node, xmlHelper)
		{
			m_LineTo = lineto;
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

            }
        }
		

		protected override void ReadAttributes()
		{
            m_LineTo.IX = XmlHelperR.ReadAttributeInt(DGConst.IX, m_LineTo.IX);
            m_LineTo.Del = XmlHelperR.ReadAttributeBool(DGConst.Del, m_LineTo.Del);
		}

		#endregion

		#region Private methods

        #region Load
        public void LoadX()
		{
			LoadValue(m_LineTo.X);
		}

		public void LoadY()
		{
			LoadValue(m_LineTo.Y);
        }
        #endregion

        #endregion

    }
}
