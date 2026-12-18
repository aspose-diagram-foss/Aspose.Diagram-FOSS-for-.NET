namespace Aspose.Diagram
{

    /// <summary>
    /// Mapper for Para class (Vsdx).
    /// </summary>
    internal class GradientStopsMapperVsdx : VsdxMapperSection
    {

        #region Private fields
        private GradientStopCollection m_Stops;
        private GradientStop m_stop;
        #endregion

        #region Public Constructors
        public GradientStopsMapperVsdx(Node parentNode,
            GradientStopCollection stops, VsdxXmlHelper xmlHelper)
            : base(parentNode, xmlHelper)
        {
            m_Stops = stops;
        }
        #endregion

        #region Protected methods
        protected override void ReadChildElements()
        {
            NullableString element = new NullableString();
            element.Value = "";
            while (m_vsdxXmlHelperR.ReadSectionElement(element, VsdxConst.Section))
            {
                switch (element.Value)
                {
                    case VsdxConst.Row:
                        NewGradientStop();
                        break;
                    case DGConst.GradientStopConst.GradientStopColor:
                        LoadGradientStopColor();
                        break;
                    case DGConst.GradientStopConst.GradientStopColorTrans:
                        LoadGradientStopColorTrans();
                        break;
                    case DGConst.GradientStopConst.GradientStopPosition:
                        LoadGradientStopPosition();
                        break;
                }

            }
        }
        

       

        #endregion

        #region Private methods
        #region Load

        public void NewGradientStop()
        {
            int ix = XmlHelperR.ReadAttributeInt(DGConst.IX, ShareConst.IntDefault);

            if (m_Stops.IsExist(ix))
                m_stop = m_Stops[ix];
            else
            {
                m_stop = new GradientStop(this.Node);
                m_stop.IX = ix;
                m_Stops.Add(m_stop);
            }
        }

        public void LoadGradientStopColor()
        {
            LoadValue(m_stop.Color);
        }

        public void LoadGradientStopColorTrans()
        {
            LoadValue(m_stop.Transparency);
        }

        public void LoadGradientStopPosition()
        {
            LoadValue(m_stop.Position);
        }

        #endregion

        #endregion

    }
}
