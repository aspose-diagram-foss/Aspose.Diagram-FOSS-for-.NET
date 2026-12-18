using Aspose.Diagram.Themes;
namespace Aspose.Diagram
{
    /// <summary>
    /// Mapper for FontPropsCollection class (Vsdx).
    /// </summary>
    internal class FontPropsCollectionMapperVsdx : VsdxMapper
    {
        #region Private fields
        private FontPropsCollection m_FontPropsCollection;
        #endregion

        #region Public Constructors
        public FontPropsCollectionMapperVsdx(FontPropsCollection fontPropsCollection, VsdxXmlHelper xmlHelper)
            : base(fontPropsCollection.Node, xmlHelper)
        {
            m_FontPropsCollection = fontPropsCollection;
        }
        #endregion

        #region Protected methods
        protected override void ReadChildElements()
        {
            NullableString element = new NullableString();
            element.Value = "";
            while (m_vsdxXmlHelperR.ReadElement(element, Node.NodeName))//some element exist 
            {
                if (element.Value == VsdxConst.Themes.FontProps)
                {
                    NewFontProps();
                }

            }
        }
        

        #endregion

        #region Load

        public void NewFontProps()
        {
            FontProps props = new FontProps(Node);
            new FontPropsMapperVsdx(props, XmlHelperR).Load();
            props.IX = m_FontPropsCollection.Add(props);
        }

        #endregion Load
    }
}