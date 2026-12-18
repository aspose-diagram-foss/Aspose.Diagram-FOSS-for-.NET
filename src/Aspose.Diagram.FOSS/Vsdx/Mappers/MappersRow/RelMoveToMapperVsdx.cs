namespace Aspose.Diagram
{

	/// <summary>
	/// Mapper for RelMoveTo class (Vsdx).
	/// </summary>
	internal class RelMoveToMapperVsdx : VsdxMapperRow
	{

		#region Private fields
		private RelMoveTo m_MoveTo;
		#endregion

		#region Public Constructors 
        public RelMoveToMapperVsdx(RelMoveTo moveto, VsdxXmlHelper xmlHelper)
            : base(moveto.Node, xmlHelper)
		{
			m_MoveTo = moveto;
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

            m_MoveTo.IX = XmlHelperR.ReadAttributeInt(DGConst.IX, m_MoveTo.IX);
            m_MoveTo.Del = XmlHelperR.ReadAttributeBool(DGConst.Del, m_MoveTo.Del);

		}

        
		#endregion

		#region Private methods

        #region Load
        public void LoadX()
		{
			LoadValue(m_MoveTo.X);
		}

        public void LoadY()
		{
			LoadValue(m_MoveTo.Y);
        }
        #endregion

       

        #endregion

    }
}
