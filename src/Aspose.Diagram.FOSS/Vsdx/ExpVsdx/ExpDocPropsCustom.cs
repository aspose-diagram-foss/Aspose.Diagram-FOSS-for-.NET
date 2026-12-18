using System;

namespace Aspose.Diagram.OpenXML
{
    internal class ExpDocPropsCustom
    {
        private Diagram m_diagram;
        private XmlTextWriter m_writer;
        internal ExpDocPropsCustom(Diagram diagram,XmlTextWriter writer)
        {
            m_diagram = diagram;
            m_writer = writer;
        }

        internal void Write()
        {
            bool hasBuildIn =false;
            m_writer.WriteStartDocument(true);

            m_writer.WriteStartElement("Properties");
            m_writer.WriteAttributeString("xmlns", null, "http://schemas.openxmlformats.org/officeDocument/2006/custom-properties");
            m_writer.WriteAttributeString("xmlns", "vt", null, "http://schemas.openxmlformats.org/officeDocument/2006/docPropsVTypes");

            CustomPropCollection prptes =
                m_diagram.DocumentProps.CustomProps;

            int idx = 2;

            for (int i = 0; i < prptes.Count; i++)
            {
                CustomProp prop = prptes[i];
                // mod by Toney Chong 2011-3-21
                if(prop.Name!=null && prop.Name.ToUpper() == "_PID_LINKBASE")
                {
                    continue;
                }

                if (prop.Name != null && 
                    (prop.Name.ToUpper() == DocPropConst.Vsdx.AlternateNames
                    || prop.Name.ToUpper() == DocPropConst.BuildNumberCreated.ToUpper()
                    || prop.Name.ToUpper() == DocPropConst.BuildNumberEdited.ToUpper() 
                    || prop.Name.ToUpper() == DocPropConst.Vsdx.IsMetric.ToUpper() 
                    || prop.Name.ToUpper() == DocPropConst.TimeEdited.ToUpper() ))
                {
                    hasBuildIn = true;
                }
                // mod end
                WriteOneProperty(m_writer, prop, idx++);
            }

            if (!hasBuildIn)
            {
                WriteBuildInProperty(m_writer, DocPropConst.Vsdx.AlternateNames, m_diagram.DocumentProps.AlternateNames, idx++);
                WriteBuildInProperty(m_writer, DocPropConst.BuildNumberCreated, MiscUtils.Version(m_diagram.DocumentProps.BuildNumberCreated), idx++);
                WriteBuildInProperty(m_writer, DocPropConst.BuildNumberEdited, MiscUtils.Version(m_diagram.DocumentProps.BuildNumberEdited), idx++);
                WriteBuildInProperty(m_writer, DocPropConst.Vsdx.IsMetric, m_diagram.Metric, idx++);
                WriteBuildInProperty(m_writer, DocPropConst.TimeEdited, m_diagram.DocumentProps.TimeEdited, idx++);
            }

            m_writer.WriteEndElement(); // end of root element      
            m_writer.WriteEndDocument();
            m_writer.Flush();
        }

        private void WriteOneProperty(XmlTextWriter writer,
          CustomProp prop, int idx)
        {
            writer.WriteStartElement("property");
            writer.WriteAttributeString("fmtid", "{D5CDD505-2E9C-101B-9397-08002B2CF9AE}");

            writer.WriteAttributeString("pid", XMLMapperHelper.CvtToString(idx));
            
            bool f = writer.EncodeMSChar;
            writer.EncodeMSChar = false;
            writer.WriteAttributeString(null, "name", null, prop.Name, true);
            writer.EncodeMSChar = f;
     
            string valElmName = "lpwstr";
            string val = null;
            switch (prop.PropType)
            {
                case PropType.Bool:
                    valElmName = "bool";
                    val = prop.CustomValue.ValueBool ? "true" : "false";
                    break;
                case PropType.Date:
                    valElmName = "filetime";
                    val = ((DateTime)prop.CustomValue.ValueDate).ToString(@"yyyy-MM-dd\THH:mm:ss\Z", System.Globalization.CultureInfo.InvariantCulture);
                    break;   
                case PropType.Number:
                    double i = prop.CustomValue.ValueNumber;
                    if (i < Int32.MaxValue)
                        valElmName = "i4";
                    val = MiscUtils.DoubleToString(i);
                    break;
                case PropType.String:
                    val = prop.CustomValue.ValueString;
                    break;
            }

            writer.WriteStartElement("vt:" + valElmName);
            writer.WriteString(val);
            writer.WriteEndElement();

            writer.WriteEndElement();
        }

        private void WriteBuildInProperty(XmlTextWriter writer,
         string name, object o,int idx)
        {
            writer.WriteStartElement("property");
            writer.WriteAttributeString("fmtid", "{D5CDD505-2E9C-101B-9397-08002B2CF9AE}");

            writer.WriteAttributeString("pid", XMLMapperHelper.CvtToString(idx));

            bool f = writer.EncodeMSChar;
            writer.EncodeMSChar = false;
            writer.WriteAttributeString(null, "name", null, name, true);
            writer.EncodeMSChar = f;

            string valElmName = "lpwstr";
            string val = null;
            if(o is string)
            {
                val = (string)o;
            }
            else if (o is BOOL)
            {
                valElmName = "bool";
                val = ((BOOL)o) == BOOL.True ? "true" : "false";
            }
            else if (o is long)
            {
                valElmName = "i4";
                val = MiscUtils.DoubleToString((long)o);
            }
            else if(o is DateTime)
            {
                valElmName = "filetime";
                val = ((DateTime)o).ToString(@"yyyy-MM-dd\THH:mm:ss\Z", System.Globalization.CultureInfo.InvariantCulture);
            }

            writer.WriteStartElement("vt:" + valElmName);
            writer.WriteString(val);
            writer.WriteEndElement();

            writer.WriteEndElement();
        }

    }
}
