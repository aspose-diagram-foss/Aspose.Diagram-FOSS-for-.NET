using Aspose.Diagram.Themes;
namespace Aspose.Diagram
{
    /// <summary>
    /// Mapper for LineStyleCollection class (Vsdx).
    /// </summary>
    internal class LineStyleCollectionMapperVsdx : VsdxMapper
    {
        #region Private fields
        private LineStyleCollection m_LineStyleCollection;
        #endregion

        #region Public Constructors
        public LineStyleCollectionMapperVsdx(LineStyleCollection lineStyleCollection, VsdxXmlHelper xmlHelper)
            : base(lineStyleCollection.Node, xmlHelper)
        {
            m_LineStyleCollection = lineStyleCollection;
        }
        #endregion

        #region Protected methods
        protected override void ReadChildElements()
        {
            NullableString element = new NullableString();
            element.Value = "";
            while (m_vsdxXmlHelperR.ReadElement(element, Node.NodeName))//some element exist 
            {
                if (element.Value == VsdxConst.Themes.LineStyle)
                {
                    NewLineStyle();
                }

            }
        }
       

        #endregion

        #region Load

        public void NewLineStyle()
        {
            LineStyle style = new LineStyle(Node);
            new LineStyleMapperVsdx(style, XmlHelperR).Load();
            style.IX = m_LineStyleCollection.Add(style);
        }

        #endregion Load
    }
}