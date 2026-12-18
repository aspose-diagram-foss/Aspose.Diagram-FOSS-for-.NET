using Aspose.Diagram.Themes;
namespace Aspose.Diagram
{
    /// <summary>
    /// Mapper for EffectScheme class (Vsdx).
    /// </summary>
    internal class EffectSchemeMapperVsdx : VsdxMapper
    {
        #region Private fields
        private EffectScheme m_effectScheme;
        #endregion

        #region Public Constructors
        public EffectSchemeMapperVsdx(EffectScheme effectScheme, VsdxXmlHelper xmlHelper)
            : base(effectScheme.Node, xmlHelper)
        {
            m_effectScheme = effectScheme;
        }
        #endregion

        #region Protected methods

        protected override void ReadAttributes()
        {
            m_effectScheme.Name = XmlHelperR.ReadAttribute(VsdxConst.Themes.Name, m_effectScheme.Name);
        }
        protected override void ReadChildElements()
        {
            NullableString element = new NullableString();
            element.Value = "";
            while (m_vsdxXmlHelperR.ReadElement(element, Node.NodeName))//some element exist 
            {
                if (element.Value == VsdxConst.Themes.FillStyleLst)
                {
                    LoadFillStyleLst();
                }
                else if (element.Value == VsdxConst.Themes.LineStyleLst)
                {
                    LoadLineStyleLst();
                }
                else if (element.Value == VsdxConst.Themes.EffectStyleLst)
                {
                    LoadEffectStyleLst();
                }
                else if (element.Value == VsdxConst.Themes.BgFillStyleLst)
                {
                    LoadBgFillStyleLst();
                }
            
            }
        }
        

        #endregion

        #region Load

        public void LoadFillStyleLst()
        {
            new FillStyleLstMapperVsdx(m_effectScheme.FillStyleLst, XmlHelperR).Load();
        }

        public void LoadBgFillStyleLst()
        {
            new FillStyleLstMapperVsdx(m_effectScheme.BgFillStyleLst, XmlHelperR).Load();
        }

        public void LoadLineStyleLst()
        {
            new LineStyleLstMapperVsdx(m_effectScheme.LineStyleLst, XmlHelperR).Load();
        }

        public void LoadEffectStyleLst()
        {
            new EffectStyleLstMapperVsdx(m_effectScheme.EffectStyleLst, XmlHelperR).Load();
        }

        #endregion Load 
    }
}