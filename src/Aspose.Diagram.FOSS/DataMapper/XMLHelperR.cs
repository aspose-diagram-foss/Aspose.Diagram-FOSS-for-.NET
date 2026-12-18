using System;
using System.Xml;

using Aspose.Diagram.Internal.Rendering;
using System.IO;

namespace Aspose.Diagram
{
	/// <summary>
	/// This class is wrapper for working with XML.
	/// It encapsulates XML libraries we use.
	/// </summary>
    internal class XMLHelperR : XMLHelper
	{
		
		#region Private fields
		private XmlTextReader m_reader;

		#endregion

		#region Public Constructors 
		public XMLHelperR(string path)
		{
			m_reader = new XmlTextReader(path);
			m_reader.WhitespaceHandling = WhitespaceHandling.None;
		}

        public XMLHelperR(Stream stream)
        {
            m_reader = new XmlTextReader(stream);
            m_reader.WhitespaceHandling = WhitespaceHandling.None;
        }
		#endregion

		#region Public properties
        /// <summary>
        /// Are there attributes
        /// </summary>
        /// <returns></returns>
        public bool AreThereAttrs
        {
            get
            {
                return m_reader.AttributeCount > 0 ? true : false;
            }
            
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
        public DateTime ReadDateTimeValue(DateTime default_)
        {
            DateTime ret = default_;

            if (IsNeedRead())
            {
                m_reader.Read();
                if (m_reader.NodeType == XmlNodeType.Text)
                    ret = MiscUtils.StrToDate(m_reader.Value, default_);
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
                {
                    if (m_reader.Value == "null")
                    {
                        return BOOL.False;
                    }
                    else
                    {
                        ret = MiscUtils.ParseDouble(m_reader.Value) == 0 ? BOOL.False : BOOL.True;
                    }
                    
                }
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
                    MiscUtils.TryParse(m_reader.Value, out ret);
              }
            //hotfix - on W7 GDI rendering doesn't working with NAN
            return double.IsNaN(ret) ? double.MinValue : ret;
        }

	    public string ReadAttribute(string attribute, string default_)
		{
            string str = m_reader.GetAttribute(attribute);
			if(str == null)//no attribute
				return default_;
			else
				return str;
		}

		public long ReadAttributeLong(string attribute, long default_)
		{
            string str = m_reader.GetAttribute(attribute);
			long ret = default_;

			if(str != null)//no attribute
				ret = long.Parse(str); 

			return ret;
		}

		public int ReadAttributeInt(string attribute, int default_)
		{
            string str = m_reader.GetAttribute(attribute);
			int ret = default_;

			if(str != null)//no attribute
				ret = int.Parse(str); 

			return ret;
		}

        

        public DateTime ReadAttributeDateTime(string attribute, DateTime default_)
        {
            string str = m_reader.GetAttribute(attribute);
            DateTime ret = default_;

            if (str != null)//no attribute
                ret = MiscUtils.StrToDate(str, default_);

            return ret;
        }



		public BOOL ReadAttributeBool(string attribute, BOOL default_)
		{
            string str = m_reader.GetAttribute(attribute);
			BOOL ret = default_;

			if(str != null)//no attribute
				ret = int.Parse(str) == 0 ? BOOL.False : BOOL.True; 

			return ret;
		}

        public override void Dispose()
		{
            if (m_reader != null)
                m_reader.Close();
           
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
