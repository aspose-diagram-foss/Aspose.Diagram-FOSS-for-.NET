using System;
using System.IO;

namespace Aspose.Diagram
{
	/// <summary>
    /// Mapper for ForeignData class (Vsdx).
	/// </summary>
    internal class ForeignDataMapperVsdx : VsdxMapper
	{

		#region Private fields
        private ForeignData m_ForeignData;
		#endregion

		#region Public Constructors 
        public ForeignDataMapperVsdx(ForeignData foreignData, VsdxXmlHelper xmlHelper)
            : base(foreignData.Node, xmlHelper)
		{
            m_ForeignData = foreignData;
		}
		#endregion

		#region Protected methods

        protected override void ReadChildElements()
        {
            NullableString element = new NullableString();
            element.Value = "";
            while (m_vsdxXmlHelperR.ReadElement(element, Node.NodeName))//some element exist 
            {
                if (element.Value == VsdxConst.Rel)
                {
                    LoadImage();
                }

            }
        }
        protected override void ReadAttributes()
        {
            m_ForeignData.ForeignType = MiscUtils.ForeignTypeFromString(XmlHelperR.ReadAttribute(DGConst.ForeignDataConst.ForeignType, MiscUtils.ForeignTypeToString(m_ForeignData.ForeignType)));
            m_ForeignData.ObjectType = (ObjectType)XmlHelperR.ReadAttributeInt(DGConst.ForeignDataConst.ObjectType, (int) m_ForeignData.ObjectType);
            m_ForeignData.ShowAsIcon = XmlHelperR.ReadAttributeBool(DGConst.ForeignDataConst.ShowAsIcon, m_ForeignData.ShowAsIcon);
            m_ForeignData.ObjectWidth = XmlHelperR.ReadAttributeDouble(DGConst.ForeignDataConst.ObjectWidth, m_ForeignData.ObjectWidth);
            m_ForeignData.ObjectHeight = XmlHelperR.ReadAttributeDouble(DGConst.ForeignDataConst.ObjectHeight, m_ForeignData.ObjectHeight);
            m_ForeignData.MappingMode = XmlHelperR.ReadAttributeInt(DGConst.ForeignDataConst.MappingMode, m_ForeignData.MappingMode);
            m_ForeignData.ExtentX = XmlHelperR.ReadAttributeDouble(DGConst.ForeignDataConst.ExtentX, m_ForeignData.ExtentX);
            m_ForeignData.ExtentY = XmlHelperR.ReadAttributeDouble(DGConst.ForeignDataConst.ExtentY, m_ForeignData.ExtentY);
            m_ForeignData.CompressionType = MiscUtils.CompressionTypeFromString(XmlHelperR.ReadAttribute(DGConst.ForeignDataConst.CompressionType, MiscUtils.CompressionTypeToString(m_ForeignData.CompressionType)));
            m_ForeignData.CompressionLevel = XmlHelperR.ReadAttributeDouble(DGConst.ForeignDataConst.CompressionLevel, m_ForeignData.CompressionLevel);      
        }

        


	    #endregion

		#region Private methods

        public void LoadImage()
        {
            string imgRelId = XmlHelperR.ReadAttribute(VsdxConst.RelId, string.Empty);
            m_ForeignData.RelID = imgRelId;
            ForeignData data = XmlHelperR.GetImage(imgRelId);
            if (data == null)
            {
                return;
            }
            m_ForeignData.ImageData = data.ImageData;
            m_ForeignData.InnerFileFormatType = data.InnerFileFormatType;
            m_ForeignData.SetInternalObjectData(data.ObjectData);
            m_ForeignData.ObjectSourceFullName = data.ObjectSourceFullName;
            m_ForeignData.Value = data.ImageData;
            m_ForeignData.RelMap = data.RelMap;
            if (data.ObjectData != null)
            {
                m_ForeignData.SetInternalVsdxValue(data.ObjectData);
                if (data.ObjectSourceFullName != null && data.ObjectSourceFullName.IndexOf(".doc") != -1 && data.ObjectData.Length >0x1000)
                {
                    SetDocData(data.ObjectData);
                }
                m_ForeignData.SetInternalValue(data.ObjectData);
            }


            if (m_ForeignData.ForeignType == ForeignType.Ink)
            {
                try
                {
                    ISFParser parser = new ISFParser(new MemoryStream(m_ForeignData.ObjectData));

                    InkObject inkObject = parser.Parse();
                    m_ForeignData.InkObjectData = inkObject;
                }
                catch (Exception )
                {
                    //ignored
                }

            }

            
        }

	    private void SetDocData(byte[] data)
	    {
            data[0x451] = 9;
            data[0x452] = 2;
            data[0x458] = 0xc0;
            data[0x45f] = 0x46;
	    }
		#endregion
	}
}
