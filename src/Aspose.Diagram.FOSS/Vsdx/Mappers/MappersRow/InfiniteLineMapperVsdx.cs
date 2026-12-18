namespace Aspose.Diagram
{

	/// <summary>
	/// Mapper for InfiniteLine class (Vsdx).
	/// </summary>
    internal class InfiniteLineMapperVsdx : VsdxMapperRow
	{

		#region Private fields
		private InfiniteLine m_InfiniteLine;
		#endregion

		#region Public Constructors 
		public InfiniteLineMapperVsdx(InfiniteLine infiniteline, VsdxXmlHelper xmlHelper)
		: base(infiniteline.Node, xmlHelper)
		{
			m_InfiniteLine = infiniteline;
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
            m_InfiniteLine.IX = XmlHelperR.ReadAttributeInt(DGConst.IX, m_InfiniteLine.IX);
            m_InfiniteLine.Del = XmlHelperR.ReadAttributeBool(DGConst.Del, m_InfiniteLine.Del);

		}

       
		#endregion

		#region Private methods

        #region Load
        public void LoadX()
		{
			LoadValue(m_InfiniteLine.X);
		}

		public void LoadY()
		{
			LoadValue(m_InfiniteLine.Y);
		}

		public void LoadA()
		{
			LoadValue(m_InfiniteLine.A);
		}

		public void LoadB()
		{
			LoadValue(m_InfiniteLine.B);
        }
        #endregion

        
        #endregion

    }
}
