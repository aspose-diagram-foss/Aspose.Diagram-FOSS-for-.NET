namespace Aspose.Diagram
{
	/// <summary>
    /// Mapper for RulerGrid class (Vsdx).
	/// </summary>
    internal class RulerGridMapperVsdx : VsdxMapper
	{

		#region Private fields
        private RulerGrid m_RulerGrid;
		#endregion

		#region Public Constructors 
        public RulerGridMapperVsdx(RulerGrid rulerGrid, VsdxXmlHelper xmlHelper)
            : base(rulerGrid.Node, xmlHelper)
		{
            m_RulerGrid = rulerGrid;
		}
		#endregion

		#region Protected methods
        public void LoadChildElements(string value)
        {
            switch (value)
            {
                case DGConst.RulerGridConst.XRulerDensity:
                    LoadXRulerDensity();
                    break;
                case DGConst.RulerGridConst.YRulerDensity:
                    LoadYRulerDensity();
                    break;
                case DGConst.RulerGridConst.XRulerOrigin:
                    LoadXRulerOrigin();
                    break;
                case DGConst.RulerGridConst.YRulerOrigin:
                    LoadYRulerOrigin();
                    break;
                case DGConst.RulerGridConst.XGridDensity:
                    LoadXGridDensity();
                    break;
                case DGConst.RulerGridConst.YGridDensity:
                    LoadYGridDensity();
                    break;
                case DGConst.RulerGridConst.XGridSpacing:
                    LoadXGridSpacing();
                    break;
                case DGConst.RulerGridConst.YGridSpacing:
                    LoadYGridSpacing();
                    break;
                case DGConst.RulerGridConst.XGridOrigin:
                    LoadXGridOrigin();
                    break;
                case DGConst.RulerGridConst.YGridOrigin:
                    LoadYGridOrigin();
                    break;
            }
        }
        
		#endregion

		#region Private methods
        #region Load
        public void LoadXRulerDensity()
        {
            LoadValue(m_RulerGrid.XRulerDensity.Ufe);
            m_RulerGrid.XRulerDensity.Value =
                (RulerDensityValue)XmlHelperR.ReadAttributeInt(VsdxConst.V, ShareConst.IntDefault);

        }

        public void LoadYRulerDensity()
        {
            LoadValue(m_RulerGrid.YRulerDensity.Ufe);
            m_RulerGrid.YRulerDensity.Value =
                (RulerDensityValue)XmlHelperR.ReadAttributeInt(VsdxConst.V, ShareConst.IntDefault);
        }

        public void LoadXRulerOrigin()
        {
            LoadValue(m_RulerGrid.XRulerOrigin);
        }

        public void LoadYRulerOrigin()
        {
            LoadValue(m_RulerGrid.YRulerOrigin);
        }

        public void LoadXGridDensity()
        {
            LoadValue(m_RulerGrid.XGridDensity.Ufe);
            m_RulerGrid.XGridDensity.Value =
                (GridDensityValue)XmlHelperR.ReadAttributeInt(VsdxConst.V, ShareConst.IntDefault);

        }

        public void LoadYGridDensity()
        {
            LoadValue(m_RulerGrid.YGridDensity.Ufe);
            m_RulerGrid.YGridDensity.Value =
                (GridDensityValue)XmlHelperR.ReadAttributeInt(VsdxConst.V, ShareConst.IntDefault);

        }

        public void LoadXGridSpacing()
        {
            LoadValue(m_RulerGrid.XGridSpacing);
        }

        public void LoadYGridSpacing()
        {
            LoadValue(m_RulerGrid.YGridSpacing);
        }

        public void LoadXGridOrigin()
        {
            LoadValue(m_RulerGrid.XGridOrigin);
        }

        public void LoadYGridOrigin()
        {
            LoadValue(m_RulerGrid.YGridOrigin);
        }
        #endregion

        #endregion




    }
}
