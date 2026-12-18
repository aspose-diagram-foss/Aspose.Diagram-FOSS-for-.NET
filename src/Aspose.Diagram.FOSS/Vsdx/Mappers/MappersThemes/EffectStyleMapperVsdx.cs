using Aspose.Diagram.Themes;
namespace Aspose.Diagram
{
    /// <summary>
    /// Mapper for EffectStyle class (Vsdx).
    /// </summary>
    internal class EffectStyleMapperVsdx : VsdxMapper
    {
        #region Private fields
        private EffectStyle m_EffectStyle;
        #endregion

        #region Public Constructors
        public EffectStyleMapperVsdx(EffectStyle effectStyle, VsdxXmlHelper xmlHelper)
            : base(effectStyle.Node, xmlHelper)
        {
            m_EffectStyle = effectStyle;
        }
        #endregion

        #region Protected methods

        protected override void ReadChildElements()
        {
            NullableString element = new NullableString();
            element.Value = "";
            while (m_vsdxXmlHelperR.ReadElement(element, Node.NodeName))//some element exist 
            {
                if (element.Value == VsdxConst.Themes.OuterShdw)
                {
                    LoadOuterShdw();
                }

            }
        }
        

        #endregion

        #region Load

        public   void LoadOuterShdw()
        {
            m_EffectStyle.OuterShdw = new OuterShdw(Node);
            new OuterShdwMapperVsdx(m_EffectStyle.OuterShdw, XmlHelperR).Load();
        }

        #endregion Load
    }
}