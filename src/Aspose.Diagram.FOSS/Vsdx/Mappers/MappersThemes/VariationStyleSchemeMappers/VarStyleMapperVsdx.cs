using Aspose.Diagram.Themes;
namespace Aspose.Diagram
{
    /// <summary>
    /// Mapper for VarStyleMapperVsdx class (Vsdx).
    /// </summary>
    internal class VarStyleMapperVsdx : VsdxMapper
    {
        #region Private fields
        private VarStyle m_VarStyle;
        #endregion

        #region Public Constructors
        public VarStyleMapperVsdx(VarStyle varStyle, VsdxXmlHelper xmlHelper)
            : base(varStyle.Node, xmlHelper)
        {
            m_VarStyle = varStyle;
        }
        #endregion

        protected override void ReadAttributes()
        {
            m_VarStyle.FillIdx =
                XmlHelperR.ReadAttributeInt(VsdxConst.Themes.FillIdx, m_VarStyle.FillIdx);
            m_VarStyle.LineIdx =
                XmlHelperR.ReadAttributeInt(VsdxConst.Themes.LineIdx, m_VarStyle.LineIdx);
            m_VarStyle.EffectIdx =
                XmlHelperR.ReadAttributeInt(VsdxConst.Themes.EffectIdx, m_VarStyle.EffectIdx);
            m_VarStyle.FontIdx =
                XmlHelperR.ReadAttributeInt(VsdxConst.Themes.FontIdx, m_VarStyle.FontIdx);
        }

    }
}