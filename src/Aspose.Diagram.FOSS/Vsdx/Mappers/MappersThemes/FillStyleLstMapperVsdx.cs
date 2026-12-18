using Aspose.Diagram.Themes;
namespace Aspose.Diagram
{
    /// <summary>
    /// Mapper for FillStyleLst class (Vsdx).
    /// </summary>
    internal class FillStyleLstMapperVsdx : VsdxMapper
    {
        #region Private fields
        private FillStyleLst m_FillStyleLst;
        #endregion

        #region Public Constructors
        public FillStyleLstMapperVsdx(FillStyleLst fillStyleLst, VsdxXmlHelper xmlHelper)
            : base(fillStyleLst.Node, xmlHelper)
        {
            m_FillStyleLst = fillStyleLst;
        }
        #endregion

        #region Protected methods

        protected override void ReadChildElements()
        {
            NullableString element = new NullableString();
            element.Value = "";
            while (m_vsdxXmlHelperR.ReadElement(element, Node.NodeName))//some element exist 
            {
                if (element.Value == VsdxConst.Themes.SolidFill)
                {
                    NewSolidFill();
                }
                else if (element.Value == VsdxConst.Themes.GradFill)
                {
                    NewGradFill();
                }
                else if (element.Value == VsdxConst.Themes.NoFill)
                {
                    NewNoFill();
                }
                else if (element.Value == VsdxConst.Themes.PattFill)
                {
                    NewPattFill();
                }
                else if (element.Value == VsdxConst.Themes.BlipFill)
                {
                    NewNoFill();
                }
                else if (element.Value == VsdxConst.Themes.GrpFill)
                {
                    NewNoFill();
                }
            }
        }
       

        #endregion

        #region Load

        public void NewSolidFill()
        {
            SolidFill solidFill = new SolidFill(Node);
            new SolidFillMapperVsdx(solidFill, XmlHelperR).Load();
            solidFill.IX = m_FillStyleLst.Add(solidFill);
        }

        public void NewGradFill()
        {
            GradFill gradFill = new GradFill(Node);
            new GradFillMapperVsdx(gradFill, XmlHelperR).Load();
            gradFill.IX = m_FillStyleLst.Add(gradFill);
        }
        public void NewNoFill()
        {
            NoFill noFill = new NoFill(Node);
            noFill.IX = m_FillStyleLst.Add(noFill);
        }
        public void NewPattFill()
        {
            PattFill pattFill = new PattFill(Node);
            new PattFillMapperVsdx(pattFill, XmlHelperR).Load();
            pattFill.IX = m_FillStyleLst.Add(pattFill);
        }
        #endregion Load
    }
}