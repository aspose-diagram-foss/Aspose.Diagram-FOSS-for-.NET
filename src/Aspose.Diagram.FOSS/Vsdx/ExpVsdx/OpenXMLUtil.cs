using System;
using System.Text;
using Aspose.Diagram.Images;
using Aspose.Diagram.Pal;

namespace Aspose.Diagram.OpenXML
{
    internal class OpenXMLUtil
    {
        internal static bool USE_ssmlMain2006_Flag = true;
        internal static bool PROC_Chart_Flag = true;

        internal const string
        MarkupCompatibility_2006 = "http://schemas.openxmlformats.org/markup-compatibility/2006";
        internal const string
      Chart20070802 = "http://schemas.microsoft.com/office/drawing/2007/8/2/chart";

        internal static string
          NS_ssmlMain_2006 = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";

        internal static string
          NS_ssmlMain_200605 = "http://schemas.openxmlformats.org/spreadsheetml/2006/5/main";

        internal static string
          NS_r = "http://schemas.openxmlformats.org/officeDocument/2006/relationships";

        internal static string
          NS_ssmlMain_200909 = "http://schemas.microsoft.com/office/spreadsheetml/2009/9/main";

        internal const string RelType_OfficeDocument = "http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument";
        internal const string RelType_SST = "http://schemas.openxmlformats.org/officeDocument/2006/relationships/sharedStrings";
        internal const string RelType_Style = "http://schemas.openxmlformats.org/officeDocument/2006/relationships/styles";
        internal const string RelType_Worksheet = "http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet";
        internal const string RelType_Chartsheet = "http://schemas.openxmlformats.org/officeDocument/2006/relationships/chartsheet";
        internal const string RelType_Theme = "http://schemas.openxmlformats.org/officeDocument/2006/relationships/theme";
        internal const string RelType_VbaProject = "http://schemas.microsoft.com/office/2006/relationships/vbaProject";
        internal const string RelType_VbaProjectSignature = "http://schemas.microsoft.com/office/2006/relationships/vbaProjectSignature";
        internal const string RelType_VbaProjectSignatureAgile = "http://schemas.microsoft.com/office/2014/relationships/vbaProjectSignatureAgile";

        internal const string RelType_Href = "http://schemas.openxmlformats.org/officeDocument/2006/relationships/hyperlink";
        internal const string RelType_Image = "http://schemas.openxmlformats.org/officeDocument/2006/relationships/image";
        internal const string RelType_Drawing = "http://schemas.openxmlformats.org/officeDocument/2006/relationships/drawing";
        internal const string RelType_VmlDrawing = "http://schemas.openxmlformats.org/officeDocument/2006/relationships/vmlDrawing";
        internal const string RelType_Chart = "http://schemas.openxmlformats.org/officeDocument/2006/relationships/chart";
        internal const string RelType_Comments = "http://schemas.openxmlformats.org/officeDocument/2006/relationships/comments";
        internal const string RelType_PivotCacheDef = "http://schemas.openxmlformats.org/officeDocument/2006/relationships/pivotCacheDefinition";
        internal const string RelType_PivotTable = "http://schemas.openxmlformats.org/officeDocument/2006/relationships/pivotTable";
        internal const string RelType_PrinterSettings = "http://schemas.openxmlformats.org/officeDocument/2006/relationships/printerSettings";
        internal const string RelType_PivotCacheRecords = "http://schemas.openxmlformats.org/officeDocument/2006/relationships/pivotCacheRecords";
        internal const string RelType_ExternalLink = "http://schemas.openxmlformats.org/officeDocument/2006/relationships/externalLink";
        internal const string RelType_ExternalLinkPath = "http://schemas.openxmlformats.org/officeDocument/2006/relationships/externalLinkPath";
        internal const string RelType_OleObject = "http://schemas.openxmlformats.org/officeDocument/2006/relationships/oleObject";
        internal const string RelType_Control = "http://schemas.openxmlformats.org/officeDocument/2006/relationships/control";
        internal const string RelType_ControlBinary = "http://schemas.microsoft.com/office/2006/relationships/activeXControlBinary";
        internal const string RelType_ChartUserShapes = "http://schemas.openxmlformats.org/officeDocument/2006/relationships/chartUserShapes";
        internal const string RelType_Table = "http://schemas.openxmlformats.org/officeDocument/2006/relationships/table";
        internal const string RelType_Connections = "http://schemas.openxmlformats.org/officeDocument/2006/relationships/connections";
        internal const string RelType_Package = "http://schemas.openxmlformats.org/officeDocument/2006/relationships/package";
        internal const string RelType_UIUserCustom = "http://schemas.microsoft.com/office/2006/relationships/ui/userCustomization";
        internal const string RelType_CustomProperty = "http://schemas.openxmlformats.org/officeDocument/2006/relationships/customProperty";
        internal const string RelType_CustomXml = "http://schemas.openxmlformats.org/officeDocument/2006/relationships/customXml";
        internal const string RelType_Usernames = "http://schemas.openxmlformats.org/officeDocument/2006/relationships/usernames";
        internal const string RelType_CustomXmlProps = "http://schemas.openxmlformats.org/officeDocument/2006/relationships/customXmlProps";

        internal const string RelType_RevisionHeaders = "http://schemas.openxmlformats.org/officeDocument/2006/relationships/revisionHeaders";
        internal const string RelType_RevisionLog = "http://schemas.openxmlformats.org/officeDocument/2006/relationships/revisionLog";
        internal const string RelType_SlicerCache = "http://schemas.openxmlformats.org/officeDocument/2006/relationships/slicerCache";
        internal const string RelType_SlicerCacheMS = "http://schemas.microsoft.com/office/2007/relationships/slicerCache";
        internal const string RelType_Slicer = "http://schemas.openxmlformats.org/officeDocument/2006/relationships/slicer";
        internal const string RelType_CtrlProp = "http://schemas.openxmlformats.org/officeDocument/2006/relationships/ctrlProp";
        internal const string RelType_SlicerMS = "http://schemas.microsoft.com/office/2007/relationships/slicer";
        internal const string RelType_DigitalSignatureOrigin = "http://schemas.openxmlformats.org/package/2006/relationships/digital-signature/origin";
        internal const string RelType_AttachedToolbars = "http://schemas.microsoft.com/office/2006/relationships/attachedToolbars";
        internal const string RelType_UIExtensibility = "http://schemas.microsoft.com/office/2006/relationships/ui/extensibility";
        internal const string RelType_QueryTable = "http://schemas.openxmlformats.org/officeDocument/2006/relationships/queryTable";
        internal const string RelType_XmlMap = "http://schemas.openxmlformats.org/officeDocument/2006/relationships/xmlMaps";
        internal const string RelType_CustomDataProps = "http://schemas.microsoft.com/office/2007/relationships/customDataProps";
        internal const string RelType_Diagram = "http://schemas.openxmlformats.org/drawingml/2006/diagram";
        internal const string RelType_TableSingleDiagram = "http://schemas.openxmlformats.org/officeDocument/2006/relationships/tableSingleDiagram";
        internal const string RelType_Timeline = "http://schemas.microsoft.com/office/2011/relationships/timeline";
        internal const string RelType_TimelineCache = "http://schemas.microsoft.com/office/2011/relationships/timelineCache";

        //add by john
        internal const string RelType_Drawing2010Main = "http://schemas.microsoft.com/office/drawing/2010/main";
        internal const string RelType_Drawing2010Slicer = "http://schemas.microsoft.com/office/drawing/2010/slicer";
        //end

        internal const string ContentType_Relationships = "application/vnd.openxmlformats-package.relationships+xml";
        internal const string ContentType_Xml = "application/xml";
        internal const string ContentType_PrinterSettings = "application/vnd.openxmlformats-officedocument.spreadsheetml.printerSettings";
        internal const string ContentType_Theme = "application/vnd.openxmlformats-officedocument.theme+xml";
        internal const string ContentType_Styles = "application/vnd.openxmlformats-officedocument.spreadsheetml.styles+xml";
        internal const string ContentType_WorkbookMacroEnabled = "application/vnd.ms-excel.sheet.macroEnabled.main+xml";
        internal const string ContentType_WorkbookMacroEnabledTemplate = "application/vnd.ms-excel.template.macroEnabled.main+xml";
        internal const string ContentType_WorkbookAddinMacroEnabled = "application/vnd.ms-excel.addin.macroEnabled.main+xml";
        internal const string ContentType_VbaProject = "application/vnd.ms-office.vbaProject";
        internal const string ContentType_VbaProjectSignatureAgile = "application/vnd.ms-office.vbaProjectSignatureAgile";

        internal const string ContentType_Workbook = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml";
        internal const string ContentType_WorkbookTemplate = "application/vnd.openxmlformats-officedocument.spreadsheetml.template.main+xml";
        internal const string ContentType_AppProps = "application/vnd.openxmlformats-officedocument.extended-properties+xml";
        internal const string ContentType_Worksheet = "application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml";
        internal const string ContentType_Chartsheet = "application/vnd.openxmlformats-officedocument.spreadsheetml.chartsheet+xml";
        internal const string ContentType_Comments = "application/vnd.openxmlformats-officedocument.spreadsheetml.comments+xml";
        internal const string ContentType_Vml = "application/vnd.openxmlformats-officedocument.vmlDrawing";
        internal const string ContentType_Drawing = "application/vnd.openxmlformats-officedocument.drawing+xml";
        internal const string ContentType_DrawingChart = "application/vnd.openxmlformats-officedocument.drawingml.chart+xml";
        internal const string ContentType_DrawingChartStyle = "application/vnd.ms-office.chartstyle+xml";
        internal const string ContentType_DrawingChartColors = "application/vnd.ms-office.chartcolorstyle+xml";
        internal const string ContentType_SST = "application/vnd.openxmlformats-officedocument.spreadsheetml.sharedStrings+xml";
        internal const string ContentType_CoreProps = "application/vnd.openxmlformats-package.core-properties+xml";
        internal const string ContentType_CustProps = "application/vnd.openxmlformats-officedocument.custom-properties+xml";
        internal const string ContentType_PivotCacheRecords = "application/vnd.openxmlformats-officedocument.spreadsheetml.pivotCacheRecords+xml";
        internal const string ContentType_PivotCacheDef = "application/vnd.openxmlformats-officedocument.spreadsheetml.pivotCacheDefinition+xml";
        internal const string ContentType_PivotTable = "application/vnd.openxmlformats-officedocument.spreadsheetml.pivotTable+xml";

        internal const string ContentType_Docm = "application/vnd.ms-word.document.macroEnabled.main+xml";
        internal const string ContentType_Docx = "application/vnd.openxmlformats-officedocument.wordprocessingml.document.main+xml";

        //add by john
        internal const string ContentType_PivotCacheDef_Xlsb = "application/vnd.ms-excel.pivotCacheDefinition";
        internal const string ContentType_PivotCacheRecords_Xlsb = "application/vnd.ms-excel.pivotCacheRecords";
        internal const string ContentType_PivotTable_Xlsb = "application/vnd.ms-excel.pivotTable";
        //end

        internal const string ContentType_ActiveXXml = "application/vnd.ms-office.activeX+xml";
        internal const string ContentType_ActiveXBin = "application/vnd.ms-office.activeX";
        internal const string ContentType_ExternalLink = "application/vnd.openxmlformats-officedocument.spreadsheetml.externalLink+xml";
        internal const string ContentType_ExternalLinkBin = "application/vnd.ms-excel.externalLink";

        internal const string ContentType_OleObject = "application/vnd.openxmlformats-officedocument.oleObject";
        internal const string ContentType_Chartshapes = "application/vnd.openxmlformats-officedocument.drawingml.chartshapes+xml";
        internal const string ContentType_Table = "application/vnd.openxmlformats-officedocument.spreadsheetml.table+xml";
        internal const string ContentType_TableBin = "application/vnd.ms-excel.table";
        internal const string ContentType_Connections = "application/vnd.openxmlformats-officedocument.spreadsheetml.connections+xml";
        internal const string ContentType_ConnectionsBin = "application/vnd.ms-excel.connections";

        internal const string ContentType_QueryTable = "application/vnd.openxmlformats-officedocument.spreadsheetml.queryTable+xml";
        internal const string ContentType_QueryTableBin = "application/vnd.ms-excel.queryTable";

        internal const string ContentType_VbaProjectSignature = "application/vnd.ms-office.vbaProjectSignature";
        internal const string ContentType_DiagramDrawing = "application/vnd.ms-office.drawingml.diagramDrawing+xml";
        internal const string ContentType_DiagramLayout = "application/vnd.openxmlformats-officedocument.drawingml.diagramLayout+xml";
        internal const string ContentType_DiagramStyle = "application/vnd.openxmlformats-officedocument.drawingml.diagramStyle+xml";
        internal const string ContentType_DiagramData = "application/vnd.openxmlformats-officedocument.drawingml.diagramData+xml";
        internal const string ContentType_DiagramColors = "application/vnd.openxmlformats-officedocument.drawingml.diagramColors+xml";
        internal const string ContentType_SpreadsheetmlCustProps = "application/vnd.openxmlformats-officedocument.spreadsheetml.customProperty";
        internal const string ContentType_CustomXmlProps = "application/vnd.openxmlformats-officedocument.customXmlProperties+xml";
        internal const string ContentType_RevisionLog = "application/vnd.openxmlformats-officedocument.spreadsheetml.revisionLog+xml";
        internal const string ContentType_RevisionLogBin = "application/vnd.ms-excel.revisionLog";

        internal const string ContentType_UserNames = "application/vnd.openxmlformats-officedocument.spreadsheetml.userNames+xml";
        internal const string ContentType_UserNamesBin = "application/vnd.ms-excel.userNames";

        internal const string ContentType_RevisionHeaders = "application/vnd.openxmlformats-officedocument.spreadsheetml.revisionHeaders+xml";
        internal const string ContentType_RevisionHeadersBin = "application/vnd.ms-excel.revisionHeaders";

        internal const string ContentType_SlicerCacheMS = "application/vnd.ms-excel.slicerCache+xml";
        internal const string ContentType_SlicerMS = "application/vnd.ms-excel.slicer+xml";

        internal const string ContentType_SlicerCache_Xlsb = "application/vnd.ms-excel.slicerCache";
        internal const string ContentType_Slicer_Xlsb = "application/vnd.ms-excel.slicer";


        internal const string ContentType_TimelineCache = "application/vnd.ms-excel.timelineCache+xml";
        internal const string ContentType_Timeline = "application/vnd.ms-excel.timeline+xml";

        internal const string ContentType_CtrlProp = "application/vnd.ms-excel.controlproperties+xml";

        internal const string ContentType_SlicerCache = "application/vnd.openxmlformats-officedocument.spreadsheetml.slicerCache+xml";
        internal const string ContentType_Slicer = "application/vnd.openxmlformats-officedocument.spreadsheetml.slicer+xml";
        internal const string ContentType_PackageDigitalSignatureOrigin = "application/vnd.openxmlformats-package.digital-signature-origin";
        internal const string ContentType_PackageDigitalSignatureXmlsignature = "application/vnd.openxmlformats-package.digital-signature-xmlsignature+xml";
        internal const string ContentType_AttachedToolbars = "application/vnd.ms-excel.attachedToolbars";
        internal const string ContentType_Ink = "application/inkml+xml";
        internal const string ContentType_CustomDataProps = "application/vnd.ms-excel.customDataProperties+xml";
        internal const string ContentType_TableSingleDiagram = "application/vnd.openxmlformats-officedocument.spreadsheetml.tableSingleDiagram+xml";

        internal const string URI = "{B025F937-C7B1-47D3-B67F-A62EFF666E3E}";
        internal const string XMLNS_X14 = "http://schemas.microsoft.com/office/spreadsheetml/2009/9/main";
        internal const string XMLNS = "http://schemas.microsoft.com/office/excel/2006/main";
   

        

        internal static string EncodeString(string s)
        {
            return s;
        }


        internal static int GetStringEndNumber(string s)
        {
            if (s == null || s.Length == 0)
                return -1;

            int rt = -1;
            try
            {
                bool hasNum = false;
                StringBuilder buf = new StringBuilder(s.Length);
                for (int i = s.Length - 1; i >= 0; i--)
                {
                    char c = s[i];
                    if (c >= '0' && c <= '9')
                    {
                        hasNum = true;
                        buf.Insert(0, c);
                    }
                    else
                        break;
                }

                if (hasNum)
                    rt = PalFormatter.ParseInt(buf.ToString());
            }
            catch
            {
                //ignored
            }

            return rt;
        }


        internal static string GetImgFilename(string fn, int index, byte[] data)
        {
             String type  = ImageUtil.ImageTypeToString(ImageUtil.GetImageType(data));
             if (type.Length == 0)
             {
                 return "";
             }
            return fn + index + "." + (data == null ? "bmp" : ImageUtil.ImageTypeToString(ImageUtil.GetImageType(data)));
        }

    }

}
