using Aspose.Diagram.Themes;

namespace Aspose.Diagram
{
    /// <summary>
    /// Mapper for EffectScheme class (Vsdx).
    /// </summary>
    internal class GradFillMapperVsdx : VsdxMapper
    {
        #region Private fields
        private GradFill m_GradFill;
        #endregion

        #region Public Constructors
        public GradFillMapperVsdx(GradFill gradFill, VsdxXmlHelper xmlHelper)
            : base(gradFill.Node, xmlHelper)
        {
            m_GradFill = gradFill;
        }
        #endregion

        #region Protected methods

        protected override void ReadAttributes()
        {
            string flipString = XmlHelperR.ReadAttribute(VsdxConst.Themes.Flip, "none");
            m_GradFill.Flip = ParseFlipValue(flipString);
            m_GradFill.RotWithShape = XmlHelperR.ReadAttributeBool(VsdxConst.Themes.RotWithShape, BOOL.True);
        }

        private FlipValue ParseFlipValue(string flipString)
        {
            switch (flipString)
            {
                case "x":
                case "X":
                    return FlipValue.X;
                case "y":
                case "Y":
                    return FlipValue.Y;
                case "xy":
                case "XY":
                    return FlipValue.XY;
                default:
                    return FlipValue.NONE;
            }
        }
        protected override void ReadChildElements()
        {
            NullableString element = new NullableString();
            element.Value = "";
            while (m_vsdxXmlHelperR.ReadElement(element, Node.NodeName))//some element exist 
            {
                if (element.Value == VsdxConst.Themes.GsLst)
                {
                    LoadGsLst();
                }
                else if (element.Value == VsdxConst.Themes.Lin)
                {
                    LoadLin();
                }

            }
        }
       

        #endregion

        #region Load

        public void LoadGsLst()
        {
            new GsLstMapperVsdx(m_GradFill.GsLst, XmlHelperR).Load();
        }

        public void LoadLin()
        {
            m_GradFill.Lin = new Lin(Node);
            new LinMapperVsdx(m_GradFill.Lin, XmlHelperR).Load();
        }

        #endregion Load
    }
}