using Aspose.Diagram.Themes;

namespace Aspose.Diagram
{
    /// <summary>
    /// Mapper for EffectScheme class (Vsdx).
    /// </summary>
    internal class GsLstMapperVsdx : VsdxMapper
    {
        #region Private fields
        private GsLst m_GsLst;
        #endregion

        #region Public Constructors
        public GsLstMapperVsdx(GsLst gsLst, VsdxXmlHelper xmlHelper)
            : base(gsLst.Node, xmlHelper)
        {
            m_GsLst = gsLst;
        }
        #endregion

        #region Protected methods

        protected override void ReadChildElements()
        {
            NullableString element = new NullableString();
            element.Value = "";
            while (m_vsdxXmlHelperR.ReadElement(element, Node.NodeName))//some element exist 
            {
                if (element.Value == VsdxConst.Themes.Gs)
                {
                    LoadGs();
                }

            }
        }
        

        #endregion

        #region Load

        public void LoadGs()
        {
            Gs gs = new Gs(Node);
            new GsMapperVsdx(gs, XmlHelperR).Load();
            gs.IX = this.m_GsLst.Add(gs);
        }

        #endregion Load
    }
}