using Aspose.Diagram.Themes;
namespace Aspose.Diagram
{
    /// <summary>
    /// Mapper for LineStyles class (Vsdx).
    /// </summary>
    internal class LineStylesMapperVsdx : VsdxMapper
    {
        #region Private fields
        private LineStyles m_LineStyles;
        #endregion

        #region Public Constructors
        public LineStylesMapperVsdx(LineStyles lineStyles, VsdxXmlHelper xmlHelper)
            : base(lineStyles.Node, xmlHelper)
        {
            m_LineStyles = lineStyles;
        }
        #endregion

        #region Protected methods

        protected override void ReadChildElements()
        {
            NullableString element = new NullableString();
            element.Value = "";
            while (m_vsdxXmlHelperR.ReadElement(element, Node.NodeName))//some element exist 
            {
                if (element.Value == VsdxConst.Themes.FmtSchemeLineStyles)
                {
                    LoadFmtSchemeLineStyles();
                }
                else if (element.Value == VsdxConst.Themes.FmtConnectorSchemeLineStyles)
                {
                    LoadFmtConnectorSchemeLineStyles();
                }

            }
        }
        

        #endregion

        #region Load

        public void LoadFmtSchemeLineStyles()
        {
            new LineStyleCollectionMapperVsdx(m_LineStyles.FmtSchemeLineStyles, XmlHelperR).Load();
        }

        public void LoadFmtConnectorSchemeLineStyles()
        {
            new LineStyleCollectionMapperVsdx(m_LineStyles.FmtConnectorSchemeLineStyles, XmlHelperR).Load();
        }

        #endregion Load
    }
}
