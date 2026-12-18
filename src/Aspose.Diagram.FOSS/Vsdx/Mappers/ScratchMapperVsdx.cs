namespace Aspose.Diagram
{

    /// <summary>
    /// Mapper for Char class (XML).
    /// </summary>
    internal class ScratchMapperVsdx : VsdxMapperSection
    {

        #region Private fields
        private ScratchCollection m_Scratchs;
        private Scratch m_Scratch;  
        #endregion

        #region Public Constructors
        public ScratchMapperVsdx(Node parentNode, ScratchCollection scratchs, VsdxXmlHelper xmlHelper)
            : base(parentNode, xmlHelper)
        {
            m_Scratchs = scratchs;
        }
        #endregion

        #region Protected methods
        protected override void ReadChildElements()
        {
            NullableString element = new NullableString();
            element.Value = "";
            while (m_vsdxXmlHelperR.ReadSectionElement(element, VsdxConst.Section))
            {
                switch (element.Value)
                {
                    case VsdxConst.Row:
                        NewScratch();
                        break;
                    case DGConst.GeomConst.X:
                        LoadX();
                        break;
                    case DGConst.GeomConst.Y:
                        LoadY();
                        break;
                    case DGConst.GeomConst.A:
                        LoadA();
                        break;
                    case DGConst.GeomConst.B:
                        LoadB();
                        break;
                    case DGConst.GeomConst.C:
                        LoadC();
                        break;
                    case DGConst.GeomConst.D:
                        LoadD();
                        break;
                }

            }
        }
        

        #endregion

        #region Private methods

        #region Load

        public void NewScratch()
        {
            int ix = XmlHelperR.ReadAttributeInt(DGConst.IX, ShareConst.IntDefault);

            if (m_Scratchs.IsExist(ix))
                m_Scratch = m_Scratchs[ix];
            else
            {
                m_Scratch = new Scratch(this.Node);
                m_Scratch.IX = ix;
                m_Scratchs.Add(m_Scratch);
            }
        }
        public void LoadX()
        {
            LoadValue(m_Scratch.X);
        }

        public void LoadY()
        {
            LoadValue(m_Scratch.Y);
        }

        public void LoadA()
        {
            LoadValue(m_Scratch.A.Ufev);
            m_Scratch.A.Val = XmlHelperR.ReadAttribute(DGConst.V, m_Scratch.A.Val);
        }

        public void LoadB()
        {
            LoadValue(m_Scratch.B.Ufev);
            m_Scratch.B.Val = XmlHelperR.ReadAttribute(DGConst.V, m_Scratch.B.Val);
        }

        public void LoadC()
        {
            LoadValue(m_Scratch.C.Ufev);
            m_Scratch.C.Val = XmlHelperR.ReadAttribute(DGConst.V, m_Scratch.C.Val);
        }

        public void LoadD()
        {
            LoadValue(m_Scratch.D.Ufev);
            m_Scratch.D.Val = XmlHelperR.ReadAttribute(DGConst.V, m_Scratch.D.Val);
        }
        #endregion

        #endregion


    }
}
