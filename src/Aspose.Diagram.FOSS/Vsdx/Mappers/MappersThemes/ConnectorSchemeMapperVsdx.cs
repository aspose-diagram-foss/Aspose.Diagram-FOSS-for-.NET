using Aspose.Diagram.Themes;
namespace Aspose.Diagram
{
    /// <summary>
    /// Mapper for ConnectorScheme class (Vsdx).
    /// </summary>
    internal class ConnectorSchemeMapperVsdx : VsdxMapper
    {
        #region Private fields
        private EffectScheme m_ConnectorScheme;
        #endregion

        #region Public Constructors
        public ConnectorSchemeMapperVsdx(EffectScheme сonnectorScheme, VsdxXmlHelper xmlHelper)
            : base(сonnectorScheme.Node, xmlHelper)
        {
            m_ConnectorScheme = сonnectorScheme;
        }
        #endregion

        #region Protected methods

        protected override void ReadAttributes()
        {
            m_ConnectorScheme.Name = XmlHelperR.ReadAttribute(VsdxConst.Themes.Name, m_ConnectorScheme.Name);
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
            new FillStyleLstMapperVsdx(m_ConnectorScheme.FillStyleLst, XmlHelperR).Load();
        }

        public void LoadBgFillStyleLst()
        {
            new FillStyleLstMapperVsdx(m_ConnectorScheme.BgFillStyleLst, XmlHelperR).Load();
        }

        public void LoadLineStyleLst()
        {
            new LineStyleLstMapperVsdx(m_ConnectorScheme.LineStyleLst, XmlHelperR).Load();
        }

        public void LoadEffectStyleLst()
        {
            new EffectStyleLstMapperVsdx(m_ConnectorScheme.EffectStyleLst, XmlHelperR).Load();
        }

        #endregion Load 
    }
}