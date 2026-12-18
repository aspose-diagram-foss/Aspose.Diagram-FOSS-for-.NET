using Aspose.Diagram.Themes;
namespace Aspose.Diagram
{
    /// <summary>
    /// Mapper for LineExMapperVsdx class (Vsdx).
    /// </summary>
    internal class LineExMapperVsdx : VsdxMapper
    {
        #region Private fields
        private LineEx m_LineEx;
        #endregion

        #region Public Constructors
        public LineExMapperVsdx(LineEx lineEx, VsdxXmlHelper xmlHelper)
            : base(lineEx.Node, xmlHelper)
        {
            m_LineEx = lineEx;
        }
        #endregion

        #region Protected methods

        protected override void ReadAttributes()
        {
            m_LineEx.Rndg = XmlHelperR.ReadAttributeInt(VsdxConst.Themes.Rndg, m_LineEx.Rndg);
            m_LineEx.Start = XmlHelperR.ReadAttributeInt(VsdxConst.Themes.Start, m_LineEx.Start);
            m_LineEx.StartSize = (ArrowSizeValue)XmlHelperR.ReadAttributeInt(VsdxConst.Themes.StartSize, ShareConst.IntDefault_);
            m_LineEx.End = XmlHelperR.ReadAttributeInt(VsdxConst.Themes.End, m_LineEx.End);
            m_LineEx.EndSize = (ArrowSizeValue)XmlHelperR.ReadAttributeInt(VsdxConst.Themes.EndSize, ShareConst.IntDefault_);
            m_LineEx.Pattern = XmlHelperR.ReadAttributeInt(VsdxConst.Themes.Pattern, m_LineEx.Pattern);
        }

        #endregion


    }
}