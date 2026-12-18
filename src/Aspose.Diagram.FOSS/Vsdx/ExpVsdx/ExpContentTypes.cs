using System.Collections;
using Aspose.Diagram.Internal.Rendering;
using Aspose.Diagram.Themes;

namespace Aspose.Diagram.OpenXML
{
  internal class ExpContentTypes
  {
      private Diagram m_diagram;
      private SaveFileFormat m_format;
      private XmlTextWriter m_writer;
      private ArrayList m_list;
      private ArrayList m_masterlist;
      private SortedStringList m_defaultTypes = new SortedStringList();
      private SortedStringList m_overrideTypes = new SortedStringList();
      internal ExpContentTypes(Diagram diagram, XmlTextWriter writer,ArrayList list,SaveFileFormat format,ArrayList masterList)
      {
          m_format = format;
          m_diagram = diagram;
          m_writer = writer;
          m_list = list;
          m_masterlist = masterList;
          Init();
      }

      private void Init()
      {
          AddImageTypes();
          if (!m_defaultTypes.Contains("emf"))
          {
              m_defaultTypes.Add("emf", "image/x-emf");
          }
          m_defaultTypes.Add("rels", "application/vnd.openxmlformats-package.relationships+xml");
          m_defaultTypes.Add("xml", "application/xml");
          AddOleContentTypes();
          if (m_format == SaveFileFormat.Vsdx)
          {
              m_overrideTypes.Add(VsdxConst.OpcPartName.VisioDocument, "application/vnd.ms-visio.drawing.main+xml");
          }
          else if (m_format == SaveFileFormat.Vstx)
          {
              m_overrideTypes.Add(VsdxConst.OpcPartName.VisioDocument, "application/vnd.ms-visio.template.main+xml");
          }
          else if (m_format == SaveFileFormat.Vssx)
          {
              m_overrideTypes.Add(VsdxConst.OpcPartName.VisioDocument, "application/vnd.ms-visio.stencil.main+xml");
          }
          else if (m_format == SaveFileFormat.Vsdm)
          {
              m_overrideTypes.Add(VsdxConst.OpcPartName.VisioDocument, "application/vnd.ms-visio.drawing.macroEnabled.main+xml");
          }
          else if (m_format == SaveFileFormat.Vssm)
          {
              m_overrideTypes.Add(VsdxConst.OpcPartName.VisioDocument, "application/vnd.ms-visio.stencil.macroEnabled.main+xml");
          }
          else if (m_format == SaveFileFormat.Vstm)
          {
              m_overrideTypes.Add(VsdxConst.OpcPartName.VisioDocument, "application/vnd.ms-visio.template.macroEnabled.main+xml");
          }
          m_overrideTypes.Add(VsdxConst.OpcPartName.DocCoreProperties, "application/vnd.openxmlformats-package.core-properties+xml");
          m_overrideTypes.Add(VsdxConst.OpcPartName.DocProperties, "application/vnd.openxmlformats-officedocument.extended-properties+xml");
          m_overrideTypes.Add(VsdxConst.OpcPartName.DocCustomProperties, "application/vnd.openxmlformats-officedocument.custom-properties+xml");
          m_overrideTypes.Add(VsdxConst.OpcPartName.Masters, "application/vnd.ms-visio.masters+xml");
          for (int i = 0;i<m_diagram.Masters.Count;i++)
          {
              Master master = m_diagram.Masters[i];
              m_overrideTypes.Add("/visio/masters/master" + (i+1) + ".xml", "application/vnd.ms-visio.master+xml");
          }
          m_overrideTypes.Add(VsdxConst.OpcPartName.Pages, "application/vnd.ms-visio.pages+xml");
          foreach (Page page in this.m_diagram.Pages)
          {
              m_overrideTypes.Add("/visio/pages/page" + (page.Index+1) + ".xml", "application/vnd.ms-visio.page+xml");
          }
          if (m_diagram.SolutionXMLs.Count > 0)
          {
              m_overrideTypes.Add(VsdxConst.OpcPartName.Solutions, "application/vnd.ms-visio.solutions+xml");
              foreach (SolutionXML solutionXML in this.m_diagram.SolutionXMLs)
              {
                  m_overrideTypes.Add("/visio/solutions/solution" + (solutionXML.RelId.Substring(3)) + ".xml", "application/vnd.ms-visio.solution+xml");
              }
          }
          if (m_diagram.DataConnections.Count > 0)
          {
              m_overrideTypes.Add(VsdxConst.OpcPartName.Connections, "application/vnd.ms-visio.connections+xml");
          }
          
          int count = 1;
          foreach (Theme theme in this.m_diagram.Themes)
          {
              if (theme.m_KeepFn == null)
              {
                  continue;
              }
              m_overrideTypes.Add("/visio/theme/theme" + count + ".xml", "application/vnd.openxmlformats-officedocument.theme+xml");
              count++;
          }
          foreach (Page page in this.m_diagram.Pages)
          {
              if (page.PageSheet.Annotations.Count > 0 && !m_overrideTypes.Contains(VsdxConst.OpcPartName.Comments))
              {
                  m_overrideTypes.Add(VsdxConst.OpcPartName.Comments, "application/vnd.ms-visio.comments+xml");
              }
          }

          m_overrideTypes.Add(VsdxConst.OpcPartName.Windows, "application/vnd.ms-visio.windows+xml");
         
      }
     
      private void AddShapeOleContentTypes(Shape shape, ForeignData data, bool hasActive)
      {
          string sourceFullName = null;
          string extension = null;

          string application = null;
            if (data != null && data.ForeignType != ForeignType.Object && data.ForeignType != ForeignType.Ink)
            {
                if (shape.Shapes != null)
                { 
                    foreach (Shape child in shape.Shapes)
                    {
                        AddShapeOleContentTypes(child, child.ForeignData, hasActive);
                    }
                }
                return;
            }
            if (data != null)
            {
                sourceFullName = data.m_objectSourceFullName;
                if (sourceFullName == null || sourceFullName == "")
                {
                    extension = FileFormatUtil.FileFormatToExtension(data.InnerFileFormatType, ".bin");
                    if (data.InnerFileFormatType == FileFormatType.Pdf
                          || data.m_IsNotDoc
                          || (shape.ForeignData.ObjectType & ObjectType.LinkedObject) != 0
                         || (data.InnerFileFormatType == FileFormatType.Doc && (shape.ForeignData.ObjectType & ObjectType.OLE2Named) != 0))
                    {
                        extension = ".bin";
                    }
                }
                else if ((shape.ForeignData.ObjectType & ObjectType.Control) != 0 && sourceFullName.IndexOf("activeX") != -1)
                {
                    extension = FileFormatUtil.GetExtension(sourceFullName);
                    hasActive = true;

                }
                else
                {
                    sourceFullName = "xl/embeddings/" + FileFormatUtil.GetFileName(sourceFullName);
                    extension = FileFormatUtil.GetExtension(sourceFullName);
                    if (data.InnerFileFormatType == FileFormatType.Pdf
                        || data.m_IsNotDoc
                        || (shape.ForeignData.ObjectType & ObjectType.LinkedObject) != 0
                        || (data.InnerFileFormatType == FileFormatType.Doc && (shape.ForeignData.ObjectType & ObjectType.OLE2Named) != 0))
                    {
                        extension = ".bin";
                    }
                }

                switch (extension.Substring(1))
                {
                    case "xls":
                    case "xltx":
                    case "xltm":
                        application = "application/vnd.ms-excel";
                        break;
                    case "xlsx":
                        application = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                        break;
                    case "xlsm":
                        application = "application/vnd.ms-excel.sheet.macroEnabled.12";
                        break;
                    case "doc":
                    case "dot":
                        application = "application/msword";
                        break;
                    case "docm":
                        application = "application/vnd.ms-word.document.macroEnabled.12";
                        break;
                    case "docx":
                        application = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
                        break;
                    case "dotm":
                        application = "application/vnd.ms-word.template.macroEnabled.12";
                        break;
                    case "dotx":
                        application = "application/vnd.openxmlformats-officedocument.wordprocessingml.template";
                        break;
                    case "ppt":
                        application = "application/vnd.ms-powerpoint";
                        break;
                    case "pptm":
                        application = "application/vnd.ms-powerpoint.presentation.macroEnabled.12";
                        break;
                    case "pptx":
                        application = "application/vnd.openxmlformats-officedocument.presentationml.presentation";
                        break;
                    case "sldx":
                        application = "application/vnd.openxmlformats-officedocument.presentationml.slide";
                        break;
                    case "vsd":
                        application = OpcContentType.Vsd;
                        break;
                    case "vsdx":
                        application = OpcContentType.Vsdx;
                        break;
                    case "bin":
                        if (hasActive)
                        {
                            application = OpcContentType.ActiveX;
                        }
                        else
                        {
                            application = OpenXMLUtil.ContentType_OleObject;
                        }

                        break;
                    default:
                        break;

                }

                if (application != null)
                {
                    if (hasActive && m_defaultTypes.Contains("bin"))
                    {
                        m_defaultTypes.Remove(extension.Substring(1));
                        m_defaultTypes.Add(extension.Substring(1), application);
                    }
                    else if (!m_defaultTypes.Contains(extension.Substring(1)))
                    {
                        m_defaultTypes.Add(extension.Substring(1), application);
                    }
                }
            }
  
            if (shape.Shapes != null)
            {
                foreach (Shape child in shape.Shapes)
                {
                    AddShapeOleContentTypes(child, child.ForeignData, hasActive);
                }
            }
      }

      private void AddOleContentTypes()
      {
          int count = m_diagram.Pages.Count;
          bool hasActive = false;
          for (int i = 0; i < count; i++)
          {
              Page page = m_diagram.Pages[i];
              int sCount = page.Shapes.Count;
              for (int j = 0; j < sCount; j++)
              {
                  Shape shape = page.Shapes[j];

                  AddShapeOleContentTypes(shape, shape.ForeignData, hasActive);
                    
              }
          }

            count = m_diagram.Masters.Count;
            hasActive = false;
            for (int i = 0; i < count; i++)
            {
                Master master = m_diagram.Masters[i];
                int sCount = master.Shapes.Count;
                for (int j = 0; j < sCount; j++)
                {
                    Shape shape = master.Shapes[j];

                    AddShapeOleContentTypes(shape, shape.ForeignData, hasActive);

                }
            }


        }

      
      
      private void AddImageTypes()
      {
          int index = -1;
          string fn = "";
          if (m_list.Count > 0)
          {
              for (int i = 0; i < m_list.Count; i++)
              {

                  if (m_list[i] is DataRelationship)
                  {
                      DataRelationship r = (DataRelationship)m_list[i];
                      index = r.Target.LastIndexOf('.') + 1;
                      fn = r.Target.Substring(index);
                  }
                  else if (m_list[i] is string)
                  {
                      string name =(string) m_list[i];
                      index = name.LastIndexOf('.') + 1;
                      fn = name.Substring(index);
                  }
                  if (!m_defaultTypes.Contains(fn))
                  {
                      AddImageInfoToContentTypeList(fn);
                  }
              }
          }
          if (m_masterlist.Count > 0)
          {
              for (int i = 0; i < m_masterlist.Count; i++)
              {
                  DataRelationship r = (DataRelationship)m_masterlist[i];
                  index = r.Target.LastIndexOf('.') + 1;
                  fn = r.Target.Substring(index);
                  if (!m_defaultTypes.Contains(fn))
                  {
                      AddImageInfoToContentTypeList(fn);
                  }
              }
          }
          
      }

      internal void AddImageInfoToContentTypeList(string imgFn)
      {
          string contentType = null;
          string suffix = null;
          try
          {
              suffix = imgFn;

              if (suffix == "jpeg")
              {
                  contentType = "image/" + suffix;
              }
              else if (suffix == "png")
              {
                  contentType = "image/" + suffix;
              }
              else if (suffix == "gif")
              {
                  contentType = "image/" + suffix;
              }
              else if (suffix == "emf")
              {
                  contentType = "image/x-emf";
              }
              else if (suffix == "wmf")
              {
                  contentType = "image/x-wmf";
              }
              else if (suffix == "bmp")
              {
                  contentType = "image/" + suffix;
              }
              else if (suffix == "tiff")
              {
                  contentType = "image/tiff";
              }

          }
          catch
          {
              if (imgFn.IndexOf(".jpg") != -1)
              {
                  suffix = "jpeg";
                  contentType = "image/" + suffix;
              }

          }
          if (contentType != null)
          {
              m_defaultTypes.Add(suffix,contentType);
          }
      }
      internal void Write()
      {
          m_writer.WriteStartDocument(true);
          m_writer.WriteStartElement("Types");
          m_writer.WriteAttributeString("xmlns", null, "http://schemas.openxmlformats.org/package/2006/content-types");

          // Write default content types.
          foreach (DictionaryEntry entry in m_defaultTypes)
          {
              WriteDefault(m_writer, (string)entry.Key, (string)entry.Value);
          }

          // Write overrides for content types.
          foreach (DictionaryEntry entry in m_overrideTypes)
          {
              WriteOverride(m_writer,(string)entry.Key, (string)entry.Value);
          }
          m_writer.WriteEndElement(); // end of root element
          m_writer.WriteEndDocument();

          m_writer.Flush();
      }
      private void WriteDefault(XmlTextWriter writer, string extension, string contentType)
      {
          writer.WriteStartElement("Default");
          writer.WriteAttributeString("Extension", null, extension);
          writer.WriteAttributeString("ContentType", null, contentType);
          writer.WriteEndElement();
      }

      private void WriteOverride(XmlTextWriter writer, string partName, string contentType)
      {
          writer.WriteStartElement("Override");
          writer.WriteAttributeString("PartName", partName);
          writer.WriteAttributeString("ContentType", contentType);
          writer.WriteEndElement();
      }


  }
}
