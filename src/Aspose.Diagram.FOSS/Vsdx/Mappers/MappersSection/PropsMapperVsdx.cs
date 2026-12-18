using System;

namespace Aspose.Diagram
{
    /// <summary>
    /// Mapper for ForeignData class (Vsdx).
    /// </summary>
    internal class PropsMapperVsdx : VsdxMapperSection
    {

        #region Private fields
        private Prop m_Prop;
        private PropCollection m_Props;
        #endregion

        #region Public Constructors
        public PropsMapperVsdx(Node parentNode, PropCollection props, VsdxXmlHelper xmlHelper)
            : base(parentNode, xmlHelper)
        {
            m_Props = props;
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
                        NewProp();
                        break;
                    case DGConst.PropConst.Value:
                        LoadValue();
                        break;
                    case DGConst.PropConst.Prompt:
                        LoadPrompt();
                        break;
                    case DGConst.PropConst.Label:
                        LoadLabel();
                        break;
                    case DGConst.PropConst.Format:
                        LoadFormat();
                        break;
                    case DGConst.PropConst.SortKey:
                        LoadSortKey();
                        break;
                    case DGConst.PropConst.Type:
                        LoadType();
                        break;
                    case DGConst.PropConst.Invisible:
                        LoadInvisible();
                        break;
                    case DGConst.PropConst.Verify:
                        LoadVerify();
                        break;
                    case DGConst.PropConst.LangID:
                        LoadLangID();
                        break;
                    case DGConst.PropConst.Calendar:
                        LoadCalendar();
                        break;
                }
            }
        }

        

        #endregion

        #region Private methods

        public void NewProp()
        {
            m_Prop = new Prop(this.Node);
            m_Prop.Name = XmlHelperR.ReadAttribute(VsdxConst.LocalName, m_Prop.Name);
            BOOL del = XmlHelperR.ReadAttributeBool(DGConst.Del, m_Prop.Del);
            m_Prop.NameU = XmlHelperR.ReadAttribute(VsdxConst.N, m_Prop.NameU);
            if (m_Prop.NameU.Length >0 && (m_Prop.Name == null || m_Prop.Name.Length == 0))
            {
                m_Prop.Name = m_Prop.NameU;
            }
            Prop prop = m_Props.GetPropByName(m_Prop.Name) ;
            if (prop != null)
            {
                m_Prop = prop;  
            }
            else
            {
                m_Prop.ID = m_Props.Add(m_Prop) + 1;
            }
            m_Prop.Del = del;
        }

        public void LoadValue()
        {
            m_Prop.Value.Ufev.F = "";
            LoadValue(m_Prop.Value.Ufev);
            if (!(m_Prop.Value.Ufev.F == "No Formula" && m_Prop.Value.Ufev.V == "0" && !XmlHelperR.AreThereElements))
            {
                m_Prop.Value.Val = XmlHelperR.ReadAttribute(VsdxConst.V, m_Prop.Value.Val);
            }
        }

        public void LoadPrompt()
        {
            LoadValue(m_Prop.Prompt);
        }

        public void LoadLabel()
        {
            LoadValue(m_Prop.Label);
        }

        public void LoadFormat()
        {
            LoadValue(m_Prop.Format);
        }

        public void LoadSortKey()
        {
            LoadValue(m_Prop.SortKey);
        }

        public void LoadType()
        {
            LoadValue(m_Prop.Type.Ufe);
            String type= XmlHelperR.ReadAttribute(VsdxConst.V, string.Empty);
            if (VsdxUtils.IsInt(type))
            {
                m_Prop.Type.Value = (TypePropValue)int.Parse(type, System.Globalization.CultureInfo.InvariantCulture);
            }
            
        }

        public void LoadInvisible()
        {
            LoadValue(m_Prop.Invisible);
        }

        public void LoadVerify()
        {
            LoadValue(m_Prop.Verify);
        }


		public void LoadLangID()
		{
            LoadValue(m_Prop.LangID.Ufe);
            string cultureName = XmlHelperR.ReadAttribute(
                VsdxConst.V, string.Empty);
            m_Prop.LangID.Value = VsdxUtils.CultureNameToLangID(cultureName);
		}
 

        public void LoadCalendar()
        {
            LoadValue(m_Prop.Calendar.Ufe);
            String type = XmlHelperR.ReadAttribute(VsdxConst.V, string.Empty);
            if (VsdxUtils.IsInt(type))
            {
                m_Prop.Calendar.Value = (CalendarValue)int.Parse(type, System.Globalization.CultureInfo.InvariantCulture);
            }
        }

        #endregion
    }
}
