using System;
using System.IO;
using Aspose.Diagram.Ss;
using System.Collections;
using Aspose.Diagram.Images;

namespace Aspose.Diagram
{
   
	/// <summary>
    /// Contains a MIME (Multipurpose Internet Mail Extensions) encoded BLOB of picture data, such as Windows metafile, bitmap, or OLE data.
	/// </summary>
    public class ForeignData
	{
		#region Private fields
        private ForeignType m_ForeignType = ForeignType.Undefined;
        private ObjectType m_ObjectType = ObjectType.Undefined;
        private BOOL m_ShowAsIcon = ShareConst.BoolDefault;
	    private double m_ObjectWidth = ShareConst.DoubleDefault;
        private double m_ObjectHeight = ShareConst.DoubleDefault;
        private int m_MappingMode = ShareConst.IntDefault;
        private double m_ExtentX = ShareConst.DoubleDefault;
        private double m_ExtentY = ShareConst.DoubleDefault;
        private CompressionType m_CompressionType = CompressionType.No;
        private double m_CompressionLevel = 0;
        private string m_relid ;
        private Hashtable m_relMap = new Hashtable(); 
	    private byte[] m_Value;
        internal byte[] m_vsdxValue;
        private byte[] m_ImageData;
        private byte[] m_ObjectData;//for uncompress shape data
        private Node m_Node;
        internal FileSystem m_CompoundFile;
        internal bool m_IsLoadingVsd = false;
        internal bool m_IsNotDoc = false;
        #endregion

        #region Public Constructors 
        //for reading vsdx
        internal ForeignData()
        {
 
        }
        internal ForeignData(Node parent)
        {
            m_Node = new ForeignDataNode(this, parent);
		}
		#endregion

		#region Public properties
        internal Node Node
        {
            get { return m_Node; }
        }

        internal string NodeName
        {
            get { return DGConst.ForeignDataConst.ForeignData; }
        }

        internal string RelID
        {
            get { return this.m_relid; }
            set { m_relid = value; }

        }

        internal Hashtable RelMap
        {
            get { return this.m_relMap; }
            set { m_relMap = value; }

        }

        /// <summary>
        /// Represents image of ole object as byte array.
        /// </summary>
        public byte[] ImageData
        {
            get { return m_ImageData; }
            set { m_ImageData = value; }
        }

        private InkObject m_InkObjectData;
        /// <summary>
        /// Represents inkobject of ink.
        /// </summary>
        internal InkObject InkObjectData
        {
            get { return m_InkObjectData; }
            set { m_InkObjectData = value; }
        }


        /// <summary>
        /// Represents embedded ole object data as byte array.
        /// </summary>
        public byte[] ObjectData
        {
            get { return m_ObjectData; }
            set 
            {
                m_ObjectData = value;
                if (m_ObjectData != null)
                {
                    this.SetInternalVsdxValue(m_ObjectData);

                    using (MemoryStream ms = new MemoryStream(this.m_ObjectData))
                    {
                        FileFormatInfo info = FileFormatUtil.DetectFileFormat(ms);
                        if (!this.m_IsNotDoc)
                        {
                            this.InnerFileFormatType = info.FileFormatType;
                        }
                        string extension = FileFormatUtil.FileFormatToExtension(this.InnerFileFormatType, ".bin");
                        if (ObjectSourceFullName != null)
                        {
                            int index = this.ObjectSourceFullName.IndexOf('.');
                            if (index != -1)
                            {
                                this.ObjectSourceFullName = this.ObjectSourceFullName.Substring(0, index) + extension;
                            }
                        }
                    }
                }
            }
        }

        
        internal byte[] ToOle10NativeData()
        {
            if (this.ObjectSourceFullName == null || this.ObjectSourceFullName == "")
            {
                if (this.m_ObjectData == null || this.m_ObjectData.Length == 0)
                {
                    return new byte[0];
                }
                int length = this.m_ObjectData.Length;
                byte[] data = new byte[length + 4];
                Array.Copy(BitConverter.GetBytes(length), 0, data, 0, 4);

                Array.Copy(this.m_ObjectData, 0, data, 4, this.m_ObjectData.Length);
                return data;
            }
            else
            {
                string sourceName = this.ObjectSourceFullName;
                int index = sourceName.LastIndexOf('\\');
                string fileName1 = sourceName.Substring(index + 1);


                byte[] byteFileName1 = System.Text.Encoding.Default.GetBytes(fileName1);
                byte[] byteSourceName = System.Text.Encoding.Default.GetBytes(this.ObjectSourceFullName);
                int length = byteSourceName.Length * 2 + byteFileName1.Length + 19 + this.m_ObjectData.Length;
                byte[] data = new byte[length + 4];

                Array.Copy(BitConverter.GetBytes(length), 0, data, 0, 4);
                int pos = 4;
                data[pos] = 2;
                pos += 2;

                Array.Copy(byteFileName1, 0, data, pos, byteFileName1.Length);
                pos += byteFileName1.Length + 1;

                Array.Copy(byteSourceName, 0, data, pos, byteSourceName.Length);
                pos += byteSourceName.Length + 1;

                data[pos + 2] = 3;
                pos += 4;
                Array.Copy(BitConverter.GetBytes(byteSourceName.Length + 1), 0, data, pos, 4);
                pos += 4;


                Array.Copy(byteSourceName, 0, data, pos, byteSourceName.Length);
                pos += byteSourceName.Length + 1;

                Array.Copy(BitConverter.GetBytes(this.m_ObjectData.Length), 0, data, pos, 4);
                pos += 4;

                Array.Copy(this.m_ObjectData, 0, data, pos, this.m_ObjectData.Length);

                return data;
            }
        }
        internal void SetOle10NativeContent(MemoryStream ole10Data)
        {

            byte[] data = ole10Data.ToArray();
            if (data.Length == 0)
            {
                return;
            }

            int totalLength = BitConverter.ToInt32(data, 0);
            //// Read first header, should be 02 00 (have no idea what does this header mean).
            int header1 = BitConverter.ToInt16(data, 4);

            if (header1 != 2)
            {
                //check doc header.
                int contentLength = totalLength;
                //reader.ReadBytes(contentLength);
                byte[] content = new byte[contentLength];
                Array.Copy(data, 4, content, 0, contentLength);
                this.m_ObjectData = content;
                return;
            }
            else
            {
                int pos = 6;
                // Read file name 1.
                string filename1 = ReadAsciizString(data, ref pos);
                
                this.m_objectSourceFullName = ReadAsciizString(data, ref pos);
                
                pos += 8;
                
                SkipAsciiString(data, ref pos);
                
                if (pos >= data.Length-4)
                {
                    return;
                }
                int contentLength = BitConverter.ToInt32(data, pos);
                pos += 4;

                byte[] content = new byte[contentLength];
                Array.Copy(data, pos, content, 0, contentLength);
                this.m_ObjectData = content;
            }


        }
        internal void SetInternalVsdxValue(byte[] value)
        {
            this.m_vsdxValue = new byte[value.Length];
            Array.Copy(value, 0, m_vsdxValue, 0, value.Length);
        }
        internal void SetInternalValue(byte[] value)
        {
            this.m_Value = value;
        }
        internal void SetInternalObjectData(byte[] value)
        {
            this.m_ObjectData = value;
            if (FileFormatUtil.IsCompundFile(value))
            {
                MemoryStream ms = new MemoryStream(value);

                Aspose.Diagram.Ss.FileSystem fs = new FileSystem(ms);
                FileFormatInfo info = FileFormatUtil.GetFileType(null, null, fs.Root);
                MemoryStorage memoryStorage = fs.Root;
                this.InnerFileFormatType = info.FileFormatType;
                
                switch (info.FileFormatType)
                {
                    case FileFormatType.Ole10Native:
                        {
                            ms = memoryStorage.GetStream("\x0001Ole10Native");
                            
                            this.SetOle10NativeContent(ms);
                        }
                        break;
                    case FileFormatType.Doc:
                        {
                            memoryStorage.Remove("\x0001Ole");
                        }
                        break;
                    case FileFormatType.Unknown:
                        {
                            ms = memoryStorage.GetStream("CONTENTS");

                            if (ms != null)
                            {
                                this.m_ObjectData = ms.ToArray();
                            }

                        }
                        break;
                    default:
                        break;
                }
            }
        }
        internal void SetForeignType()
        {
            ImageTypeCore type = ImageUtil.GetImageType(Value);
            switch (type)
            {
                case ImageTypeCore.Bmp:
                    this.ForeignType = ForeignType.Bitmap;
                    break;
                case ImageTypeCore.Emf:
                case ImageTypeCore.Wmf:
                    this.ForeignType = ForeignType.EnhMetafile;
                    break;
                case ImageTypeCore.Jpeg:
                    this.ForeignType = ForeignType.Bitmap;
                    this.CompressionType = CompressionType.JPEG;
                    this.CompressionLevel = 0.05;
                    break;
                case ImageTypeCore.Png:
                    this.ForeignType = ForeignType.Bitmap;
                    this.CompressionType = CompressionType.PNG;
                    break;
                case ImageTypeCore.Gif:
                    this.ForeignType = ForeignType.Bitmap;
                    this.CompressionType = CompressionType.GIF;
                    break;
                case ImageTypeCore.Tiff:
                    this.ForeignType = ForeignType.Bitmap;
                    this.CompressionType = CompressionType.TIFF;
                    break;
                default:
                    break;
            }
        }

            internal static string ReadAsciizString(byte[] data, ref int pos)
        {
            int index = pos;
            bool hasUnicode = false;
            while (true)
            {
                if (data[pos] > 127)
                {
                    hasUnicode = true;
                }
                if (data[pos++] == '\0')
                {
                    break;
                }
            }
            if (hasUnicode)
            {
                return System.Text.Encoding.Default.GetString(data, index, pos - index - 1);
            }
            else
            {
                return System.Text.Encoding.ASCII.GetString(data, index, pos - index - 1);
            }

        }

        internal static void SkipAsciiString(byte[] data, ref int pos)
        {
            while (true)
            {
                if (data[pos++] == '\0')
                {
                    break;
                }
            }
        }

        internal void CopyImageData(MemoryStream OlePres)
        {
            if (OlePres.Length < 102)
            {
                return;
            }
            byte[] data = OlePres.GetBuffer();
            int num = 102;
            if (data[0] == 0xff
               && data[1] == 0xff
               && data[2] == 0xff
               && data[3] == 0xff
               && data[4] == 0x03
               && data[17] == 0xff
               && data[18] == 0xff
               && data[40] == 0x01
               && data[42] == 0x09
               && data[102] !=0x01
               && data[106] != 0x6c)//emf
            {
                num = 40; 
            }

            this.m_ImageData = new byte[(int)OlePres.Length - num];
            byte[] test = new byte[(int)OlePres.Length - num];
            Array.Copy(OlePres.GetBuffer(), num, this.m_ImageData, 0, (int)OlePres.Length - num);

            

            int j = 0;
            for (int i = 0; i < m_ImageData.Length - 8; i++)
            {
                //need delete the start byte,need more investigtion
                if ((m_ImageData[i] == 0x16
                    && m_ImageData[i + 1] == 0x10
                    && m_ImageData[i + 2] == 0x00
                    && m_ImageData[i + 3] == 0x00
                    && m_ImageData[i + 10] == 0x57
                    && m_ImageData[i + 11] == 0x4D
                    && m_ImageData[i + 12] == 0x46
                    && m_ImageData[i + 13] == 0x43)
                    ||
                    (m_ImageData[i] == 0x2C
                    && m_ImageData[i + 1] == 0x07
                    && m_ImageData[i + 2] == 0x00
                    && m_ImageData[i + 3] == 0x00)
                       ||
                    (m_ImageData[i] == 0x72
                    && m_ImageData[i + 1] == 0x07
                    && m_ImageData[i + 2] == 0x00
                    && m_ImageData[i + 3] == 0x00)
                    
                    ||
                   
                    (
                       m_ImageData[i] != 0x0a
                       && m_ImageData[i] != 0x0b
                       && m_ImageData[i] != 0x12
                    && m_ImageData[i + 2] == 0x00
                    && m_ImageData[i + 3] == 0x00
                    && m_ImageData[i + 4] == 0x26
                    && m_ImageData[i + 5] == 0x06
                    && m_ImageData[i + 6] == 0x0F
                    && m_ImageData[i + 7] == 0x00
                    && m_ImageData[i + 8] != 0x16
                    )
                    )
                {
                    i += 44;
                }
              
                if (i < m_ImageData.Length)
                {
                    test[j] = m_ImageData[i];
                    j++;
                }
            }

            
            if (test.Length > 0 && test[0] != 1 &&test[0] != 0xff)
            {          
                m_ImageData = null;
                return;
            }
            m_ImageData = new byte[test.Length];
            

            Array.Copy(test, 0, m_ImageData, 0, (int)m_ImageData.Length);

            
        }

        internal void SetPictureData()
        {
            try
            {
                byte[] temp = this.m_Value;
                 MemoryStream ms = new MemoryStream(this.m_Value);
                if (m_Value[0] == 0x42 && m_Value[1] == 0x4d)
                {
                    m_Value = ImageUtil.RepairBmpHeader(m_Value);
                }


                FileSystem fileSystem = new FileSystem(ms);
                MemoryStorage root = fileSystem.Root;
                MemoryStream OlePres = root.GetStream("OlePres000");
                MemoryStream OlePresN = root.GetStream("OlePres001");
                MemoryStream Ole10Native = root.GetStream("Ole10Native");
                MemoryStream pkg = root.GetStream("Package");
                MemoryStream o = root.GetStream("CompObj");
                MemoryStream le = root.GetStream("Ole");
                MemoryStream visioStream = root.GetStream("VisioDocument");
                MemoryStream contents = root.GetStream("CONTENTS");
                

                if (visioStream != null)
                {
                    
                    this.m_ObjectData = visioStream.ToArray();
                    return;
                }

                if (root.GetStream("WordDocument") != null)
                {
                    MemoryStream word = root.GetStream("WordDocument");

                    if (OlePres != null)
                    {
                        byte[] data = OlePres.ToArray();
                        if (data[0] == 0xff && data[1] == 0xff && data[2] == 0xff && data[3] == 0xff)
                        {
                            byte[] pngByte = ImageUtil.ExtractPngFromBytes(word.ToArray());
                            if (pngByte != null)
                            {
                                Array.Copy(pngByte, ImageData, pngByte.Length);
                                this.m_IsNotDoc = true;
                            }
                            else
                            {
                                m_oleFileType = FileFormatType.Doc;
                            }
                        }
                        else
                        {
                            m_oleFileType = FileFormatType.Doc;
                        }

                        this.m_ObjectData = this.m_Value;

                    }
                    else
                    {
                        m_oleFileType = FileFormatType.Doc;
                        this.m_ObjectData = this.m_Value;
                    }
                }

                if (pkg != null)
                {
                    ObjectData = pkg.ToArray(); 
                }
                if (contents != null && OlePres != null)
                {
                    ObjectData = contents.ToArray();
                    if (this.InnerFileFormatType == FileFormatType.Pdf)
                    {
                        SetInternalVsdxValue(temp);
                    }
                }
                if (OlePres != null)
                {
                    if (!this.m_IsNotDoc)
                    {
                        CopyImageData(OlePres);
                        if (OlePresN != null)
                        {
                            CopyImageData(OlePresN);
                        }
                    }
                }
                else if (Ole10Native!= null)
                {
                    byte[] data = Ole10Native.GetBuffer();
                    int totalLength = BinUtils.ReadInt(data, 0);
                    int header1 = BinUtils.ReadShort(data, 4);
                    if (header1 != 2)
                    {
                        this.m_ImageData = new byte[data.Length - 4];
                        Array.Copy(data, 4, this.m_ImageData, 0, data.Length - 4);
                        
                    }
                    else
                    {
                        int pos = 6;
                        // Read file name 1.
                        string filename1 = ReadAsciizString(data, ref pos);
                        
                        this.m_objectSourceFullName = ReadAsciizString(data, ref pos);
                        
                        pos += 8;
                        
                        SkipAsciiString(data, ref pos);
                        
                        int contentLength = BitConverter.ToInt32(data, pos);
                        pos += 4;
                        if (contentLength < 0 || contentLength > data.Length)
                        {
                            contentLength = totalLength;
                            
                            byte[] content0 = new byte[contentLength];
                            Array.Copy(data, 4, content0, 0, contentLength);
                            this.m_ObjectData = content0;
                            return;
                        }
                        byte[] content = new byte[contentLength];
                        Array.Copy(data, pos, content, 0, contentLength);
                        this.m_ObjectData = content;
                    }
                }
               
            }
            catch (Exception )
            {

                this.m_ImageData = this.m_Value;
                if(this.ForeignType == ForeignType.Ink && this.m_ObjectData == null)
                {
                    this.m_ObjectData = this.m_Value;
                    m_ImageData = null;
                }
                
            }

        }

        /// <summary>
        /// Is default state of object
        /// </summary>
        internal bool IsDefault
        {
            get
            {
                return m_ForeignType == ForeignType.Undefined &&
                       m_ObjectType == ObjectType.Undefined &&
                       m_ShowAsIcon == ShareConst.BoolDefault &&
                       m_ObjectWidth == ShareConst.DoubleDefault &&
                       m_ObjectHeight == ShareConst.DoubleDefault &&
                       m_MappingMode == ShareConst.IntDefault &&
                       m_ExtentX == ShareConst.DoubleDefault &&
                       m_ExtentY == ShareConst.DoubleDefault &&
                       m_CompressionType == CompressionType.No &&
                       m_CompressionLevel == 0 &&
                       m_Value == null;
            }
        }

	    /// <summary>
	    /// Data type.
	    /// </summary>
	    public ForeignType ForeignType
	    {
	        get { return m_ForeignType; }
	        set { m_ForeignType = value; }
	    }

	    /// <summary>
	    /// If the ForeignType attribute is "Object", the ForeignData element must also have an ObjectType attribute.
	    /// </summary>
	    public ObjectType ObjectType
	    {
	        get { return m_ObjectType; }
	        set { m_ObjectType = value; }
	    }

	    /// <summary>
	    /// This attribute is only meaningful if the foreign data is an OLE2 embedded object.
	    /// </summary>
	    public BOOL ShowAsIcon
	    {
	        get { return m_ShowAsIcon; }
	        set { m_ShowAsIcon = value; }
	    }

	    /// <summary>
	    /// This attribute is only meaningful if the foreign data is an OLE2 embedded object. The value expresses the width of the object in page units.
	    /// </summary>
	    public double ObjectWidth
	    {
	        get { return m_ObjectWidth; }
	        set { m_ObjectWidth = value; }
	    }

	    /// <summary>
	    /// This attribute is only meaningful if the foreign data is an OLE2 embedded object. The value expresses the height of the object in page units.
	    /// </summary>
	    public double ObjectHeight
	    {
	        get { return m_ObjectHeight; }
	        set { m_ObjectHeight = value; }
	    }

	    /// <summary>
	    /// This attribute is only meaningful if the foreign data is a metafile. The value indicates the metafile mapping mode.
	    /// </summary>
	    public int MappingMode
	    {
	        get { return m_MappingMode; }
	        set { m_MappingMode = value; }
	    }

	    /// <summary>
	    /// This attribute is only meaningful if the foreign data is a metafile. The value indicates the horizontal extent of the metafile.
	    /// </summary>
	    public double ExtentX
	    {
	        get { return m_ExtentX; }
	        set { m_ExtentX = value; }
	    }

	    /// <summary>
	    /// This attribute is only meaningful if the foreign data is a metafile. The value indicates the vertical extent of the metafile.
	    /// </summary>
	    public double ExtentY
	    {
	        get { return m_ExtentY; }
	        set { m_ExtentY = value; }
	    }

	    /// <summary>
	    /// This attribute is only meaningful if the foreign data is a raster-based foreign object, such as a DIB, JPG, PNG, TIFF, or GIF file. The value indicates the type of compression applied to the file.
	    /// </summary>
	    public CompressionType CompressionType
	    {
	        get { return m_CompressionType; }
	        set { m_CompressionType = value; }
	    }

	    /// <summary>
	    /// This attribute is only meaningful if the foreign data is a raster-based foreign object, such as a DIB, JPG, PNG, TIFF, or GIF file. The value indicates the level of compression applied to the file. Compression level is measured in hundreds of a percent.
	    /// </summary>
	    public double CompressionLevel
	    {
	        get { return m_CompressionLevel; }
	        set { m_CompressionLevel = value; }
	    }
        /// <summary>
        /// Contains a MIME (Multipurpose Internet Mail Extensions) encoded BLOB of picture data, such as Windows metafile, bitmap, or OLE data.
        /// </summary>
	    public byte[] Value
	    {
            get
            {
               
                return m_Value;
            }
	        set 
            {
                m_Value = value;
                SetPictureData();
            }
	    }


	    private FileFormatType m_oleFileType = FileFormatType.Unknown;
        /// <summary>
        /// Gets and sets the file type of the embedded ole object data
        /// </summary>
        internal FileFormatType InnerFileFormatType
        {
            get
            {
                InitSettings();
                return m_oleFileType;
            }
            set
            {
                m_oleFileType = value;
            }
        }

        internal void InitSettings()
        {

            FileFormatInfo info = null;
            if (this.m_oleFileType != FileFormatType.Unknown)
            {
                return;
            }

            if (this.m_objectSourceFullName != null)
            {
                this.InnerFileFormatType = FileFormatUtil.ExtensionToFileFormatFormat(Path.GetExtension(this.m_objectSourceFullName).Substring(1), FileFormatType.Unknown);
            }
            else if (this.m_ObjectData != null)
            {

                using (MemoryStream ms = new MemoryStream(this.m_ObjectData))
                {
                    info = FileFormatUtil.DetectFileFormat(ms);
                    this.InnerFileFormatType = info.FileFormatType;
                }
            }
            else
            {
                this.InnerFileFormatType = FileFormatType.Unknown;
            }
                         

        }

        internal string m_objectSourceFullName;
        /// <summary>
        /// Returns the source full name of the source file for the linked OLE object.
        /// </summary>
        /// <remarks>Only supports setting the source full name when the file type is OleFileType.Unknown.
        /// Such as wav file ,avi file..etc..
        /// </remarks>
        public string ObjectSourceFullName
        {
            get
            {
                return this.m_objectSourceFullName;
            }
            set
            {
                this.m_objectSourceFullName = value;
                      
            }
        }


#endregion
#region Internal Class

        internal class ForeignDataNode : Node
        {
#region Private fields
            private ForeignData m_obj;
#endregion

#region Public Constructors
            internal ForeignDataNode(ForeignData obj, Node parent)
                : base(obj.NodeName, parent)
            {
                m_obj = obj;
            }

            internal ForeignDataNode(ForeignData obj)
                : this(obj, null)
            {
            }
#endregion

#region Public Properties
            internal override bool IsDefault
            {
                get { return m_obj.IsDefault; }
            }
#endregion
        }
#endregion


#region ICloneable Members
        /// <summary>
        /// Creates deep copy of this instance.
        /// </summary>
        /// <returns></returns>
        public object Clone()
        {
            ForeignData copy = new ForeignData(Node);
            copy.m_CompressionLevel = this.m_CompressionLevel;
            copy.m_CompressionType = this.m_CompressionType;
            copy.m_ExtentX = this.m_ExtentX;
            copy.m_ExtentY = this.m_ExtentY;
            copy.m_ForeignType = this.m_ForeignType;
            copy.Value = new byte[this.Value.Length];
            Array.Copy(Value, copy.Value,Value.Length);
            copy.m_MappingMode = this.m_MappingMode;
            copy.m_ShowAsIcon = this.m_ShowAsIcon;
            return copy;

        }

#endregion
    }
}
