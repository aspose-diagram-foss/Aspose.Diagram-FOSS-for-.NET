using Aspose.Diagram.Themes;
namespace Aspose.Diagram
{
    /// <summary>
    /// Mapper for LineStyle class (Vsdx).
    /// </summary>
    internal class LineStyleMapperVsdx : VsdxMapper
    {
        #region Private fields
        private LineStyle m_LineStyle;
        #endregion

        #region Public Constructors
        public LineStyleMapperVsdx(LineStyle lineStyle, VsdxXmlHelper xmlHelper)
            : base(lineStyle.Node, xmlHelper)
        {
            m_LineStyle = lineStyle;
        }
        #endregion

        #region Protected methods

        protected override void ReadChildElements()
        {
            NullableString element = new NullableString();
            element.Value = "";
            while (m_vsdxXmlHelperR.ReadElement(element, Node.NodeName))//some element exist 
            {
                if (element.Value == VsdxConst.Themes.LineEx)
                {
                    LoadLineEx();
                }

            }
        }
        
        #endregion

        #region Load

        public void LoadLineEx()
        {
            new LineExMapperVsdx(m_LineStyle.LineEx, XmlHelperR).Load();
        }

        #endregion Load

    }
}