using System;
using System.Globalization;

namespace Aspose.Diagram
{
	/// <summary>
    /// Mapper for Document Custom Properties class (Vsdx).
	/// </summary>
    internal class DocCustomPropertiesMapperVsdx : VsdxMapper
	{

		#region Private fields

        private Diagram m_diagram;

		#endregion

		#region Public Constructors 
        public DocCustomPropertiesMapperVsdx(Diagram diagram, VsdxXmlHelper xmlHelper)
            : base(diagram.DocumentProps.Node, xmlHelper)
		{
            m_diagram = diagram;
		}
		#endregion

		#region Protected methods

        #endregion Protected methods

        public override void Load()
        {
            if (XmlHelperR != null)
            {
                try
                {
                    NullableString element = new NullableString();
                    element.Value = "";
                    if (XmlHelperR.ReadElement(element) == false || element.Value != VsdxConst.DocProperties)
                        Except.DiagramException(Resource.GetString("noexpelem", VsdxConst.DocProperties));

                    while (m_vsdxXmlHelperR.ReadElement(element, Node.NodeName))
                    {
                        switch (element.Value)
                        {
                            case DocPropConst.Vsdx.CustomProperty:
                                LoadCustomProperty();
                                break;
                           
                        }
                    }

                }
                finally
                {
                    XmlHelperR.Dispose();
                }
            }
        }

 
		#region Private methods

        #region Load

        public void LoadCustomProperty()
        {
            string propName = XmlHelperR.ReadAttribute(
                DocPropConst.Vsdx.CustomPropertyName, "");
            if (propName != null && propName.Length > 0)
            {
                try
                {
                    switch (propName)
                        {
                            case DocPropConst.Vsdx.AlternateNames:
                                LoadAlternateNames();
                                break;
                            case DocPropConst.BuildNumberCreated:
                                LoadBuildNumberCreated();
                                break;
                            case DocPropConst.BuildNumberEdited:
                                LoadBuildNumberEdited();
                                break;
                            case DocPropConst.TimeEdited:
                                try
                                {
                                    LoadTimeEdited();
                                    break;
                                }
                                catch (Exception )
                                {
                                    break;
                                }
                            case DocPropConst.Vsdx.IsMetric:
                                LoadIsMetric();
                                break;
                            default:
                                AddCustomProp(propName);
                                break;
                    }
                }
                catch (Exception)
                {
                }
            }
        }
        public void LoadAlternateNames()
        {
            if (XmlHelperR.ReadElement(DocPropConst.Vsdx.String))
                m_diagram.DocumentProps.AlternateNames = XmlHelperR.ReadTextValue();
        }
        public void LoadBuildNumberCreated()
        {
            if (XmlHelperR.ReadElement(DocPropConst.Vsdx.Number))
                m_diagram.DocumentProps.BuildNumberCreated = MiscUtils.Version(XmlHelperR.ReadLongValue());
        }
        public void LoadBuildNumberEdited()
        {
            if (XmlHelperR.ReadElement(DocPropConst.Vsdx.Number))
                m_diagram.DocumentProps.BuildNumberEdited = MiscUtils.Version(XmlHelperR.ReadLongValue());
        }
        public void LoadTimeEdited()
        {
            if (XmlHelperR.ReadElement(DocPropConst.Vsdx.Date))
                m_diagram.DocumentProps.TimeEdited = XmlHelperR.ReadDateTimeUTCValue(m_diagram.DocumentProps.TimeEdited);
        }

        public void LoadIsMetric()
        {
            if (XmlHelperR.ReadElement(DocPropConst.Vsdx.Boolean))
                m_diagram.Metric = XmlHelperR.ReadBoolValue();
        }

        public void AddCustomProp(string name)
        {
            CustomProp cp = new CustomProp();
            cp.Name = name;
            NullableString proptype = new NullableString();
            proptype.Value = "";
            if (XmlHelperR.ReadElement(proptype))
            {
                cp.PropType = StringToEnum(proptype.Value);
                string value = XmlHelperR.ReadTextValue();
                SetValue(cp, value);
                m_diagram.DocumentProps.CustomProps.Add(cp);
            }
            
        }

        public PropType StringToEnum(string proptype)
        {
            PropType ret = PropType.String;
            switch (proptype)
            {
                case DocPropConst.Vsdx.String:
                    ret = PropType.String;
                    break;
                case DocPropConst.Vsdx.Boolean:
                    ret = PropType.Bool;
                    break;
                case DocPropConst.Vsdx.Number:
                    ret = PropType.Number;
                    break;
                case DocPropConst.Vsdx.Date:
                    ret = PropType.Date;
                    break;
                default:

                    break;
            }
            return ret;
        }

        public void SetValue(CustomProp prop, string value)
        {
            switch (prop.PropType)
            {
                case PropType.String:
                    prop.CustomValue.ValueString = value;
                    break;
                case PropType.Bool:
                    prop.CustomValue.ValueBool = VsdxUtils.TryParseStringBoolValue(value);
                    break;
                case PropType.Number:
                    prop.CustomValue.ValueNumber = double.Parse(value, CultureInfo.InvariantCulture);
                    break;
                case PropType.Date:
                    prop.CustomValue.ValueDate = DateTime.Parse(value);
                    break;
            }
        }

        #endregion Load

        
        
        #endregion Private methods



    }
}
