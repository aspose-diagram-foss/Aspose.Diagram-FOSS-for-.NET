using Aspose.Diagram.Themes;
namespace Aspose.Diagram
{
    /// <summary>
    /// Mapper for EffectStyleLst class (Vsdx).
    /// </summary>
    internal class EffectStyleLstMapperVsdx : VsdxMapper
    {
        #region Private fields
        private EffectStyleLst m_EffectStyleLst;
        #endregion

        #region Public Constructors
        public EffectStyleLstMapperVsdx(EffectStyleLst effectStyleLst, VsdxXmlHelper xmlHelper)
            : base(effectStyleLst.Node, xmlHelper)
        {
            m_EffectStyleLst = effectStyleLst;
        }
        #endregion

        #region Protected methods

        protected override void ReadChildElements()
        {
            NullableString element = new NullableString();
            element.Value = "";
            while (m_vsdxXmlHelperR.ReadElement(element, Node.NodeName))//some element exist 
            {
                if (element.Value == VsdxConst.Themes.EffectStyle)
                {
                    NewEffectStyle();
                }
            }
        }
        

        #endregion

        #region Load

        public void NewEffectStyle()
        {
            EffectStyle effectStyle = new EffectStyle(Node);
            new EffectStyleMapperVsdx(effectStyle, XmlHelperR).Load();
            effectStyle.IX = m_EffectStyleLst.Add(effectStyle);
        }

        #endregion Load
    }
}