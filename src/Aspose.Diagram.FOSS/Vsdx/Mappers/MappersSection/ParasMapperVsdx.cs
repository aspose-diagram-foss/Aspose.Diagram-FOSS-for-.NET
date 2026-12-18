namespace Aspose.Diagram
{

	/// <summary>
	/// Mapper for Para class (Vsdx).
	/// </summary>
	internal class ParasMapperVsdx : VsdxMapperSection
	{

		#region Private fields
        private ParaCollection m_Paras;
		private Para m_Para;
        private Diagram m_Diagram;
		#endregion

		#region Public Constructors 
        public ParasMapperVsdx(Node parentNode,
            ParaCollection paras,Diagram diagram, VsdxXmlHelper xmlHelper)
            : base(parentNode, xmlHelper)
		{
			m_Paras = paras;
            m_Diagram = diagram;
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
                        NewPara();
                        break;
                    case DGConst.ParaConst.IndFirst:
                        LoadIndFirst();
                        break;
                    case DGConst.ParaConst.IndLeft:
                        LoadIndLeft();
                        break;
                    case DGConst.ParaConst.IndRight:
                        LoadIndRight();
                        break;
                    case DGConst.ParaConst.SpLine:
                        LoadSpLine();
                        break;
                    case DGConst.ParaConst.SpBefore:
                        LoadSpBefore();
                        break;
                    case DGConst.ParaConst.SpAfter:
                        LoadSpAfter();
                        break;
                    case DGConst.ParaConst.HorzAlign:
                        LoadHorzAlign();
                        break;
                    case DGConst.ParaConst.Bullet:
                        LoadBullet();
                        break;
                    case DGConst.ParaConst.BulletStr:
                        LoadBulletStr();
                        break;
                    case DGConst.ParaConst.BulletFont:
                        LoadBulletFont();
                        break;
                    case DGConst.ParaConst.LocalizeBulletFont:
                        LoadLocalizeBulletFont();
                        break;
                    case DGConst.ParaConst.BulletFontSize:
                        LoadBulletFontSize();
                        break;
                    case DGConst.ParaConst.TextPosAfterBullet:
                        LoadTextPosAfterBullet();
                        break;
                    case DGConst.ParaConst.Flags:
                        LoadFlags();
                        break;
                }
            }
        }
		
		#endregion

		#region Private methods
        #region Load

        public void NewPara()
        {
            int ix = XmlHelperR.ReadAttributeInt(DGConst.IX, ShareConst.IntDefault);

            if (m_Paras.IsExist(ix))
                m_Para = m_Paras[ix];
            else
            {
                m_Para = new Para(this.Node);
                m_Para.IX = ix;
                m_Paras.Add(m_Para);
            }
        }
        
        public void LoadIndFirst()
		{
			LoadValue(m_Para.IndFirst);
		}

		public void LoadIndLeft()
		{
			LoadValue(m_Para.IndLeft);
		}

		public void LoadIndRight()
		{
			LoadValue(m_Para.IndRight);
		}

		public void LoadSpLine()
		{
			LoadValue(m_Para.SpLine);
		}

		public void LoadSpBefore()
		{
			LoadValue(m_Para.SpBefore);
		}

		public void LoadSpAfter()
		{
			LoadValue(m_Para.SpAfter);
		}

		public void LoadHorzAlign()
		{
			LoadValue(m_Para.HorzAlign.Ufe);
            m_Para.HorzAlign.Value = (HorzAlignValue)XmlHelperR.ReadAttributeInt(
                VsdxConst.V, ShareConst.IntDefault);
		}

		public void LoadBullet()
		{
			LoadValue(m_Para.Bullet.Ufe);
            m_Para.Bullet.Value = (BulletValue)XmlHelperR.ReadAttributeInt(
                VsdxConst.V, ShareConst.IntDefault);
		}

		public void LoadBulletStr()
		{
			LoadValue(m_Para.BulletStr);
		}

		public void LoadBulletFont()
		{
            LoadValue(m_Para.BulletFont.Ufe);
            StrValue strFont = new StrValue(string.Empty);
            LoadValue(strFont);
            if (VsdxUtils.IsInt(strFont.Value))
            {
                m_Para.BulletFont.Value = int.Parse(strFont.Value);
            }
            else
            {
                Font font = null;
                if (strFont.Value.Length > 0)
                {
                    font = m_Diagram.Fonts.GetFontByName(strFont.Value);
                }
                m_Para.BulletFont.Value = font != null ? font.ID : m_Para.BulletFont.Value;
            }
		}

		public void LoadLocalizeBulletFont()
		{
			LoadValue(m_Para.LocalizeBulletFont.Ufe);
            m_Para.LocalizeBulletFont.Value = (LocalizeFontValue)XmlHelperR.ReadAttributeInt(
                VsdxConst.V, ShareConst.IntDefault);

		}

		public void LoadBulletFontSize()
		{
			LoadValue(m_Para.BulletFontSize);
		}

		public void LoadTextPosAfterBullet()
		{
			LoadValue(m_Para.TextPosAfterBullet);
		}

		public void LoadFlags()
		{
			LoadValue(m_Para.Flags);
		}
		#endregion

        #endregion

    }
}
