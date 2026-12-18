using System;
using Aspose.Diagram.Internal.Rendering;
using System.IO;
using System.Collections;
using Aspose.Diagram.Ss;
using System.Text;

namespace Aspose.Diagram
{
    internal class VsdxOpcHelper
    {
        private const string OleObjectContentType = "application/vnd.openxmlformats-officedocument.oleObject";

        private OpcPackage m_opcPackage;

        public VsdxOpcHelper(string fileName)
        {
            m_opcPackage = new OpcPackage(fileName);
        }

        public VsdxOpcHelper(Stream stream)
        {
            m_opcPackage = new OpcPackage(stream);
        }

        
        public byte[] GetPreviewPicture()
        {
            OpcPackagePart thumbnail = m_opcPackage.GetPartByName(VsdxConst.OpcPartName.Thumbnail);
            if (thumbnail != null)
                return MiscUtils.CopyStreamToByteArray(thumbnail.Stream);
            else
                return new byte[0];
        }


        public Stream GetDocument(string opcPartName)
        {
            OpcPackagePart part = m_opcPackage.GetPartByName(opcPartName);
            if (part != null)
            {
                return part.Stream;
            }
            else
                return null;
        }
        
        public String GetDocumentPath(string opcParentPartName, string relId)
        {
            String path = null;
            OpcPackagePart parentPart = m_opcPackage.GetPartByName(opcParentPartName);
            foreach (OpcRelationship itemRel in parentPart.Rels)
            {
                if (itemRel.Id == relId)
                {
                    string relPartName = OpcPackage.MakeAbsolute(parentPart.Name, itemRel.Target);
                    return relPartName;
                }
            }
            return path;
        }
        

        public Hashtable GetImages(string opcParentPartName, string relId)
        {
            Hashtable ole = new Hashtable();
            OpcPackagePart parentPart = m_opcPackage.GetPartByName(opcParentPartName);
            if (parentPart == null)
                return null;
            foreach (OpcRelationship itemRel in parentPart.Rels)
            {
                if (itemRel.Id == relId)
                {
                    TryExtractImages(parentPart, itemRel,ole,null,false);
                }
            }
            return ole;
        }

        private void TryExtractImages(OpcPackagePart parentPart,
            OpcRelationship itemRel, Hashtable oleData, DataImpOleObject obj,bool hasChild)
        {
            string relPartName = OpcPackage.MakeAbsolute(parentPart.Name, itemRel.Target);
            OpcPackagePart childPart = m_opcPackage.GetPartByName(relPartName);
            if(childPart == null )
            {
                return;
            }
            if (childPart.Rels.Count == 0 && obj != null && oleData != null)
            {
                oleData.Add(itemRel.Id, obj);
            }
            foreach (OpcRelationship itemChildRel in childPart.Rels)
            {
                if (obj == null)
                {
                    obj = new DataImpOleObject();
                }
                string relImgOrOLEPartName = OpcPackage.MakeAbsolute(childPart.Name, itemChildRel.Target);
                OpcPackagePart imageOrOLE = m_opcPackage.GetPartByName(relImgOrOLEPartName);
                if (imageOrOLE != null)
                {
                    if (imageOrOLE.ContentType == OpcContentType.ImageBmp
                        || imageOrOLE.ContentType == OpcContentType.ImageTiff
                        || imageOrOLE.ContentType == OpcContentType.ImageEmf
                        || imageOrOLE.ContentType == OpcContentType.ImageGif
                        || imageOrOLE.ContentType == OpcContentType.ImageJpeg
                        || imageOrOLE.ContentType == OpcContentType.ImagePng
                        || imageOrOLE.ContentType == OpcContentType.ImageWmf)
                    {
                        if (oleData == null)
                        {
                            oleData = new Hashtable();
                        }
                        if (obj.foreignData == null)
                        {
                            obj.foreignData = new ForeignData();
                        }
                        obj.foreignData.ImageData = MiscUtils.CopyStreamToByteArray(imageOrOLE.Stream);
                        obj.foreignData.RelMap.Add(itemChildRel.Target, obj.foreignData);

                        if (oleData.Contains(itemChildRel.Id)
                            || hasChild
                            || childPart.ContentType == OpcContentType.Word
                            || childPart.ContentType == OpcContentType.Docx
                            || childPart.ContentType == OpcContentType.Xlsx
                            || childPart.ContentType == OpcContentType.Xls
                            || childPart.ContentType == OpcContentType.Vsd
                            || childPart.ContentType == OpcContentType.Vsdx
                            || childPart.ContentType == OpcContentType.ActiveX
                            || childPart.ContentType == OpcContentType.Slide)
                        {
                            oleData.Add(itemRel.Id, obj);

                        }
                        else
                        {
                            oleData.Add(itemChildRel.Id, obj);
                        }
                        obj = null;
                    }
                    else if (imageOrOLE.ContentType == OleObjectContentType
                        || imageOrOLE.ContentType == OpcContentType.Word
                        || imageOrOLE.ContentType == OpcContentType.Docx
                        || imageOrOLE.ContentType == OpcContentType.Xlsx
                        || imageOrOLE.ContentType == OpcContentType.Xls
                        || imageOrOLE.ContentType == OpcContentType.Vsd
                        || imageOrOLE.ContentType == OpcContentType.Vsdx
                        || imageOrOLE.ContentType == OpcContentType.ActiveX
                        || imageOrOLE.ContentType == OpcContentType.Slide
                        || imageOrOLE.ContentType == OpcContentType.Pptx)
                    {
                        obj = new DataImpOleObject();
                        obj.foreignData = new ForeignData();
                        obj.foreignData.InnerFileFormatType = FileFormatUtil.ExtensionToFileFormatFormat(imageOrOLE.Extension, FileFormatType.Unknown);
                        obj.foreignData.m_objectSourceFullName = imageOrOLE.Name;
                        obj.foreignData.ObjectData = imageOrOLE.GetAsMemoryStream().ToArray();

                        //try get link name
                        if (imageOrOLE.Extension == "bin" && obj.foreignData.InnerFileFormatType == FileFormatType.Unknown)
                        {
                            try
                            {

                                FileSystem fileSystem = new FileSystem(imageOrOLE.GetAsMemoryStream());
                                MemoryStorage root = fileSystem.Root;
                                MemoryStream ole = root.GetStream("Ole");
                                if (ole != null)
                                {
                                    int offset = 16;
                                    byte[] data = ole.ToArray();
                                    int len = BinUtils.ReadInt(data, offset);
                                    offset += len;
                                    offset += 22;
                                    int strLen = BinUtils.ReadInt(data, offset);
                                    offset += strLen;//0xFFFFADDE
                                    offset += 24;
                                    strLen = BinUtils.ReadInt(data, offset+4);
                                    
                                    offset += 4 +strLen+4;
                                    offset += 22;

                                    strLen = BinUtils.ReadInt(data, offset);
                                    offset += strLen+4;
                                    offset += 28;

                                    strLen = BinUtils.ReadInt(data, offset);
                                    byte[] temp = new byte[strLen];
                                    Array.Copy(data, offset+6, temp, 0, strLen);
                                    obj.foreignData.m_objectSourceFullName = Encoding.Unicode.GetString(temp);
                                }
                            }
                            catch (Exception)
                            {
                                //ignored
                            }
                        }

                        TryExtractImages(childPart, itemChildRel, oleData, obj, true);
                        obj = null;
                    }
                }
            }

        }

        public OpcPackagePartCollection GetDocumentsByContentType(string contentType)
        {
            OpcPackagePartCollection docs = new OpcPackagePartCollection();
            foreach (OpcPackagePart itemPart in m_opcPackage.Parts)
            {
                if (itemPart.ContentType == contentType)
                    docs.Add(itemPart);
            }
            return docs;
        }
    }
}
