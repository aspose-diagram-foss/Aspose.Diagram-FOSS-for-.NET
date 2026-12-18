namespace Aspose.Diagram
{
    /// <summary>
    /// Mapper for Windows Collection class (Vsdx).
    /// </summary>
    internal class CommentsMapperVsdx : VsdxMapper
    {
        #region Private fields
        private Diagram m_Diagram;
        #endregion

        #region Public Constructors
        public CommentsMapperVsdx(Diagram diagram, VsdxXmlHelper xmlHelper)
            : base(diagram.Node, xmlHelper)
        {
            m_Diagram = diagram;
        }
        #endregion

        #region Protected methods
        protected override void ReadChildElements()
        {
            NullableString element = new NullableString();
            element.Value = "";
            while (m_vsdxXmlHelperR.ReadElement(element, Node.NodeName))//some element exist 
            {
                switch (element.Value)
                {
                    case "AuthorList":
                        LoadAuthor();
                        break;
                    case "CommentList":
                        LoadComment();
                        break;
                }
            }
        }
        #endregion

        #region Load

        public void LoadComment()
        {
            new CommentMapperVsdx(m_Diagram, XmlHelperR).Load();
        }
        public void LoadAuthor()
        {
            new CommentMapperVsdx(m_Diagram, XmlHelperR).Load();
        }
        #endregion Load
    }
}
