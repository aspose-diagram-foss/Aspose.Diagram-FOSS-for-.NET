using System;

namespace Aspose.Diagram
{

	/// <summary>
	/// Mapper for Field class (Vsdx).
	/// </summary>
    internal class FieldsMapperVsdx : VsdxMapperSection
	{

		#region Private fields
		private FieldCollection m_Fields;
        private Field  m_Field;
		#endregion

		#region Public Constructors 
        public FieldsMapperVsdx(Node parentNode, FieldCollection fields, VsdxXmlHelper xmlHelper)
            : base(parentNode, xmlHelper)
		{
            m_Fields = fields;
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
                        NewField();
                        break;
                    case DGConst.FieldConst.Value:
                        LoadValue();
                        break;
                    case DGConst.FieldConst.EditMode:
                        LoadEditMode();
                        break;
                    case DGConst.FieldConst.Format:
                        LoadFormat();
                        break;
                    case DGConst.FieldConst.Type:
                        LoadType();
                        break;
                    case DGConst.FieldConst.UICat:
                        LoadUICat();
                        break;
                    case DGConst.FieldConst.UICod:
                        LoadUICod();
                        break;
                    case DGConst.FieldConst.UIFmt:
                        LoadUIFmt();
                        break;
                    case DGConst.FieldConst.Calendar:
                        LoadCalendar();
                        break;
                    case DGConst.FieldConst.ObjectKind:
                        LoadObjectKind();
                        break;
                }
            }
        }
		

		#endregion

		#region Private methods

        #region Load


        public void NewField()
        {
            int ix = XmlHelperR.ReadAttributeInt(DGConst.IX, ShareConst.IntDefault);

            if (m_Fields.IsExist(ix))
                m_Field = m_Fields[ix];
            else
            {
                m_Field = new Field(this.Node);
                m_Field.IX = ix;
                m_Fields.Add(m_Field);
            }
        }

        public void LoadValue()
		{
            LoadValue(m_Field.Value.Ufev);
            m_Field.Value.Val = XmlHelperR.ReadAttribute(VsdxConst.V, m_Field.Value.Val);
            
            if (m_Field.Value.Val.Length == 0)
            {
                Boolean backup = XmlHelperR.IsReadWhitespace;
                XmlHelperR.IsReadWhitespace = true;
                m_Field.Value.Val = XmlHelperR.ReadTextValue();
                XmlHelperR.IsReadWhitespace = backup;
            }
		}

		public void LoadEditMode()
		{
			LoadValue(m_Field.EditMode);
		}

		public void LoadFormat()
		{
            LoadValue(m_Field.Format.Ufev);
            m_Field.Format.Val = XmlHelperR.ReadAttribute(VsdxConst.V, m_Field.Format.Val);
		}

		public void LoadType()
		{
			LoadValue(m_Field.Type.Ufe);
            m_Field.Type.Value = (TypeFieldValue)XmlHelperR.ReadAttributeInt(
                VsdxConst.V, ShareConst.IntDefault);
		}

		public void LoadUICat()
		{
			LoadValue(m_Field.UICat);
		}

		public void LoadUICod()
		{
			LoadValue(m_Field.UICod);
		}

		public void LoadUIFmt()
		{
			LoadValue(m_Field.UIFmt);
		}

		public void LoadCalendar()
		{
			LoadValue(m_Field.Calendar.Ufe);
            m_Field.Calendar.Value = (CalendarValue)XmlHelperR.ReadAttributeInt(
                VsdxConst.V, ShareConst.IntDefault);
		}

		public void LoadObjectKind()
		{
			LoadValue(m_Field.ObjectKind.Ufe);
            m_Field.ObjectKind.Value = (ObjectKindValue)XmlHelperR.ReadAttributeInt(
                VsdxConst.V, ShareConst.IntDefault);
		}
		#endregion

        

        #endregion

    }
}
