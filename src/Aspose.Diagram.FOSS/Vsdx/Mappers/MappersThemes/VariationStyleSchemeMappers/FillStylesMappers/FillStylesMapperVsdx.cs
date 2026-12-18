using Aspose.Diagram.Themes;
namespace Aspose.Diagram
{
    /// <summary>
    /// Mapper for FillStylesCollection class (Vsdx).
    /// </summary>
    internal class FillStylesMapperVsdx : VsdxMapper
    {
        #region Private fields
        private FillStylesCollection m_FillStylesCollection;
        #endregion

        #region Public Constructors
        public FillStylesMapperVsdx(FillStylesCollection fillStylesCollection, VsdxXmlHelper xmlHelper)
            : base(fillStylesCollection.Node, xmlHelper)
        {
            m_FillStylesCollection = fillStylesCollection;
        }
        #endregion

        #region Protected methods
        protected override void ReadChildElements()
        {
            NullableString element = new NullableString();
            element.Value = "";
            while (m_vsdxXmlHelperR.ReadElement(element, Node.NodeName))//some element exist 
            {
                if (element.Value == VsdxConst.Themes.FillProps)
                {
                    NewFillProps();
                }
            }
        }
       

        #endregion

        #region Load

        public void NewFillProps()
        {
            FillProps props = new FillProps(Node);
            new FillPropsMapperVsdx(props, XmlHelperR).Load();
            props.IX = m_FillStylesCollection.Add(props);
        }

        #endregion Load
    }
}