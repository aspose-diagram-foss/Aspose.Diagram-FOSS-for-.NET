using System;
using System.Collections;
using Aspose.Diagram.OpenXML;
using System.IO;
using System.IO.Compression;
using Aspose.Diagram.Themes;
using Aspose.Diagram.Images;

namespace Aspose.Diagram
{
    class ExpWholeImpl
    {
        private int drawId = 1;
        private int masterId = 1;
        Diagram m_diagram = null;
        Stream _stream = null;
        SaveFileFormat m_format;
        ZipArchive _s = null;
        ZipArchive _zFile = null;
        ArrayList m_olelist = new ArrayList();
        ArrayList m_drawinglist = new ArrayList();
        ArrayList m_masterdrawinglist = new ArrayList();

        Hashtable relTable = new Hashtable();

        Hashtable imageTable = new Hashtable();


        internal ExpWholeImpl(Diagram diagram, Stream stream,SaveFileFormat format)
        {
            m_format = format;
            this.m_diagram = diagram;
            this._stream = stream;

        }
        internal void Write()
        {

            DoPrepare();
            try
            {
                WriteKeepData();
                WriteValidation();
                WritePkgRels();
                WritePreviewPicture();
                WritePropsApp();
                WritePropsCore();
                WritePropsCustom();
                WriteDocumentRels();
                WriteDrawings();

                if (m_diagram.Masters.Count > 0)
                {
                    WriteMasters();
                    WriteMastersRels();
                    WriteMasterContent();
                }
                WritePages();
                WritePagesRels();
                WritePageContent();
                if (m_diagram.SolutionXMLs.Count > 0)
                {
                    WriteSolutions();
                    WriteSolutionsRels();
                    WriteSolutionContent();
                }
                if (m_diagram.DataConnections.Count > 0)
                {
                    WriteDataConnections();
                }
                WriteThemes();
                WriteComments();
                WriteDocument();
                WriteWindows();

                WriteContentTypes(m_drawinglist);
                _s.Dispose();
            }

            finally
            {
  
            }
        }
        private void WriteKeepData()
        {
            if (m_diagram.OpenXMLKeepData == null)
            {
                return;
            }
            if (m_diagram.RibbonX != null && m_diagram.RibbonX.Length > 0)
            {
                CopyDir("visio/customUI/");
            }

        }
        private void WritePagesRels()
        {
            string pkgRelsFn = "visio/pages/_rels/pages.xml.rels";
            XmlTextWriter wtr = PalXmlStreamUtil.CreateXmlWriter(pkgRelsFn, _s, true);
            ExpRelationships.WritePagesRels(m_diagram.Pages, wtr);
            wtr.Close();



            foreach (Page page in m_diagram.Pages)
            {
                masterId = 1;
                WritePageMasterRels(page);
            }

        }
        private int GetMaxDrawingID()
        {
            int max = 0;
            for (int i = 0; i < m_drawinglist.Count; i++)
            {
                if (m_drawinglist[i] is DataRelationship)
                {
                    int id = Aspose.Diagram.Pal.PalFormatter.ParseInt(((DataRelationship)this.m_drawinglist[i]).Id.Substring(3));
                    if (id > max)
                    {
                        max = id;
                    }
                }
            }
            return max;
        }
        private void WritePageMasterRels(Page page)
        {
            ArrayList list = new ArrayList();

            if (m_drawinglist.Count >0)
            {
                masterId = GetMaxDrawingID() + 1;
            }
            DataRelationship rel = null;
            Hashtable map = new Hashtable();


            AddMasterRel(list, page.Shapes, map, rel);


            list.AddRange(m_drawinglist);

            string pkgRelsFn = "visio/pages/_rels/page"+(page.Index+1) +".xml.rels";
            
            XmlTextWriter wtr = PalXmlStreamUtil.CreateXmlWriter(pkgRelsFn, _s, true);
            
            ExpRelationships.WriteRelations(wtr, list);
            wtr.Close();
        }
        private void AddMasterRel(ArrayList list, ShapeCollection shapes, Hashtable map, DataRelationship rel)
        {
            if (shapes == null)
                return;

            for (int i = shapes.Count-1; i >=0 ; i--)
            {
                Shape shape = shapes[i];
                if (shape.Master != null)
                {

                    if (map.Contains(shape.Master.Index))
                    {
                        AddMasterRel(list, shape.Shapes, map, rel);
                        continue;
                    }
                    rel = new DataRelationship("rId" + masterId,
"http://schemas.microsoft.com/visio/2010/relationships/master",
"../masters/master" + (shape.Master.Index + 1) + ".xml", null);
                    masterId++;
                    map.Add(shape.Master.Index, rel);
                    list.Add(rel);
                }
                else
                {
                    AddMasterRel(list, shape.Shapes, map, rel);
                }

                AddMasterRel(list, shape.Shapes, map, rel);
            }
        }
        private void WriteOleRels(ArrayList list,string name)
        {
            string pkgRelsFn = name+ ".rels";
            XmlTextWriter wtr = PalXmlStreamUtil.CreateXmlWriter(pkgRelsFn, _s, true);
            ExpRelationships.WriteRelations(wtr, list);
            wtr.Close();
        }

        private void WriteValidation()
        {
            string fn = "visio/validation.xml";
            if (m_diagram.Validation != null  && !m_diagram.Validation.IsDefault)
            {
                XmlTextWriter wtr = PalXmlStreamUtil.CreateXmlWriter(fn, _s, true);
                ExpValidation expValidation = new ExpValidation(m_diagram.Validation);
                expValidation.Write(wtr);
                wtr.Close();
            }
        }

        
        private string AddMasterOleObject(Master master ,Shape shape, DataRelationship rel)
        {
            string extension = FileFormatUtil.FileFormatToExtension(shape.ForeignData.InnerFileFormatType, ".bin");
            if (shape.ForeignData.InnerFileFormatType == FileFormatType.Pdf
                || ((shape.ForeignData.ObjectType & ObjectType.LinkedObject) != 0)
                || shape.ForeignData.m_IsNotDoc
                || (shape.ForeignData.InnerFileFormatType == FileFormatType.Doc && (shape.ForeignData.ObjectType & ObjectType.OLE2Named) != 0))
            {
                extension = ".bin";
            }
            string entryName = "visio/embeddings/OleObject" + drawId + extension;
            string olename = "../embeddings/OleObject" + drawId + extension;
            string foldername = "visio/embeddings/_rels/OleObject" + drawId + extension;
            if (extension == ".xlsx" || extension == ".docx" || extension == ".vsdx" || extension == ".sldx" || extension == ".pptx")
            {
                rel = new DataRelationship("rId" + drawId, OpenXMLUtil.RelType_Package, olename, null);
            }
            else
            {
                rel = new DataRelationship("rId" + drawId, OpenXMLUtil.RelType_OleObject, olename, null);
            }
            if (shape.ForeignData.m_vsdxValue != null)
            {
                WriteData(_s, entryName, shape.ForeignData.m_vsdxValue, 0, shape.ForeignData.m_vsdxValue.Length);
            }
            else if (shape.ForeignData.Value != null)
            {
                WriteData(_s, entryName, shape.ForeignData.Value, 0, shape.ForeignData.Value.Length);
            }
            shape.ForeignData.RelID = "rId" + drawId;
            master.RelList.Add(rel);
            return foldername;
        }

        private string AddOleObject(Shape shape,DataRelationship rel)
        {
            string extension = FileFormatUtil.FileFormatToExtension(shape.ForeignData.InnerFileFormatType, ".bin");
            if (shape.ForeignData.InnerFileFormatType == FileFormatType.Pdf
                || ((shape.ForeignData.ObjectType & ObjectType.LinkedObject) != 0)
                || shape.ForeignData.m_IsNotDoc
                || (shape.ForeignData.InnerFileFormatType == FileFormatType.Doc && (shape.ForeignData.ObjectType & ObjectType.OLE2Named) != 0)) 
            {
                extension = ".bin";
            }
            string entryName = "visio/embeddings/OleObject" + drawId + extension;
            string olename = "../embeddings/OleObject" + drawId + extension;
            string foldername = "visio/embeddings/_rels/OleObject" + drawId + extension;
            if (extension == ".xlsx" || extension == ".docx" || extension == ".vsdx" || extension == ".sldx" || extension == ".pptx")
            {
                rel = new DataRelationship("rId" + drawId, OpenXMLUtil.RelType_Package, olename, null);
            }
            else
            {
                rel = new DataRelationship("rId" + drawId, OpenXMLUtil.RelType_OleObject, olename, null);
            }
            if (shape.ForeignData.m_vsdxValue != null)
            {
                WriteData(_s, entryName, shape.ForeignData.m_vsdxValue, 0, shape.ForeignData.m_vsdxValue.Length);
            }
            else if (shape.ForeignData.Value != null)
            {
                WriteData(_s, entryName, shape.ForeignData.Value, 0, shape.ForeignData.Value.Length);
            }
            shape.ForeignData.RelID = "rId" + drawId;
            m_drawinglist.Add(rel);
            return foldername;
        }
        private void WriteDrawingShapes(Shape shape)
        {
            if (shape.ForeignData != null && shape.ForeignData.ImageData != null)
            {
                DataRelationship rel = null;
                String name = OpenXMLUtil.GetImgFilename("../media/image", drawId, shape.ForeignData.ImageData);
                shape.ForeignData.RelID = "rId" + drawId;

                shape.ForeignData.RelMap.Clear();
                foreach (String fileName in shape.ForeignData.RelMap.Keys)
                {
                    name = fileName;
                }
                if (!imageTable.Contains(name))
                {
                    imageTable.Add(name, shape.ForeignData.RelID);
                }
                else
                {
                    shape.ForeignData.RelID = (String)imageTable[name];
                    return;
                }

                if (!relTable.Contains(shape.ForeignData.RelID))
                {
                    if (name.Length > 0)
                    {

                        if (shape.ForeignData.ForeignType == ForeignType.Object)
                        {
                            string entryName = "";
                            string olename = "";
                            string foldername = "";
                            
                            {
                                foldername =  AddOleObject(shape, rel);
                            }

                            //name = "../media/image"+startRid+".emf";
                            rel = new DataRelationship("rId" + drawId,
                    OpenXMLUtil.RelType_Image,
                    name, null);

                            m_drawinglist.Add(name);

                            ArrayList list = new ArrayList();
                            list.Add(rel);
                            WriteOleRels(list, foldername);
                        }
                        else
                        {
                            rel = new DataRelationship("rId" + drawId,
                                OpenXMLUtil.RelType_Image,
                                name, null);

                            m_drawinglist.Add(rel);
                        }           

                        relTable.Add(shape.ForeignData.RelID, shape);

                        WriteImageFile(shape, drawId);
                        drawId++;

                    }
                }
            }
            else if (shape.ForeignData != null && shape.ForeignData.ObjectData != null)
            {
                AddOleObject(shape, new DataRelationship());
                drawId++;
            }
            if (shape.Shapes != null)
            {
                foreach (Shape child in shape.Shapes)
                {
                    WriteDrawingShapes(child);
                }
            }
        }
        private void WriteMasterDrawingShapes(Master master,Shape shape)
        {
            if (shape.ForeignData != null && shape.ForeignData.ImageData != null)
            {
                DataRelationship rel = null;
                String name = OpenXMLUtil.GetImgFilename("../media/image", drawId, shape.ForeignData.ImageData);
                shape.ForeignData.RelID = "rId" + drawId;

                shape.ForeignData.RelMap.Clear();
                foreach (String fileName in shape.ForeignData.RelMap.Keys)
                {
                    name = fileName;
                }
                if (!imageTable.Contains(name))
                {
                    imageTable.Add(name, shape.ForeignData.RelID);
                }
                else
                {
                    shape.ForeignData.RelID = (String)imageTable[name];
                    rel = new DataRelationship(shape.ForeignData.RelID,
                                     "http://schemas.openxmlformats.org/officeDocument/2006/relationships/image",
                                       name, null);
                    master.RelList.Add(rel);
                    return;
                }

                if (!relTable.Contains(shape.ForeignData.RelID))
                {
                    if (name.Length > 0)
                    {
                        
                        if (shape.ForeignData.ForeignType == ForeignType.Object)
                        {
                            string entryName = "";
                            string olename = "";
                            string foldername = "";
                            
                            {
                                foldername = AddMasterOleObject(master, shape, rel);
                            }

                            rel = new DataRelationship("rId" + drawId,
                    OpenXMLUtil.RelType_Image,
                    name, null);

                            m_drawinglist.Add(name);

                            ArrayList list = new ArrayList();
                            list.Add(rel);
                            WriteOleRels(list, foldername);
                        }
                        else
                        {
                            rel = new DataRelationship("rId" + drawId,
                                OpenXMLUtil.RelType_Image,
                                name, null);
                            m_masterdrawinglist.Add(rel);
                            master.RelList.Add(rel);
                        }
                        if (shape.ForeignData.RelID != null)
                            relTable.Add(shape.ForeignData.RelID, shape);

                        WriteImageFile(shape, drawId);
                        drawId++;

                    }
                }
            }
            else if (shape.ForeignData != null && shape.ForeignData.ObjectData != null)
            {
                AddMasterOleObject(master,shape, new DataRelationship());
                drawId++;
            }

            if (shape.Shapes != null)
            {
                foreach (Shape child in shape.Shapes)
                {
                    WriteMasterDrawingShapes(master, child);
                }
            }
        }

        private void WriteDrawings()
        {

            drawId = 1;
            
            for (int i = 0; i < this.m_diagram.Pages.Count; i++)
            {
                Page page = m_diagram.Pages[i];
                foreach (Shape shape in page.Shapes)
                {
                    WriteDrawingShapes(shape);
                }
            }
            for (int i = 0; i < this.m_diagram.Masters.Count; i++)
            {
                Master master = m_diagram.Masters[i];
                master.RelList.Clear(); 
                foreach (Shape shape in master.Shapes)
                {
                    WriteMasterDrawingShapes(master, shape);
                }
            }
        }
        private void WriteImageFile(Shape shape,int id)
        {

            string entryName = "visio/media/image" + id + "." + ImageUtil.ImageTypeToString(ImageUtil.GetImageType(shape.ForeignData.ImageData));
            
            foreach (String fileName in shape.ForeignData.RelMap.Keys)
            {
                entryName = "visio" + fileName.Substring(2) ;
            }
            WriteData(_s, entryName, shape.ForeignData.ImageData, 0, shape.ForeignData.ImageData.Length);
            
        }

        internal static void WriteData(ZipArchive s, string entryName, byte[] data, int offset, int length)
        {
            ZipArchiveEntry entry = s.CreateEntry(entryName, CompressionLevel.Fastest);
            entry.LastWriteTime = DateTime.Now;
            using (Stream entryStream = entry.Open())
                entryStream.Write(data, offset, length);
        }
        private void WriteMastersRels()
        {
            string pkgRelsFn = "visio/masters/_rels/masters.xml.rels";
            XmlTextWriter wtr = PalXmlStreamUtil.CreateXmlWriter(pkgRelsFn, _s, true);
            ExpRelationships.WriteMastersRels(m_diagram.Masters,wtr);
            wtr.Close();

            foreach (Master master in m_diagram.Masters)
            {
                WriteMasterRels(master);
            }
        }
        private void WriteMasterRels(Master master)
        {
            if (master.RelList.Count == 0)
            {
                return;
            }
            string pkgRelsFn = "visio/masters/_rels/master" + (master.Index+ 1) + ".xml.rels";
            XmlTextWriter wtr = PalXmlStreamUtil.CreateXmlWriter(pkgRelsFn, _s, true);
            //ExpRelationships.WritePageMasterRels(page, wtr);
            ExpRelationships.WriteRelations(wtr, master.RelList);
            wtr.Close();
        }

        private void WriteDocumentRels()
        {
            string pkgRelsFn = "visio/_rels/document.xml.rels";
            XmlTextWriter wtr = PalXmlStreamUtil.CreateXmlWriter(pkgRelsFn, _s, true);
            ExpRelationships.WriteDocumentRels(m_diagram,wtr);
            wtr.Close();
        }

        private void WriteContentTypes(ArrayList list)
        {
            this.m_diagram.CheckInterrupted();
            XmlTextWriter wtr = PalXmlStreamUtil.CreateXmlWriter("[Content_Types].xml", _s,true);
            ExpContentTypes expContent = new ExpContentTypes(this.m_diagram,wtr,list,m_format,m_masterdrawinglist);
            expContent.Write();
            wtr.Close();
        }

        private void WriteMasters()
        {
            this.m_diagram.CheckInterrupted();
            string fn = "visio/masters/masters.xml";
            XmlTextWriter wtr = PalXmlStreamUtil.CreateXmlWriter(fn, _s, true);
            ExpMasters expMasters = new ExpMasters(m_diagram.Masters,wtr);
            expMasters.Write();
            wtr.Close();
          
        }
        private void WriteComments()
        {
            bool hasComment = false;
            foreach (Page page in m_diagram.Pages)
            {
                if (page.PageSheet.Annotations.Count > 0)
                {
                    hasComment = true;
                    break;
                }
            }
            if (hasComment)
            {
                string fn = "visio/comments.xml";
                XmlTextWriter wtr = PalXmlStreamUtil.CreateXmlWriter(fn, _s, true);

                ExpComments expComments = new ExpComments(this.m_diagram, wtr);
                expComments.Write();
                wtr.Close();
            }

        }
        private void WriteThemes()
        {
            int count = 1;
            foreach (Theme theme in m_diagram.Themes)
            {
                if (theme.m_KeepFn == null)
                {
                    continue;
                }
                string fn = "visio/theme/theme" + count + ".xml";
                XmlTextWriter wtr = PalXmlStreamUtil.CreateXmlWriter(fn, _s, true);
                count++;
                ExpTheme expTheme = new ExpTheme(theme);
                expTheme.Write(wtr);
                wtr.Close();
            }

        }


        private void WriteWindows()
        {
            this.m_diagram.CheckInterrupted();
            string fn = "visio/windows.xml";
            XmlTextWriter wtr = PalXmlStreamUtil.CreateXmlWriter(fn, _s, true);
            ExpWindows expWindows = new ExpWindows(m_diagram.Windows);
            expWindows.Write(wtr);
            wtr.Close();
        }
        private void WriteDataConnections()
        {
            string fn = "visio/data/connections.xml";
            XmlTextWriter wtr = PalXmlStreamUtil.CreateXmlWriter(fn, _s, true);
            ExpDataConnections expDataConnections = new ExpDataConnections(m_diagram.DataConnections,wtr);
            expDataConnections.Write();
            wtr.Close();
        }


        private void WriteMasterContent()
        {

            for (int i = 0;i<m_diagram.Masters.Count;i++)
            {
                Master master = m_diagram.Masters[i];
                string fn = "visio/masters/master" + (i+1) + ".xml";
                XmlTextWriter wtr = PalXmlStreamUtil.CreateXmlWriter(fn, _s, true);
                ExpMasterContent expMasterContent = new ExpMasterContent(master, wtr);
                expMasterContent.Write();
                wtr.Close();
            }


        }

        private void WritePreviewPicture()
        {
            string picFn = "docProps/thumbnail.emf";
            
            if (m_diagram.DocumentProps.PreviewPicture == null)
            {
                return;
            }
            ZipArchiveEntry entry = _s.CreateEntry(picFn, CompressionLevel.Fastest);
            entry.LastWriteTime = DateTime.Now;
            using (Stream entryStream = entry.Open())
                entryStream.Write(m_diagram.DocumentProps.PreviewPicture, 0, m_diagram.DocumentProps.PreviewPicture.Length);

        }


        private void WritePropsApp()
        {
            string docPropsAppFn = "docProps/app.xml";
            XmlTextWriter wtr = PalXmlStreamUtil.CreateXmlWriter(docPropsAppFn, _s, true);
            ExpDocPropsApp expDocApp = new ExpDocPropsApp(m_diagram,wtr);
            expDocApp.Write();
            wtr.Close();
        }

        private void WritePropsCore()
        {
            string docPropsCoreFn = "docProps/core.xml";
            XmlTextWriter wtr = PalXmlStreamUtil.CreateXmlWriter(docPropsCoreFn, _s, true);
            ExpDocPropsCore expDocCore = new ExpDocPropsCore(this.m_diagram,wtr);
            expDocCore.Write();
            wtr.Close();
        }
        private void WritePropsCustom()
        {

            string docPropsCustomFn = "docProps/custom.xml";
            XmlTextWriter wtr = PalXmlStreamUtil.CreateXmlWriter(docPropsCustomFn, _s, true);
            ExpDocPropsCustom expDocCust = new ExpDocPropsCustom(m_diagram,wtr);
            expDocCust.Write();
            wtr.Close();
        }

        private void WritePageContent()
        {
             string fn = "";
             foreach(Page page in m_diagram.Pages)
             {
                 fn = "visio/pages/page" + (page.Index + 1) + ".xml";
                 XmlTextWriter wtr = PalXmlStreamUtil.CreateXmlWriter(fn, _s, true);
                 ExpPageContent expPageContent = new ExpPageContent(m_diagram,page, wtr);
                 expPageContent.Write();
                 wtr.Close();   
             }


        }
 
        private void WriteSolutionsRels()
        {
            string pkgRelsFn = "visio/solutions/_rels/solutions.xml.rels";
            XmlTextWriter wtr = PalXmlStreamUtil.CreateXmlWriter(pkgRelsFn, _s, true);
            ExpRelationships.WriteSolutionsRels(m_diagram.SolutionXMLs, wtr);
            wtr.Close();

        }
        private void WriteSolutionContent()
        {
            string fn = "";
            foreach (SolutionXML solution in m_diagram.SolutionXMLs)
            {
                if (solution.RelId != null)
                {
                    fn = "visio/solutions/solution" + solution.RelId.Substring(3) + ".xml";
                }
                else
                {
                    fn = "visio/solutions/solution" + (solution.Index+1) + ".xml";
                }
                XmlTextWriter wtr = PalXmlStreamUtil.CreateXmlWriter(fn, _s, true);
                ExpSolutionContent expSolutionContent = new ExpSolutionContent(m_diagram, solution, wtr);
                expSolutionContent.Write();
                wtr.Close();
            }


        }
        private void WriteSolutions()
        {
     
            string fn = "visio/solutions/solutions.xml";
            XmlTextWriter wtr = PalXmlStreamUtil.CreateXmlWriter(fn, _s, true);
            ExpSolutions expSolutions = new ExpSolutions(m_diagram, wtr);
            expSolutions.Write();
            wtr.Close();
            

        }
        private void WritePages()
        {
            this.m_diagram.CheckInterrupted();
            string fn = "visio/pages/pages.xml";
            XmlTextWriter wtr = PalXmlStreamUtil.CreateXmlWriter(fn, _s, true);
            ExpPages expPages = new ExpPages(m_diagram, wtr);
            expPages.Write();
            wtr.Close();   
          

        }

        private void WriteDocument()
        {
            string fn = "visio/document.xml";
            XmlTextWriter wtr = PalXmlStreamUtil.CreateXmlWriter(fn, _s, true);
            ExpDocument expDocument = new ExpDocument(m_diagram,wtr);
            expDocument.Write();
            wtr.Close();         

        }



        private void WritePkgRels()
        {
            string pkgRelsFn = "_rels/.rels";
            XmlTextWriter wtr = PalXmlStreamUtil.CreateXmlWriter(pkgRelsFn, _s, true);
            ExpRelationships.WritePkgRels(m_diagram,wtr);
            wtr.Close();
        }

    

        private void CopyAndUpdateRelFile(String originRelFn, String newRelFn)
        {
            if (_zFile == null)
                return;
           
        }

        private void CopyDir(string dir)
        {
            DoCopy(dir, dir, true);
        }

        

        private void DoCopy(string entryName, string newEntryName,
          bool isDir)
        {
            DoCopy(entryName, newEntryName, isDir, null);
        }

        private void DoCopy(string entryName, string newEntryName,
          bool isDir, string excludeEntryName)
        {
            if (_zFile == null)
                return;
            foreach (ZipArchiveEntry en in _zFile.Entries)
            {

                if (!isDir && en.FullName != entryName)
                    continue;
                if (isDir && !en.FullName.StartsWith(entryName))
                    continue;
                if (excludeEntryName != null && en.FullName.IndexOf(excludeEntryName) != -1)
                    continue;

                if (isDir)
                    newEntryName = en.FullName;
                if (en.FullName.EndsWith("/"))
                    continue;

                if (newEntryName.EndsWith(".rels"))
                    CopyAndUpdateRelFile(en.FullName, newEntryName);
                else
                    CopyData(en, newEntryName);
            }
        }

        private void CopyData(ZipArchiveEntry originEntry, string newEntryName)
        {
            ZipArchiveEntry newEn = _s.CreateEntry(newEntryName, CompressionLevel.Fastest);
            newEn.LastWriteTime = DateTime.Now;

            byte[] buffer = new byte[1024];
            int readLen = 0;
            using (Stream ins = originEntry.Open())
            using (Stream outs = newEn.Open())
            {
                do
                {
                    readLen = ins.Read(buffer, 0, buffer.Length);
                    outs.Write(buffer, 0, readLen);
                }
                while (readLen > 0);
            }
        }


        private void DoPrepare()
        {


            if (m_diagram.OpenXMLKeepData != null && m_diagram.OpenXMLKeepData.OriginFile != null)
            {
                _zFile = m_diagram.OpenXMLKeepData.OriginFile.zFile;
            }
            _s = new ZipArchive(_stream, ZipArchiveMode.Create, true);

        }



    }
}
