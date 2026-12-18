using System;
using System.Text;
using System.IO;
using System.Xml;
using System.IO.Compression;
using Aspose.Diagram.Ss;
using Aspose.Diagram.Internal.Rendering;
using Aspose.Diagram.OpenXML;
using Aspose.Diagram.Images;

namespace Aspose.Diagram
{
    /// <summary>
    /// Provides utility methods for converting file format enums to strings or file extensions and back.
    /// </summary>
    public class FileFormatUtil
    {
        /// <summary>
        /// Detects and returns the information about a format of a visio stored in a stream. 
        /// </summary>
        /// <param name="stream"></param>
        /// <returns>A <see cref="FileFormatInfo"/> object that contains the detected information.</returns>
        public static FileFormatInfo DetectFileFormat(Stream stream)
        {
            return GetFileType(null, stream, null);
        }

       
        internal static string GetFileName(string path)
        {
            return Path.GetFileName(path);
        }
        internal static string GetExtension(string path)
        {
            return Path.GetExtension(path);
        }
        internal static FileFormatType ExtensionToFileFormatFormat(string extension, FileFormatType type)
        {

            FileFormatType formatType = type;
            if (extension != null)
            {
                switch (extension.ToLower())
                {
                    case "xls":
                    case "xlt":
                        formatType = FileFormatType.Excel97To2003;
                        break;
                    case "xlsx":
                        formatType = FileFormatType.Xlsx;
                        break;
                    case "xlsm":
                        formatType = FileFormatType.Xlsm;
                        break;
                    case "xlam":
                        formatType = FileFormatType.Xlam;
                        break;
                    case "xml":
                        formatType = FileFormatType.Excel2003XML;
                        break;
                    case "xltx":
                        formatType = FileFormatType.Xltx;
                        break;
                    case "xlsb":
                        formatType = FileFormatType.Xlsb;
                        break;
                    case "xltm":
                        formatType = FileFormatType.Xltm;
                        break;
                    case "htm":
                    case "html":
                        formatType = FileFormatType.Html;
                        break;
                    case "txt":
                        formatType = FileFormatType.TabDelimited;
                        break;
                    case "csv":
                        formatType = FileFormatType.CSV;
                        break;
                    case "pdf":
                        formatType = FileFormatType.Pdf;
                        break;
                    case "ods":
                        formatType = FileFormatType.ODS;
                        break;
                    case "xps":
                        formatType = FileFormatType.XPS;
                        break;
                    case "tiff":
                        formatType = FileFormatType.TIFF;
                        break;
                    case "svg":
                        formatType = FileFormatType.SVG;
                        break;
                    case "dif":
                        formatType = FileFormatType.Dif;
                        break;
                    case "docx":
                        formatType = FileFormatType.Docx;
                        break;
                    case "docm":
                        formatType = FileFormatType.Docm;
                        break;
                    case "dotm":
                        formatType = FileFormatType.Dotm;
                        break;
                    case "dotx":
                        formatType = FileFormatType.Dotx;
                        break;
                    case "sldx":
                        formatType = FileFormatType.SLDX;
                        break;
                    case "pptm":
                        formatType = FileFormatType.Pptm;
                        break;
                    case "ppsx":
                        formatType = FileFormatType.Ppsx;
                        break;
                    case "pptx":
                        formatType = FileFormatType.Pptx;
                        break;
                    case "ppsm":
                        formatType = FileFormatType.Ppsm;
                        break;
                    case "potx":
                        formatType = FileFormatType.Potx;
                        break;
                    case "potm":
                        formatType = FileFormatType.Potm;
                        break;
                    case "doc":
                        formatType = FileFormatType.Doc;
                        break;
                    case "ppt":
                        formatType = FileFormatType.Ppt;
                        break;
                    case "msg":
                        formatType = FileFormatType.MapiMessage;
                        break;
                    case "vsd":
                        formatType = FileFormatType.VSD;
                        break;
                    case "vsdx":
                        formatType = FileFormatType.VSDX;
                        break;
                    case "vdx":
                        formatType = FileFormatType.VDX;
                        break;

                }
            }
            return formatType;
        }

        internal static string FileFormatToExtension(FileFormatType format, string defaultExtension)
        {
            switch (format)
            {
                case FileFormatType.CSV:
                    return ".csv";
                case FileFormatType.Excel97To2003:
                    return ".xls";
                case FileFormatType.Html:
                    return ".html";
                case FileFormatType.ODS:
                    return ".ods";
                case FileFormatType.Pdf:
                    return ".pdf";
                case FileFormatType.Excel2003XML:
                    return ".xml";
                case FileFormatType.TabDelimited:
                    return ".txt";
                case FileFormatType.Xlsb:
                    return ".xlsb";
                case FileFormatType.Xlsm:
                    return ".xlsm";
                case FileFormatType.Xlsx:
                    return ".xlsx";
                case FileFormatType.Xltx:
                    return ".xltx";
                case FileFormatType.Xltm:
                    return ".xltm";
                case FileFormatType.Dif:
                    return ".dif";
                case FileFormatType.Doc:
                    return ".doc";
                case FileFormatType.Docx:
                    return ".docx";
                case FileFormatType.Docm:
                    return ".docm";
                case FileFormatType.Dotx:
                    return ".dotx";
                case FileFormatType.Dotm:
                    return ".dotm";
                case FileFormatType.MSEquation:
                    return ".bin";
                case FileFormatType.MapiMessage:
                    return ".msg";
                //case FileFormatType.Ppt:
                //    return ".ppt";
                case FileFormatType.Pptm:
                    return ".pptm";
                case FileFormatType.Pptx:
                    return ".pptx";
                case FileFormatType.Potx:
                    return ".potx";
                case FileFormatType.Potm:
                    return ".potm";
                case FileFormatType.Ppsx:
                    return ".ppsx";
                case FileFormatType.Ppsm:
                    return ".ppsm";
                case FileFormatType.SVG:
                    return ".svg";
                case FileFormatType.TIFF:
                    return ".tiff";
                case FileFormatType.XPS:
                    return ".xps";
                case FileFormatType.VSD:
                    return ".vsd";
                case FileFormatType.VSDX:
                    return ".vsdx";
                case FileFormatType.SLDX:
                    return ".sldx";

            }
            return defaultExtension;
        }
        internal static string ReadString(BinaryReader reader, int count, bool IsUnicode)
        {
            if (IsUnicode)
            {
                byte[] data = reader.ReadBytes(count * 2);
                return Encoding.Unicode.GetString(data);
            }
            else
            {
                byte[] data = reader.ReadBytes(count);
                return Encoding.ASCII.GetString(data);
            }
        }
        internal static bool IsCompundFile(byte[] data)
        {
            if (data == null || data.Length < 8)
                return false;
            long signature = BitConverter.ToInt64(data, 0);
            return signature == Aspose.Diagram.Ss.Header.Signature;
        }
        internal static int GetTextFormat(Stream stream, BinaryReader reader, long signature)
        {
            int skip = 0;
            if ((signature & 0xFFFFFF) == 0xBFBBEF)//utf8
            {
                stream.Seek(3, SeekOrigin.Current);
                signature >>= 24;
            }
            else if ((signature & 0xFFFF) == 0xFEFF
                || (signature & 0xFFFF) == 0xFFFE)//UTF16
            {
                reader = new BinaryReader(stream, Encoding.Unicode);
                stream.Seek(2, SeekOrigin.Current);
                skip = 1;
                signature >>= 16;
            }
            while ((signature & 0xFF) == 0x0A
                || (signature & 0xFF) == 0x0D
                 || (signature & 0xFF) == 0x09)
            {
                signature >>= 8;
                stream.Seek(1, SeekOrigin.Current);
            }
            if ((signature & 0xFF) == (int)'<')
            {
                string key = FileFormatUtil.ReadString(reader, 5, skip > 0).ToLower();

                if (key.Equals("<?xml"))
                {
                    stream.Seek(0, SeekOrigin.Begin);
                    return 1;
                }
                else if (key.Equals("<html") || key.Equals("<tabl"))
                {
                    stream.Seek(0, SeekOrigin.Begin);
                    return 2;
                }
                else if (key.Equals("<!doc"))//<!DOCTYPE
                {
                    key += FileFormatUtil.ReadString(reader, 9, skip > 0).ToLower();
                    if (key == "<!doctype html")
                    {
                        stream.Seek(0, SeekOrigin.Begin);
                        return 2;
                    }
                }
            }

            if ((signature & 0xFF) == (int)'M')
            {
                string key = FileFormatUtil.ReadString(reader, 4, skip > 0).ToLower();

                if (key.Equals("mime"))
                {
                    stream.Seek(0, SeekOrigin.Begin);
                    return 3;
                }
            }
            else if ((signature & 0xFFFFFFFFFF) == 0x3A6D6F7246)//From:
            {
                StreamReader sReader = new StreamReader(stream);
                bool flag = true;
                while (flag && sReader.Peek() != -1)
                {
                    string line = sReader.ReadLine();
                    int index = line.IndexOf(':');
                    if (index != -1)
                    {
                        string h = line.Substring(0, index).Trim();
                        switch (h)
                        {
                            case "From":
                            case "Message-ID":
                            case "Subject":
                            case "MIME-Version":
                                break;
                            case "Content-Type":
                                stream.Seek(0, SeekOrigin.Begin);
                                if (line.IndexOf("multipart/") != -1)
                                {
                                    return 3;
                                }
                                flag = false;
                                break;

                            default:
                                break;
                        }
                    }
                }
            }
            else if ((signature &0xFFFFFFFF) == 0x75716573
                || (signature & 0xFFFFFFFF) == 0x776F6C66)//mmd
            {
                return 5;
            }
            else if ((signature & 0xFFFFFFFF) == 0x46445025)
            {
                return 8;
            }
            stream.Seek(0, SeekOrigin.Begin);


            return -1;
        }       

        internal static FileFormatInfo GetFileType(string fileName, Stream stream, MemoryStorage root)
        {
            FileFormatInfo info = new FileFormatInfo();


            long beginPosition = 0;// stream.Position;


            BinaryReader reader = null;
            long signature = Header.Signature;
            if (fileName != null)
            {
                string extension = Path.GetExtension(fileName);
                if (extension != null)
                {
                    switch (extension.ToLower())
                    {
                        case ".csv":
                            info.m_FileFormatType = FileFormatType.CSV;
                            break;
                        case ".txt":
                            info.m_FileFormatType = FileFormatType.TabDelimited;
                            break;
                        case ".vss":
                            info.m_FileFormatType = FileFormatType.VSS;
                            break;
                        case ".vst":
                            info.m_FileFormatType = FileFormatType.VST;
                            break;
                        case ".vtx":
                            info.m_FileFormatType = FileFormatType.VTX;
                            break;
                        case ".vsx":
                            info.m_FileFormatType = FileFormatType.VSX;
                            break;
                    }
                }
            }
            if (stream != null)
            {
                if (stream.Length <= 8)
                {
                    info.m_FileFormatType = FileFormatType.Unknown;
                    return info;
                }
                beginPosition = stream.Position;
                reader = new BinaryReader(stream);
                signature = reader.ReadInt64();
                stream.Seek(-8, SeekOrigin.Current);
            }
            int header = (int)(signature & 0xFFFF);

            if (signature == Header.Signature)
            {
                try
                {
                    if (root == null)
                        root = new FileSystem(stream).Root;
                }
                catch
                {
                    //ignored
                }
                info.m_Clsid = root.Clsid;

                if (root.GetStream("Workbook") != null)
                {
                    info.m_FileFormatType = FileFormatType.Excel97To2003;
                    MemoryStream ms = root.GetStream("Workbook");

                    ms.Seek(0, SeekOrigin.Begin);

                }
                else if (root.GetStream("VisioServerData") != null)
                {
                    info.m_FileFormatType = FileFormatType.VDW;
                }
                else if (root.GetStream("VisioDocument") != null)
                {

                    MemoryStream ms = root.GetStream("VisioDocument");
                    byte[] btData = new byte[6];

                    ms.Read(btData, 0, btData.Length);
                    info.m_FileFormatType = FileFormatType.VSD;

                   
                }
                else if (root.GetStream("WordDocument") != null)
                {
                    info.m_FileFormatType = FileFormatType.Doc;
                }
                else if (root.GetStream("PowerPoint Document") != null)
                {
                    info.m_FileFormatType = FileFormatType.Ppt;
                }
                else if (root.GetStream("EncryptedPackage") != null)
                {
                    info.m_FileFormatType = FileFormatType.Ooxml;
                    info.m_IsEncrypted = true;
                }
                else if (root.GetStream("Book") != null)
                {

                    MemoryStream ms = root.GetStream("Book");
                    byte[] btData = new byte[6];

                    ms.Read(btData, 0, btData.Length);
                    //09 08 10 00 00 06
                    if (btData[0] == 09
                        && btData[1] == 0x08
                        && btData[2] == 0x10
                        && btData[3] == 0
                        && btData[4] == 0
                        && btData[5] == 0x06)
                    {
                        info.m_FileFormatType = FileFormatType.Excel97To2003;
                        ms.Seek(0, SeekOrigin.Begin);

                        ms.Seek(0, SeekOrigin.Begin);
                    }
                    else
                    {

                    }
                }
                else if (root.GetStream("\x0001Ole10Native") != null)
                {
                    info.m_FileFormatType = FileFormatType.Ole10Native;
                }
                else if (root.GetStream("Equation Native") != null)
                {
                    info.m_FileFormatType = FileFormatType.MSEquation;
                }
                else if (root.GetStorage("MAPIMessage") != null)
                {
                    info.m_FileFormatType = FileFormatType.MapiMessage;
                }
                else if (root.Clsid.CompareTo(new Guid("00020D09-0000-0000-C000-000000000046")) == 0)
                {
                    info.m_FileFormatType = FileFormatType.MapiMessage;
                }
                foreach (string key in root.Keys)
                {
                    if (key.StartsWith("__substg1.0"))
                    {
                        info.m_FileFormatType = FileFormatType.MapiMessage;
                        break;
                    }
                }
                if (stream != null)
                    stream.Seek(beginPosition, SeekOrigin.Begin);

            }
            
            else if ((signature & 0xFFFFFFFF) == 0x04034b50)//zip
            {
                MemoryStream zipStream = new MemoryStream();
                MiscUtils.CopyStreamFromSrc(stream, zipStream);

                using (ZipArchive zipFile = new ZipArchive(zipStream, ZipArchiveMode.Read))
                {
                    if (!ReadContentTypes(zipFile, info))
                    {
                        if (zipFile.GetEntry(@"content.xml") != null)
                        {
                            info.m_FileFormatType = FileFormatType.ODS;
                        }
                    }
                }
                zipStream.Close();
            }
            else if ((signature & 0xFFFFFFFF) == 0x46445025)//%PDF
            {
                info.m_FileFormatType = FileFormatType.Pdf;
            }
            else
            {
                int textType = FileFormatUtil.GetTextFormat(stream, reader, signature);
                switch (textType)
                {
                    case 1:
                        XmlTextReader rdr = new XmlTextReader(stream);
                        rdr.MoveToContent();
                        if (rdr.LocalName == "Workbook")
                        {
                            info.m_FileFormatType = FileFormatType.Excel2003XML;
                        }
                        else if (rdr.LocalName == "VisioDocument")
                        {
                            info.m_FileFormatType = FileFormatType.VDX;
                        }
                        else
                        {
                            info.m_FileFormatType = FileFormatType.XML;
                        }
                        stream.Seek(0, SeekOrigin.Begin);

                        break;
                    case 2:
                        info.m_FileFormatType = FileFormatType.Html;
                        break;  
                    default:
                        ImageTypeCore imageType = ImageUtil.GetImageType(stream);
                        info.m_FileFormatType = ImageTypeToFileFormatFormat(imageType);
                        break;
                }
                if (info.m_FileFormatType == FileFormatType.Unknown && fileName != null)
                {
                    string extension = Path.GetExtension(fileName);
                    if (extension != null)
                    {
                        switch (extension.ToLower())
                        {
                            case ".csv":
                                info.m_FileFormatType = FileFormatType.CSV;
                                break;
                            case ".txt":
                                info.m_FileFormatType = FileFormatType.TabDelimited;
                                break;
                            case ".vss":
                                info.m_FileFormatType = FileFormatType.VSS;
                                break;
                            case ".vst":
                                info.m_FileFormatType = FileFormatType.VST;
                                break;
                            case ".vtx":
                                info.m_FileFormatType = FileFormatType.VTX;
                                break;
                            case ".vsx":
                                info.m_FileFormatType = FileFormatType.VSX;
                                break;    
                        }
                    }
                }
            }
            return info;

        }

        internal static FileFormatType ImageTypeToFileFormatFormat(ImageTypeCore imageType)
        {
            switch (imageType)
            {
                case ImageTypeCore.Bmp:
                    return FileFormatType.Bmp;
                case ImageTypeCore.Png:
                    return FileFormatType.Png;
                case ImageTypeCore.Jpeg:
                    return FileFormatType.Jpg;
                case ImageTypeCore.Emf:
                    return FileFormatType.Emf;
                case ImageTypeCore.Wmf:
                    return FileFormatType.Wmf;
                case ImageTypeCore.Gif:
                    return FileFormatType.Gif;
                case ImageTypeCore.Tiff:
                    return FileFormatType.TIFF;


            }
            return FileFormatType.Unknown;

        }
        private static bool ReadContentTypes(ZipArchive zipFile, FileFormatInfo info)
        {
            XmlTextReader rdr = PalXmlStreamUtil.CreateXmlReader(zipFile, "[Content_Types].xml", true);
            info.m_FileFormatType = FileFormatType.Unknown;
            if (rdr == null)
            {
                return false;
            }
            rdr.MoveToContent();
            if (rdr.IsEmptyElement)
                return true;

            rdr.Read();

            while (rdr.NodeType != XmlNodeType.EndElement)
            {
                rdr.MoveToContent();
                if (rdr.NodeType != XmlNodeType.Element)
                {
                    rdr.Skip();
                    continue;
                }
                string contentType = rdr.GetAttribute("ContentType");
                switch (contentType)
                {
                    case OpenXML.OpenXMLUtil.ContentType_Workbook:
                        info.m_FileFormatType = FileFormatType.Xlsx;
                        break;
                    case OpenXML.OpenXMLUtil.ContentType_WorkbookTemplate:
                        info.m_FileFormatType = FileFormatType.Xltx;
                        break;
                    case OpenXML.OpenXMLUtil.ContentType_WorkbookMacroEnabled:
                        info.m_FileFormatType = FileFormatType.Xlsm;
                        break;
                    case OpenXML.OpenXMLUtil.ContentType_WorkbookMacroEnabledTemplate:
                        info.m_FileFormatType = FileFormatType.Xltm;
                        break;
                    case OpenXML.OpenXMLUtil.ContentType_Docm:
                        info.m_FileFormatType = FileFormatType.Docm;
                        break;
                    case OpenXML.OpenXMLUtil.ContentType_Docx:
                        info.m_FileFormatType = FileFormatType.Docx;
                        break;
                    case "application/vnd.ms-word.template.macroEnabledTemplate.main+xml":
                        info.m_FileFormatType = FileFormatType.Dotm;
                        break;
                    case "application/vnd.openxmlformats-officedocument.wordprocessingml.template.main+xml":
                        info.m_FileFormatType = FileFormatType.Dotx;
                        break;
                    case "application/vnd.ms-powerpoint.presentation.macroEnabled.main+xml":
                        info.m_FileFormatType = FileFormatType.Pptm;
                        break;
                    case "application/vnd.openxmlformats-officedocument.presentationml.template.main+xml":
                        info.m_FileFormatType = FileFormatType.Potx;
                        break;
                    case "application/vnd.ms-powerpoint.template.macroEnabled.main+xml":
                        info.m_FileFormatType = FileFormatType.Potm;
                        break;
                    case "application/vnd.ms-powerpoint.slideshow.macroEnabled.main+xml":
                        info.m_FileFormatType = FileFormatType.Ppsm;
                        break;
                    case "application/vnd.openxmlformats-officedocument.presentationml.slideshow.main+xml":
                        info.m_FileFormatType = FileFormatType.Ppsx;
                        break;
                    case "application/vnd.openxmlformats-officedocument.presentationml.presentation.main+xml":
                        info.m_FileFormatType = FileFormatType.Pptx;
                        break;
                    case "application/vnd.openxmlformats-officedocument.presentationml.slide+xml":
                        info.m_FileFormatType = FileFormatType.SLDX;
                        break;
                    case "application/vnd.ms-visio.drawing.main+xml":
                        info.m_FileFormatType = FileFormatType.VSDX;
                        break;
                    case "application/vnd.ms-visio.template.main+xml":
                        info.m_FileFormatType = FileFormatType.VSTX;
                        break;
                    case "application/vnd.ms-visio.stencil.main+xml":
                        info.m_FileFormatType = FileFormatType.VSSX;
                        break;
                    case "application/vnd.ms-visio.drawing.macroEnabled.main+xml":
                        info.m_FileFormatType = FileFormatType.VSDM;
                        break;
                    case "application/vnd.ms-visio.stencil.macroEnabled.main+xml":
                        info.m_FileFormatType = FileFormatType.VSSM;
                        break;
                    case "application/vnd.ms-visio.template.macroEnabled.main+xml":
                        info.m_FileFormatType = FileFormatType.VSTM;
                        break;  

                }
                if (info.m_FileFormatType != FileFormatType.Unknown)
                    break;
                else
                    rdr.Skip();

            }
            return true;
        }

    }
}

