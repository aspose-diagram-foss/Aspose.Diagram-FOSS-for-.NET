using Aspose.Diagram.Themes;
namespace Aspose.Diagram
{
    /// <summary>
    /// Mapper for LineStyleLst class (Vsdx).
    /// </summary>
    internal class LineStyleLstMapperVsdx : VsdxMapper
    {
        #region Private fields
        private LineStyleLst m_LineStyleLst;
        #endregion

        #region Public Constructors
        public LineStyleLstMapperVsdx(LineStyleLst lineStyleLst, VsdxXmlHelper xmlHelper)
            : base(lineStyleLst.Node, xmlHelper)
        {
            m_LineStyleLst = lineStyleLst;
        }
        #endregion

        #region Protected methods

        protected override void ReadChildElements()
        {
            NullableString element = new NullableString();
            element.Value = "";
            while (m_vsdxXmlHelperR.ReadElement(element, Node.NodeName))//some element exist 
            {
                if (element.Value == VsdxConst.Themes.Ln)
                {
                    NewLineStyle();
                }


            }
        }
        

        #endregion

        #region Load

        public void NewLineStyle()
        {
            QkLn line = new QkLn(Node);
            new LnMapperVsdx(line, XmlHelperR).Load();
            line.IX = m_LineStyleLst.Add(line);

        }

        #endregion Load
    }
}