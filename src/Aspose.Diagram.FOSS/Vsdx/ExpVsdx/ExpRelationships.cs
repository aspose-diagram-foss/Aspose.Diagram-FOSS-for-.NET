using System.Collections;
using Aspose.Diagram.Themes;

namespace Aspose.Diagram.OpenXML
{
  internal class ExpRelationships

  {
      internal static void WritePkgRels(Diagram diagram, XmlTextWriter writer)
      {
          ArrayList list = new ArrayList();

          int startRid = 1;
          DataRelationship rel = null;

          rel = new DataRelationship("rId" + startRid++,
            "http://schemas.openxmlformats.org/package/2006/relationships/metadata/core-properties",
            "docProps/core.xml", null);
          list.Add(rel);

          if (diagram.DocumentProps.PreviewPicture != null)
          {
              rel = new DataRelationship("rId" + startRid++,
                 "http://schemas.openxmlformats.org/package/2006/relationships/metadata/thumbnail",
                 "docProps/thumbnail.emf", null);
              list.Add(rel);
          }
          if (diagram.RibbonX != null && diagram.RibbonX.Length >0)
          {
              rel = new DataRelationship("rId" + startRid++,
                "http://schemas.microsoft.com/office/2007/relationships/ui/extensibility",
                "visio/customUI/customUI1.xml", null);
              list.Add(rel);
          }
          rel = new DataRelationship("rId" + startRid++,
            "http://schemas.microsoft.com/visio/2010/relationships/document",
            "visio/document.xml", null);
          list.Add(rel);

          rel = new DataRelationship("rId" + startRid++,
               "http://schemas.openxmlformats.org/officeDocument/2006/relationships/custom-properties",
               "docProps/custom.xml", null);
          list.Add(rel);

          rel = new DataRelationship("rId" + +startRid++,
            "http://schemas.openxmlformats.org/officeDocument/2006/relationships/extended-properties",
            "docProps/app.xml", null);
          list.Add(rel);


          WriteRelations(writer, list);
      }
      internal static void WriteDocumentRels(Diagram diagram,XmlTextWriter writer)
      {
          ArrayList list = new ArrayList();

          int startRid = 1;
         DataRelationship rel = null;

            if (diagram.Masters.Count > 0)
            {

                rel = new DataRelationship("rId" + startRid++,
                  "http://schemas.microsoft.com/visio/2010/relationships/masters",
                  "masters/masters.xml", null);
                list.Add(rel);
            }

          rel = new DataRelationship("rId" + startRid++,
             "http://schemas.microsoft.com/visio/2010/relationships/pages",
             "pages/pages.xml", null);
          list.Add(rel);

          rel = new DataRelationship("rId" + startRid++,
            "http://schemas.microsoft.com/visio/2010/relationships/windows",
            "windows.xml", null);
          list.Add(rel);



          if (diagram.SolutionXMLs.Count>0)
          {
              rel = new DataRelationship("rId" + startRid++,
      "http://schemas.microsoft.com/visio/2010/relationships/solutions",
      "solutions/solutions.xml", null);
              list.Add(rel);
          }

          if (diagram.Pages.haveComments())
          {
              rel = new DataRelationship("rId" + startRid++,
      "http://schemas.microsoft.com/visio/2010/relationships/comments",
      "comments.xml", null);
              list.Add(rel);
          }
          if (diagram.Themes.Count > 0)
          {
              int count = 1;
              foreach (Theme theme in diagram.Themes)
              {
                  if (theme.m_KeepFn == null)
                  {
                      continue;
                  }
                  rel = new DataRelationship("rId" + startRid++,
                      "http://schemas.openxmlformats.org/officeDocument/2006/relationships/theme",
                      "theme/theme"+(count++) +".xml", null);
                  list.Add(rel);
                  
              }
          }
          if (diagram.OpenXMLKeepData !=null && diagram.OpenXMLKeepData.HasValidation)
          {
              rel = new DataRelationship("rId" + startRid++,
      VsdxConst.Validation,
      "validation.xml", null);
              list.Add(rel);
          }
          if (diagram.DataConnections.Count >0)
          {
              rel = new DataRelationship("rId" + startRid++,
      VsdxConst.DataConnections,
      "data/connections.xml", null);
              list.Add(rel);
          }
          
          WriteRelations(writer, list);
      }

      internal static void WriteMastersRels(MasterCollection masters,XmlTextWriter writer)
      {
          ArrayList list = new ArrayList();

          int startRid = 1;
          DataRelationship rel = null;

          foreach (Master master in masters)
          {
              rel = new DataRelationship(master.RelId,
                "http://schemas.microsoft.com/visio/2010/relationships/master",
                "master"+startRid+".xml", null);
              startRid++;
              list.Add(rel);
          }         

          WriteRelations(writer, list);
      }
      internal static void WritePageMasterRels(Page page, XmlTextWriter writer)
      {
          ArrayList list = new ArrayList();

          int startRid = 1;
          DataRelationship rel = null;

          

          WriteRelations(writer, list);
      }
      

      internal static void WriteSolutionsRels(SolutionXMLCollection solutions, XmlTextWriter writer)
      {
          ArrayList list = new ArrayList();

          int startRid = 1;
          DataRelationship rel = null;

          foreach (SolutionXML solution in solutions)
          {
              rel = new DataRelationship("rId" + startRid,
  "http://schemas.microsoft.com/visio/2010/relationships/solution",
  "solution" + startRid + ".xml", null);
              startRid++;
              list.Add(rel);
          }

          WriteRelations(writer, list);
      }

      internal static void WritePagesRels(PageCollection pages, XmlTextWriter writer)
      {
          ArrayList list = new ArrayList();

          int startRid = 1;
          DataRelationship rel = null;

          foreach (Page page in pages)
          {
                rel = new DataRelationship("rId" + startRid,
    "http://schemas.microsoft.com/visio/2010/relationships/page",
    "page" + startRid + ".xml", null);
                startRid++;
               list.Add(rel);
          }

          WriteRelations(writer, list);
      }

    internal static void WriteRelations(XmlTextWriter writer, ArrayList relList)
    {
      writer.WriteStartDocument(true);
      writer.WriteStartElement("Relationships");
      writer.WriteAttributeString(null, "xmlns", null, "http://schemas.openxmlformats.org/package/2006/relationships");

      for (int i = 0; i < relList.Count; i++)
      {
          if (relList[i] is DataRelationship)
          {
              DataRelationship rel = (DataRelationship)relList[i];
              WriteOneRelationship(writer, rel);
          }
      }
      writer.WriteEndElement(); // end of root element
      writer.WriteEndDocument();
      writer.Flush();
    }

    internal static void WriteOneRelationship(XmlTextWriter writer, DataRelationship rel)
    {
        writer.WriteStartElement("Relationship");
        writer.WriteAttributeString("Id", rel.Id);
        writer.WriteAttributeString("Type", rel.Type);
        writer.WriteAttributeString("Target", OpenXMLUtil.EncodeString(rel.Target));
        if (rel.TargetMode != null && rel.TargetMode.Length != 0)
        {
            writer.WriteAttributeString("TargetMode", rel.TargetMode);
        }
        writer.WriteEndElement();
    }


   
  }
}
