using System;
using System.Xml;
using System.Globalization;
using System.IO;
using System.Collections;
using Aspose.Diagram.Internal.Rendering;
using System.Drawing;
namespace Aspose.Diagram
{
    internal class VsdxXmlHelperR : VsdxXmlHelper
    {

        private XmlTextReader m_reader;
        private Hashtable m_Images;
        private VsdxXmlHelperR()
        {
        }

        public VsdxXmlHelperR(Stream doc,bool isGetEncoding)
        {
            // System.Xml.XmlTextReader detects the encoding from the BOM and the XML declaration itself.
            m_reader = new XmlTextReader(doc);
            m_reader.WhitespaceHandling = WhitespaceHandling.None;
        }

        public VsdxXmlHelperR(Stream doc,Hashtable images,bool isGetEncoding)
            : this(doc,isGetEncoding)
        {
            m_Images = images;
        }
        #region Public properties
        /// <summary>
        /// Are there attributes
        /// </summary>
        /// <returns></returns>
        public bool AreThereAttrs
        {
            get
            {
                return m_reader.HasAttributes;
            }

        }

        /// <summary>
        /// Are there Elements
        /// </summary>
        /// <returns></returns>
        public bool AreThereElements
        {
            get
            {
                return m_reader.IsEmptyElement;
            }

        }

        public bool IsReadWhitespace
        {
            get { return m_reader.WhitespaceHandling != WhitespaceHandling.None; }
            set { m_reader.WhitespaceHandling = value ? WhitespaceHandling.All : WhitespaceHandling.None; }
        }

        #endregion

        #region Public methods
        /// <summary>
        /// Moves to the start of element elementName.
        /// </summary>
        /// <param name="elementName"></param>
        /// <returns></returns>
        public bool ReadElement(string elementName)
        {
            while (m_reader.Read())
                if (m_reader.NodeType == XmlNodeType.Element && m_reader.LocalName == elementName)
                    return true;
            return false;
        }


        /// <summary>
        /// Read next element.
        /// </summary>
        /// <param name="elementName">Return element name.</param>
        /// <param name="IsSkipChild">Skip child elements current node.</param>
        /// <returns></returns>
        public bool ReadElement(NullableString elementName, bool IsSkipChild)
        {
            if (IsSkipChild)
                m_reader.Skip();//skip child elements and read new element

            while (IsSkipChild || m_reader.Read())
                if (m_reader.NodeType == XmlNodeType.Element)
                {
                    elementName.Value = m_reader.LocalName;
                    return true;
                }
                else
                    IsSkipChild = false;
            return false;
        }

        public bool ReadElement(NullableString elementName)
        {
            return ReadElement(elementName, false);
        }

        /// <summary>
        /// Read Text or Element
        /// </summary>
        /// <param name="isText">true - text; false = element</param>
        /// <param name="textOrElement">text or element name</param>
        /// <param name="endelement">element after which function will not read</param>
        /// <returns></returns>
        public bool ReadTextOrElement(NullableBool isText, NullableString textOrElement, string endelement)
        {
            bool ret = false;

            if (IsNeedRead(endelement))
                while (m_reader.Read())
                    if (m_reader.NodeType == XmlNodeType.Element)
                    {
                        textOrElement.Value = m_reader.LocalName;
                        isText.Value = false;
                        ret = true;
                        break;
                    }

                    else if (m_reader.NodeType == XmlNodeType.Text)
                    {
                        textOrElement.Value = m_reader.Value;
                        isText.Value = true;
                        ret = true;
                        break;
                    }
                    else if (m_reader.NodeType == XmlNodeType.EndElement && m_reader.LocalName == endelement)
                    {
                        ret = false;
                        break;
                    }
            return ret;
        }

        /// <summary>
        /// Read next element.
        /// </summary>
        /// <param name="elementName">first element which was found</param>
        /// <param name="endelement">element after which function will not read</param>
        /// <returns></returns>
        public bool ReadElement(NullableString elementName, string endelement)
        {
            bool ret = false;

            if (IsNeedRead(endelement))
                while (m_reader.Read())
                    if (m_reader.NodeType == XmlNodeType.EndElement && m_reader.LocalName == endelement)
                    {
                        ret = false;
                        break;
                    }
                    else if (m_reader.NodeType == XmlNodeType.Element)
                    {
                        elementName.Value = m_reader.LocalName;
                        ret = true;
                        break;
                    }

            return ret;
        }

        /// <summary>
        /// Read next element and returns different string value depend of type and name element.
        /// </summary>
        /// <param name="elementName"></param>
        /// <param name="endelement"></param>
        /// <returns></returns>
        public bool ReadCellElement(NullableString elementName, string endelement)
        {
            bool ret = false;

            if (IsNeedRead(endelement))
            {
                while (m_reader.Read())
                {
                    if (m_reader.NodeType == XmlNodeType.EndElement && m_reader.LocalName == endelement)
                    {
                        ret = false;
                        break;
                    }
                    else if (((m_reader.NodeType == XmlNodeType.Element)
                        && (m_reader.LocalName == VsdxConst.Cell)) 
                        || 
                        ((m_reader.NodeType == XmlNodeType.Element)
                        && (m_reader.LocalName == VsdxConst.Section)))
                    {
                        elementName.Value = m_reader.GetAttribute(VsdxConst.N);
                        ret = true;
                        break;
                    }
                    else if (m_reader.NodeType == XmlNodeType.Element)
                    {
                        if (m_reader.Name== "lc:Property")
                        {
                            elementName.Value = m_reader.Name;
                        }
                        else
                        {
                            elementName.Value = m_reader.LocalName;
                        }
                        ret = true;
                        break;
                    }
                }
            }
            return ret;
        }

        /// <summary>
        /// Read next element and returns different string value depend of type and name element.
        /// </summary>
        public bool ReadSectionElement(NullableString elementName, string endelement)
        {
            bool ret = false;

            if (IsNeedRead(endelement))
            {
                while (m_reader.Read())
                {
                    if (m_reader.NodeType == XmlNodeType.EndElement && m_reader.LocalName == endelement)
                    {
                        ret = false;
                        break;
                    }
                    else if ((m_reader.NodeType == XmlNodeType.Element)
                        && (m_reader.LocalName == VsdxConst.Cell))
                    {
                        elementName.Value = m_reader.GetAttribute(VsdxConst.N);
                        ret = true;
                        break;
                    }
                    else if ((m_reader.NodeType == XmlNodeType.Element)
                        && (m_reader.LocalName == VsdxConst.Row))
                    {
                        elementName.Value = VsdxConst.Row;
                        ret = true;
                        break;
                    }
                }
            }
            return ret;
        }

        /// <summary>
        /// Reads value of element. 
        /// </summary>
        /// <returns></returns>
        public string ReadTextValue()
        {
            string ret = "";
            if (IsNeedRead())
            {
                m_reader.Read();
                if (m_reader.NodeType == XmlNodeType.Text)
                    ret = m_reader.Value;
            }
            return ret;
        }
        /// <summary>
        /// Reads value of element as xml string. 
        /// </summary>
        /// <returns></returns>
        public string ReadWholeXmlValue(string endelement)
        {
            string ret = "";
            if (IsNeedRead(endelement))
            {
                m_reader.Read();
            
                ret += m_reader.ReadOuterXml();               

            }
            ret = ret.Replace(DiagramConst.xmlns2003_, ShareConst.Empty); //it is bug fixing. ReadOuterXml addes namespaces automatically.
            return ret;
        }
        /// <summary>
        /// Reads value of element as xml string. 
        /// </summary>
        /// <returns></returns>
        public string ReadXmlValue(string endelement)
        {
            string ret = "";
            if (IsNeedRead(endelement))
            {
                m_reader.Read();
                while (true)
                {
                    if (m_reader.NodeType == XmlNodeType.EndElement && m_reader.LocalName == endelement)
                        break;
                    ret += m_reader.ReadOuterXml();
                }

            }
            ret = ret.Replace(DiagramConst.xmlns2003_, ShareConst.Empty); //it is bug fixing. ReadOuterXml addes namespaces automatically.
            return ret;
        }

        

        /// <summary>
        /// Reads long value of element. 
        /// </summary>
        /// <returns></returns>
        public long ReadLongValue()
        {
            long ret = 0;

            if (IsNeedRead())
            {
                m_reader.Read();
                if (m_reader.NodeType == XmlNodeType.Text)
                    ret = long.Parse(m_reader.Value);
            }

            return ret;
        }

        /// <summary>
        /// Reads int value of element. 
        /// </summary>
        /// <returns></returns>
        public int ReadIntValue()
        {
            int ret = 0;

            if (IsNeedRead())
            {
                m_reader.Read();
                if (m_reader.NodeType == XmlNodeType.Text)
                    ret = int.Parse(m_reader.Value);
            }

            return ret;
        }

        

        /// <summary>
        /// Reads DateTime value of element. 
        /// </summary>
        /// <returns></returns>
        public DateTime ReadDateTimeUTCValue(DateTime default_)
        {
            DateTime ret = default_;

            if (IsNeedRead())
            {
                m_reader.Read();
                if (m_reader.NodeType == XmlNodeType.Text)
                    ret = MiscUtils.ParseUTC(m_reader.Value);
            }

            return ret;
        }

        /// <summary>
        /// Reads bool value of element. 
        /// </summary>
        /// <returns></returns>
        public BOOL ReadBoolValue()
        {
            BOOL ret = ShareConst.BoolDefault;

            if (IsNeedRead())
            {
                m_reader.Read();
                if (m_reader.NodeType == XmlNodeType.Text)
                    ret = VsdxUtils.TryParseStringBoolValue(m_reader.Value) ? BOOL.True : BOOL.False;
            }

            return ret;
        }

        /// <summary>
        /// Reads double value of element. 
        /// </summary>
        /// <returns></returns>
        public double ReadDoubleValue()
        {
            double ret = 0;

            if (IsNeedRead())
            {
                m_reader.Read();
                if (m_reader.NodeType == XmlNodeType.Text)
                    ret = double.Parse(m_reader.Value, CultureInfo.InvariantCulture);
            }

            return ret;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public byte[] ReadBase64Value()
        {
            byte[] ret = null;

            if (IsNeedRead())
            {
                m_reader.Read();
                if (m_reader.NodeType == XmlNodeType.Text)
                    ret = MiscUtils.Base64ToByteArray(m_reader.Value);
            }

            return ret;
        }

        public string ReadAttribute(string attribute, string default_)
        {
            string str = m_reader.GetAttribute(attribute);
            if (VsdxUtils.IsNull(str))//no attribute//net51432
                return default_;
            else
                return str;
        }
        public string ReadAttributeColor(string attribute, string default_)
        {
            string str = m_reader.GetAttribute(attribute);
            if (str == null)//no attribute
                return default_;
            else
                return str;
        }

        public long ReadAttributeLong(string attribute, long default_)
        {
            string str = m_reader.GetAttribute(attribute);
            long ret = default_;

            if (!VsdxUtils.IsNullOrThemed(str) && str.Length > 0)//no attribute
                ret = long.Parse(str);

            return ret;
        }

       

        public ushort ReadAttributeShort(string attribute, ushort default_)
        {
            string str = m_reader.GetAttribute(attribute);
            ushort ret = default_;

            if (!VsdxUtils.IsNullOrThemed(str) && str.Length > 0)//no attribute
                ret = ushort.Parse(str);
            return ret;
        }

        public int ReadAttributeInt(string attribute, int default_)
        {
            string str = m_reader.GetAttribute(attribute);
            int ret = default_;

            if (!VsdxUtils.IsNullOrThemed(str) && str.Length > 0)//no attribute app/CabinetLayoutDiagram_T-T040121_TOROS BSC_IZMIR.vsdx <Cell N="BeginArrowSize" V="2.0"/>
            {
                double v = MiscUtils.ParseDouble(str);
                ret = (int)v;                
            }
            return ret;
        }

        
        public uint ReadAttributeInt(string attribute, uint default_)
        {
            string str = m_reader.GetAttribute(attribute);
            uint ret = default_;

            if (!VsdxUtils.IsNullOrThemed(str) && str.Length > 0)//no attribute
                ret = uint.Parse(str);

            return ret;
        }

        public DateTime ReadAttributeDateTime(string attribute, DateTime default_)
        {
            string str = m_reader.GetAttribute(attribute);
            DateTime ret = default_;

            if (!VsdxUtils.IsNullOrThemed(str) && str.Length > 0)//no attribute
                ret = MiscUtils.StrToDate(str, default_);

            return ret;
        }



        public BOOL ReadAttributeBool(string attribute, BOOL default_)
        {
            string str = m_reader.GetAttribute(attribute);
            BOOL ret = default_;

            if (!VsdxUtils.IsNullOrThemed(str) && str.Length > 0)//no attribute
                ret = VsdxUtils.TryParseStringBoolValue(str) ? BOOL.True : BOOL.False;
            return ret;
        }

        public double ReadAttributeDouble(string attribute, double default_)
        {
            string str = m_reader.GetAttribute(attribute);
            double ret = default_;

            if (!VsdxUtils.IsNullOrThemed(str) && str.Length > 0 && !VsdxUtils.IsInd(str))//no attribute
            {
                if (str.EndsWith("PT"))
                {
                    str = str.Substring(0, str.Length - 2);
                }
                ret = double.Parse(str, System.Globalization.CultureInfo.InvariantCulture);
            }

            return ret;
        }

        public Guid ReadAttributeGuid(string attribute, Guid default_)
        {
            string str = m_reader.GetAttribute(attribute);
            Guid ret = default_;

            if (!VsdxUtils.IsNullOrThemed(str))//no attribute
                ret = new Guid(str.Trim(new char[]{'{','}'}));

            return ret;
        }

        public Color LoadSRGBColor()
        {
            Color ret = Color.Empty;
            if (ReadElement(VsdxConst.Themes.SrgbClr))
            {
                string sColor = ReadAttribute(VsdxConst.Themes.Val, ShareConst.Empty);
                if (sColor.Length > 0)
                {
                    ret = MiscUtils.ColorFromString("#" + sColor);
                }
            }
            return ret;
        }

        public override void Dispose()
        {
            if (m_reader != null)
                m_reader.Close();
        }

        public ForeignData GetImage(string relId)
        {
            if (this.m_Images != null && m_Images.ContainsKey(relId) && m_Images[relId] != null)
            {
                DataImpOleObject ole = (DataImpOleObject)m_Images[relId];

                return ole.foreignData;
            }
            return null;
        }

        #endregion

        #region Private methods
        private bool IsNeedRead(string endelement)
        {
            if (m_reader.IsEmptyElement && m_reader.LocalName == endelement)
                return false;
            else
                return true;
        }

        private bool IsNeedRead()
        {
            if (m_reader.NodeType == XmlNodeType.Element && m_reader.IsEmptyElement == false)
                return true;
            else
                return false;
        }

        
        #endregion


    }
}
