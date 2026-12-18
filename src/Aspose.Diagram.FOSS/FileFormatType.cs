namespace Aspose.Diagram
{
	/// <summary>
	/// Enumerates spreadsheet file format types
	/// </summary>	
    public enum FileFormatType
	{
        /// <summary>
        /// MS Visio VDX xml format.
        /// </summary>
        VDX = 0,
        /// <summary>
        /// MS Visio VSD binary format.
        /// </summary>
        VSD = 1,
        /// <summary>
        /// MS Visio VSX xml stencil format.
        /// </summary>
        VSX = 2,
        /// <summary>
        /// MS Visio VSS binary stencil format.
        /// </summary>
        VSS = 3,
        /// <summary>
        /// MS Visio VTX xml template format.
        /// </summary>
        VTX = 4,
        /// <summary>
        /// MS Visio VST binary template format.
        /// </summary>
        VST = 5,
        /// <summary>
        /// MS Visio VDW web drawing format.
        /// </summary>
        VDW = 6,
        /// <summary>
        /// MS Visio 2013 VSDX file format.
        /// </summary>
        VSDX = 7,
        /// <summary>
        /// MS Visio 2013 VSTX Template file format.
        /// </summary>
        VSTX = 8,
        /// <summary>
        /// MS Visio 2013 VSSX file format.
        /// </summary>
        VSSX = 9,
		/// <summary>
		/// Represents a CSV file.
        /// <remarks>
        /// The file format is not supported
        /// Only for detecting file type. 
        /// </remarks>
		/// </summary>
		CSV = 10,      
        /// <summary>
        /// Represents an xlsx file.
        /// </summary>
        /// <remarks>
        /// The file format is not supported
        /// Only for detecting file type. 
        /// </remarks>
        Xlsx = 11,
     
        /// <summary>
        /// Represents an xlsm file which enable macros.
        /// </summary>
        /// <remarks>
        /// The file format is not supported
        /// Only for detecting file type. 
        /// </remarks>
        Xlsm = 12,
    
        /// <summary>
        /// Represents a template xltx file.
        /// </summary>
        /// <remarks>
        /// The file format is not supported
        /// Only for detecting file type. 
        /// </remarks>
        Xltx = 13,
        /// <summary>
        
        /// <summary>
        /// Represents a macro-enabled template xltm file.
        /// </summary>
        /// <remarks>
        /// The file format is not supported
        /// Only for detecting file type. 
        /// </remarks>
        Xltm = 14,
        /// <summary>
        /// Represents a addinMacro-enabled template xltm file.
        /// </summary>
        /// <remarks>
        /// The file format is not supported
        /// Only for detecting file type. 
        /// </remarks>
        Xlam = 15,
        /// <summary>
    
		/// <summary>
		/// Represents a tab delimited text file.
		/// </summary>
        /// <remarks>
        /// The file format is not supported
        /// Only for detecting file type. 
        /// </remarks>
		TabDelimited = 16,
        /// <summary>
        /// Represents a html file.
        /// </summary>
        Html = 17,
        /// <summary>
        /// Represents a ods file.
        /// </summary>
        /// <remarks>
        /// The file format is not supported
        /// Only for detecting file type. 
        /// </remarks>
        ODS = 18,
        /// <summary>
        /// Represents an Excel97-2003 xls file.
        /// </summary>
        /// <remarks>
        /// The file format is not supported
        /// Only for detecting file type. 
        /// </remarks>
        Excel97To2003 = 19,
        /// <summary>
        /// Represents an Excel 2003 xml file.
        /// </summary>
        /// <remarks>
        /// The file format is not supported
        /// Only for detecting file type. 
        /// </remarks> 
        Excel2003XML = 20,
        /// <summary>
        /// Represents an xlsb file.
        /// </summary>
        /// <remarks>
        /// The file format is not supported
        /// Only for detecting file type. 
        /// </remarks>
        Xlsb = 21,
        /// <summary>      

        /// <summary>
        /// Represents unrecognized format, cannot be loaded. 
        /// </summary>
        Unknown = 255,

        /// <summary>
        /// Represents a Pdf file.
        /// </summary>
        Pdf = 22,
        /// <summary>
        /// Represents an XPS file.
        /// </summary>
        XPS = 23,
        /// <summary>
        /// Represents a TIFF file.
        /// </summary>

        TIFF = 24,
        /// <summary>
        /// Represents a svg file.
        /// </summary>
        SVG = 25,
       
      
        /// <summary>
        /// Represents a docx file.
        /// </summary>
        /// <remarks>
        /// The file format is not supported
        /// Only for detecting file type. 
        /// </remarks>
        Docx = 26,
      
        /// <summary>
        /// Data Interchange Format.
        /// </summary>
        Dif = 27,
        /// <summary>
        /// Represents a doc file.
        /// </summary>
        /// <remarks>
        /// The file format is not supported
        /// Only for detecting file type. 
        /// </remarks>
        Doc = 28,
        /// <summary>
        /// Represents a ppt file.
        /// </summary>
        /// <remarks>
        /// The file format is not supported
        /// Only for detecting file type. 
        /// </remarks>
        Ppt = 29,
        /// <summary>
        /// Represents a email file.
        /// </summary>
        /// <remarks>
        /// The file format is not supported
        /// Only for detecting file type. 
        /// </remarks>
        MapiMessage =30,
        /// <summary>
        /// Represents the MS Equation 3.0 object.
        /// </summary>
        /// <remarks>
        /// The file format is not supported
        /// Only for detecting file type. 
        /// </remarks>
        MSEquation = 31,
        /// <summary>
        /// Represents the embedded native object.
        /// </summary>
        /// <remarks>
        /// The file format is not supported
        /// Only for detecting file type. 
        /// </remarks>
        Ole10Native = 32,
     
        /// <summary>
        /// Represents a docm file.
        /// </summary>
        /// <remarks>
        /// The file format is not supported
        /// Only for detecting file type. 
        /// </remarks>
        Docm = 33,
        /// <summary>
        /// Represents a dotx file.
        /// </summary>
        /// <remarks>
        /// The file format is not supported
        /// Only for detecting file type. 
        /// </remarks>
        Dotx = 34,
        /// <summary>
        /// Represents a dotm file.
        /// </summary>
        /// <remarks>
        /// The file format is not supported
        /// Only for detecting file type. 
        /// </remarks>
        Dotm = 35,
        /// <summary>
        /// Represents a pptm file.
        /// </summary>
        /// <remarks>
        /// The file format is not supported
        /// Only for detecting file type. 
        /// </remarks>
        Pptm = 36,
        /// <summary>
        /// Represents a Potx file.
        /// </summary>
        /// <remarks>
        /// The file format is not supported
        /// Only for detecting file type. 
        /// </remarks>
        Potx = 37,
        /// <summary>
        /// Represents a Potm file.
        /// </summary>
        /// <remarks>
        /// The file format is not supported
        /// Only for detecting file type. 
        /// </remarks>
        Potm = 38,

        /// <summary>
        /// Represents a ppsx file.
        /// </summary>
        /// <remarks>
        /// The file format is not supported
        /// Only for detecting file type. 
        /// </remarks>
        Ppsx = 39,
        /// <summary>
        /// Represents a ppsm file.
        /// </summary>
        /// <remarks>
        /// The file format is not supported
        /// Only for detecting file type. 
        /// </remarks>
        Ppsm = 40,
        /// <summary>
        /// Represents office open xml file(such as xlsx, docx,pptx, etc).
        /// </summary>
        /// <remarks>
        /// The file format is not supported
        /// Only for detecting file type. 
        /// If the office open xml file is encrypted, it could not be detected as xlsx ,docx, pptx,etc.
        /// </remarks>
        Ooxml = 41,
        /// <summary>
        /// MS Visio 2013 VSDM file format.
        /// </summary>
        VSDM = 42,
        /// <summary>
        /// MS Visio 2013 VSSM file format.
        /// </summary>
        VSSM = 43,
        /// <summary>
        /// MS Visio 2013 VSTM file format.
        /// </summary>
        VSTM = 44,
        /// <summary>
        /// Represents an simple xml file.
        /// </summary>
        /// <remarks>
        /// The file format is not supported
        /// Only for detecting file type. 
        /// </remarks>
        XML = 45,

        /// <summary>
        /// Represents a sldx file.
        /// </summary>
        /// <remarks>
        /// The file format is not supported
        /// Only for detecting file type. 
        /// </remarks>
        SLDX = 46,

        /// <summary>
        /// Represents a pptx file.
        /// </summary>
        /// <remarks>
        /// The file format is not supported
        /// Only for detecting file type. 
        /// </remarks>
        Pptx = 47,

        /// <summary>
        /// Represents a BMP file.
        /// </summary>
        /// <remarks>
        /// The file format is not supported
        /// Only for detecting file type. 
        /// </remarks>
        Bmp = 54,
        /// <summary>
        /// Windows Enhanced Metafile.
        /// </summary>
        Emf = 0x102,
        /// <summary>
        /// Windows Metafile. 
        /// </summary>
        Wmf = 0x103,

        /// <summary>
        /// JPEG JFIF.
        /// </summary>
        Jpg = 0x105,
        /// <summary>
        /// Portable Network Graphics.
        /// </summary>
        Png = 0x106,

        /// <summary>
        /// Gif
        /// </summary>
        Gif = 0x142,
    }

}
