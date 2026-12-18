using System;
using System.IO;
using System.Text;
using Aspose.Diagram.OpenXML;

namespace Aspose.Diagram
{
    internal enum Ns
    {
        Ns2003,
        Ns2006,
        Ns2010
    }
     /// <summary>
	/// This class is wrapper for working with XML.
	/// It encapsulates XML libraries we use.
	/// </summary>
    internal class XMLHelperW : XMLHelper
	{
		
		#region Private fields
		private XmlTextWriter m_writer;
		#endregion

		#region Public Constructors 
		public XMLHelperW(string path)
		{
            m_writer = new XmlTextWriter(path, new UTF8Encoding(false));

		}
        public XMLHelperW(Stream stream)
        {
            m_writer = new XmlTextWriter(stream, new UTF8Encoding(false), false); 
        }
		#endregion

        #region Public Properties
        #endregion

        #region Public Methods

        public void WriteElementStart(string element)
        {
            WriteElementStart(element, Ns.Ns2003);
        }

        public void WriteElementStart(string element, Ns ns)
        {
            if (ns == Ns.Ns2003)
                m_writer.WriteStartElement(element);
            else if (ns == Ns.Ns2006)
                WriteElementStart(DiagramConst.vx, element, DiagramConst.xmlns2006);
            else
                WriteElementStart(DiagramConst.v14, element, DiagramConst.xmlns2010);
        }

        public void WriteElementValue(string value)
        {
            if (MiscUtils.EmptyOrNull(value))
                return;
            m_writer.WriteString(value);
        }

        public void WriteElementValue(int value)
        {
            if (value == ShareConst.IntDefault)
                return;
            m_writer.WriteString(value.ToString());
        }

        
        public void WriteElementValue(double value)
        {
            if (value == ShareConst.DoubleDefault)
                return;
            m_writer.WriteString(MiscUtils.DoubleToString(value));
        }

        

        public void WriteElementBoolValue(BOOL value)
        {
            if (value == ShareConst.BoolDefault)
                return;
            m_writer.WriteString(value == BOOL.False ? "0" : "1");
        }

        public void WriteElementValue(DateTime value)
        {
            if (value == DateTime.MinValue)
                return;
            m_writer.WriteString(MiscUtils.DateToIsoString(value));
        }

       
        public void WriteAttribute(string attr, string value)
        {
            if (MiscUtils.EmptyOrNull(value))
                return;
            m_writer.WriteAttributeString(attr, value);
        }
        

        public void WriteAttribute(string attr, long value)
        {
            if (value == ShareConst.LongDefault)
                return;
            m_writer.WriteAttributeString(attr, XMLMapperHelper.CvtToString(value));
        }


        public void WriteAttributeBool(string attr, BOOL value)
        {
            if(value == ShareConst.BoolDefault)
                return;
            m_writer.WriteAttributeString(attr, value == BOOL.False ? "0" : "1");
        }

        
        public void WriteAttribute(string attr, int value)
        {
            if (value == ShareConst.IntDefault)
                return;
            m_writer.WriteAttributeString(attr, XMLMapperHelper.CvtToString(value));
        }

        public void WriteAttribute(string attr, DateTime value)
        {
            if (value == DateTime.MinValue)
                return;
            m_writer.WriteAttributeString(attr, MiscUtils.DateToIsoString(value));
        }

        public void WriteElementEnd()
        {
            m_writer.WriteEndElement();
        }

        public override void  Dispose()
        {
            if (m_writer != null)
                m_writer.Close();
        }

        public  void Close()
        {
            if (m_writer != null)
                m_writer.Close();
        }
        #endregion

        #region Private Methods
        public void WriteElementStart(string prefix, string element, string ns)
        {
            m_writer.WriteStartElement(prefix, element, ns);
        }

        #endregion
    }
}
