namespace Aspose.Diagram
{

	/// <summary>
	/// Mapper for Layer class (Vsdx).
	/// </summary>
	internal class LayersMapperVsdx : VsdxMapperSection
	{

		#region Private fields
		private Layer m_Layer;
        private LayerCollection m_Layers;
		#endregion

		#region Public Constructors 
        public LayersMapperVsdx(Node parentNode,
            LayerCollection layers, VsdxXmlHelper xmlHelper)
            : base(parentNode, xmlHelper)
		{
			m_Layers = layers;
		}
		#endregion

		#region Protected methods
        protected override void ReadChildElements()
        {
            NullableString element = new NullableString();
            element.Value = "";
            while (m_vsdxXmlHelperR.ReadSectionElement(element, VsdxConst.Section))//some element exist 
            {
                if (element.Value == VsdxConst.Row)
                {
                    NewLayer();
                }
                else if (element.Value == DGConst.LayerConst.Name)
                {
                    LoadName();
                }
                else if (element.Value == DGConst.LayerConst.Color)
                {
                    LoadColor();
                }
                else if (element.Value == DGConst.LayerConst.Status)
                {
                    LoadStatus();
                }
                else if (element.Value == DGConst.LayerConst.Visible)
                {
                    LoadVisible();
                }
                else if (element.Value == DGConst.LayerConst.Print)
                {
                    LoadPrint();
                }
                else if (element.Value == DGConst.LayerConst.Active)
                {
                    LoadActive();
                }
                else if (element.Value == DGConst.LayerConst.Lock)
                {
                    LoadLock();
                }
                else if (element.Value == DGConst.LayerConst.Snap)
                {
                    LoadSnap();
                }
                else if (element.Value == DGConst.LayerConst.Glue)
                {
                    LoadGlue();
                }
                else if (element.Value == DGConst.LayerConst.NameUniv)
                {
                    LoadNameUniv();
                }
                else if (element.Value == DGConst.LayerConst.ColorTrans)
                {
                    LoadColorTrans();
                }
            }
        }
		

		#endregion

		#region Private methods

        #region Load

        public void NewLayer()
        {
            m_Layer = new Layer(this.Node);
            m_Layer.IX = XmlHelperR.ReadAttributeInt(DGConst.IX, ShareConst.IntDefault);
            m_Layers.Add(m_Layer);
        }

        public void LoadName()
		{
			LoadValue(m_Layer.Name);
		}

		public void LoadColor()
		{
			LoadValue(m_Layer.Color);
		}

		public void LoadStatus()
		{
            LoadValue(m_Layer.Status);
		}

		public void LoadVisible()
		{
			LoadValue(m_Layer.Visible);
		}

		public void LoadPrint()
		{
			LoadValue(m_Layer.Print);
		}

		public void LoadActive()
		{
			LoadValue(m_Layer.Active);
		}

		public void LoadLock()
		{
			LoadValue(m_Layer.Lock);
		}

		public void LoadSnap()
		{
			LoadValue(m_Layer.Snap);
		}

		public void LoadGlue()
		{
			LoadValue(m_Layer.Glue);
		}

		public void LoadNameUniv()
		{
			LoadValue(m_Layer.NameUniv);
		}

		public void LoadColorTrans()
		{
			LoadValue(m_Layer.ColorTrans);
		}
		#endregion

        


        #endregion

    }
}
