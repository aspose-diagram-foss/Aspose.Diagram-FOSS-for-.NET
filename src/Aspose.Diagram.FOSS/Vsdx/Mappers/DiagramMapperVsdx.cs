using System;
using System.IO;
using Aspose.Diagram.Manipulation;
using Aspose.Diagram.Themes;
using System.Collections;
using Aspose.Diagram.Internal.Rendering;
using Aspose.Diagram.Pal;

namespace Aspose.Diagram
{
    internal class DiagramMapperVsdx: Mapper
    {
        private Diagram m_diagram;
        private VsdxOpcHelper m_vsdxOpcHelper;
        private Stream m_stream;
        private SaveFileFormat m_format;
        private LoadOptions m_options;
        public DiagramMapperVsdx(Diagram diagram, VsdxOpcHelper vsdxOpcHelper, LoadOptions options)
        {
            m_diagram = diagram;
            m_options = options == null ? new LoadOptions() : options;
            if (m_diagram.Colors.Count == 0)
            {
                DiagramMaker.SetColors(m_diagram.Colors);
            }
            m_diagram.Version = "15";
            m_vsdxOpcHelper = vsdxOpcHelper;
            m_diagram.DocumentProps.PreviewPicture = m_vsdxOpcHelper.GetPreviewPicture();
        }
        public DiagramMapperVsdx(Diagram diagram, Stream stream, SaveFileFormat format)
        {
            m_options = new LoadOptions();
            m_diagram = diagram;
            m_format = format;
            m_stream = stream;
            if (m_diagram.Colors.Count == 0)
            {
                DiagramMaker.SetColors(m_diagram.Colors);
            }
            m_diagram.Version = "15";

        }
        public override void Load()
        {

            if ((m_options.LoadFilter.LoadDataFilterOptions & LoadDataFilterOptions.DocumentProperties) != 0)
            {
                VsdxXmlHelperR docCoreHelper = GetXmlHelperR(VsdxConst.OpcPartName.DocCoreProperties);
                if (docCoreHelper != null)
                {
                    new DocumentPropertiesMapperVsdx(m_diagram.DocumentProps, docCoreHelper).Load();
                }
                VsdxXmlHelperR docPHelper = GetXmlHelperR(VsdxConst.OpcPartName.DocProperties);
                if (docPHelper != null)
                {
                    new DocumentPropertiesMapperVsdx(m_diagram.DocumentProps, docPHelper).Load();
                }
                VsdxXmlHelperR docCustomHelper = GetXmlHelperR(VsdxConst.OpcPartName.DocCustomProperties);
                if (docCustomHelper != null)
                {
                    new DocCustomPropertiesMapperVsdx(m_diagram, docCustomHelper).Load();
                }
            }
            if (m_options.LoadFilter.LoadDataFilterOptions != LoadDataFilterOptions.DocumentProperties)
            {
                if (m_options.LoadFilter.LoadDataFilterOptions != LoadDataFilterOptions.All && (m_options.LoadFilter.LoadDataFilterOptions & LoadDataFilterOptions.Font) != 0)
                {
                    VsdxXmlHelperR docHelper = GetXmlHelperR(VsdxConst.OpcPartName.VisioDocument);
                    if (docHelper == null)
                    {
                        return;
                    }
                    new VisioDocumentMapperVsdx(m_diagram, docHelper).Load();
                    return;
                }
                else
                {
                    VsdxXmlHelperR docHelper = GetXmlHelperR(VsdxConst.OpcPartName.VisioDocument);
                    if (docHelper == null)
                    {
                        return;
                    }
                    new VisioDocumentMapperVsdx(m_diagram, docHelper).Load();
                }
                this.LoadThemes();
                this.LoadMasters();
                this.LoadPages(m_options);
   
                LoadValidation();
                LoadCustomUI();
                LoadDataConnections();
                if ((m_options.LoadFilter.LoadDataFilterOptions & LoadDataFilterOptions.SolutionXML) != 0)
                {
                    LoadSolutionXMLs();
                }
                VsdxXmlHelper helper = GetXmlHelperR(VsdxConst.OpcPartName.Comments);
                if (helper != null)
                {
                    new CommentsMapperVsdx(m_diagram, helper).Load();
                }
                new WindowsMapperVsdx(m_diagram, GetXmlHelperR(VsdxConst.OpcPartName.Windows)).Load();
            }
        }

        

        public void LoadRecordsets()
        {
            VsdxXmlHelperR helper = GetXmlHelperR(VsdxConst.OpcPartName.Recordsets);
        }
        public void LoadDataConnections()
        {
            VsdxXmlHelperR helper = GetXmlHelperR(VsdxConst.OpcPartName.Connections);
            if (helper != null)
            {
                new DataConnectionsMapperVsdx(m_diagram, helper).Load();
            }
        }
        
        public void LoadSolutionXMLs()
        {
            VsdxXmlHelperR helper = GetXmlHelperR(VsdxConst.OpcPartName.Solutions);
            if (helper != null)
            {
                new SolutionsMapperVsdx(m_diagram, helper).Load();
                foreach (SolutionXML solution in m_diagram.SolutionXMLs)
                {
                    VsdxXmlHelperR shelper = GetXmlHelperR(VsdxConst.OpcPartName.Solutions, solution.RelId,false);
                    if (shelper != null)
                    {
                        new SolutionMapperVsdx(m_diagram, solution, shelper).Load();
                    }
                }
            }
        }
        private void LoadValidation()
        {
            Stream doc = m_vsdxOpcHelper.GetDocument(VsdxConst.OpcPartName.Validation);
            if (doc != null)
            {
                this.m_diagram.OpenXMLKeepData.HasValidation = true;
                XMLHelperR xmlHelperR = new XMLHelperR(doc);
                if (xmlHelperR.ReadElement(DiagramConst.Validation))
                {
                    new ValidationMapperXML(m_diagram.Validation, xmlHelperR).Load();
                }
            }
        }
        private void LoadCustomUI()
        {
            VsdxXmlHelperR helper = GetXmlHelperR(VsdxConst.OpcPartName.CustomUI);
            if (helper != null)
            {
                m_diagram.RibbonX = helper.ReadWholeXmlValue("xml");
            }
        }
        private void LoadPages(LoadOptions options)
        {
            m_diagram.CheckInterrupted();
            ArrayList ps = new ArrayList();
            bool isLoading = true;
            if (options != null)
            {
                ps = options.Pages;
            }
            new PagesMapperVsdx(m_diagram, GetXmlHelperR(VsdxConst.OpcPartName.Pages)).Load();
            foreach (Page itemPage in m_diagram.Pages)
            {
                if (ps.Count > 0)
                {
                    for (int i = 0; i < ps.Count; i++)
                    {
                        if (ps[i] is int)
                        {
                            int index = (int)ps[i];
                            if (itemPage.Index != index)
                            {
                                isLoading = false;
                                continue;
                            }
                            else
                            {
                                isLoading = true;
                                break;
                            }
                        }
                    }
                }

                VsdxXmlHelperR helper = GetXmlHelperR(VsdxConst.OpcPartName.Pages, itemPage.RelId,true);//only page have encoding ,there's no encoding in customui or solution net51768
                if (helper != null && isLoading)
                {
                    new PageContentMapperVsdx(m_diagram, itemPage,helper).Load();
                }
            }
            this.SetPageBackground();
        }

        private void SetPageBackground()
        {
            foreach (Page page in m_diagram.Pages)
            {
                page.BackPage = m_diagram.Pages.GetPage(page.BackPageID);

                if (page.BackPage != null)
                {
                    Page background = m_diagram.Pages.GetPage(page.BackPage.ID);
                    if (background != null)
                        background.Background = BOOL.True;
                }
            }
            m_diagram.Pages.SortBackground();
        }

        private void LoadMasters()
        {
            m_diagram.CheckInterrupted();
            VsdxXmlHelperR masterXmlHelper = GetXmlHelperR(VsdxConst.OpcPartName.Masters);
            if (masterXmlHelper != null)
            {
                new MastersMapperVsdx(m_diagram, masterXmlHelper).Load();
                foreach (Master itemMaster in m_diagram.Masters)
                {
                    VsdxXmlHelperR helper = GetXmlHelperR(VsdxConst.OpcPartName.Masters, itemMaster.RelId, true);
                    if (helper != null)
                    {
                        new ShapesMapperVsdx(null, m_diagram, itemMaster.Shapes, helper).Load();
                    }
                }
            }
        }

        private void LoadThemes()
        {
            LoadPresetTheme(0);

            // Read the other themes. But they will regroup when use in page or shape, so there is DrawingThemeVariant class.
            foreach (OpcPackagePart itemPart in m_vsdxOpcHelper.GetDocumentsByContentType(VsdxConst.OpcPartContentType.Theme))
            {
                if (itemPart.Stream.Length > 0)
                {
                    Theme theme = new Theme(m_diagram.Themes.Node);
                    theme.KeepZip = m_diagram.OpenXMLKeepData.OriginFile.zFile;
                    theme.m_KeepFn = itemPart.Name.Substring(1);

                    new ThemeMapperVsdx(theme, new VsdxXmlHelperR(itemPart.Stream, false)).Load();
                    m_diagram.Themes.Add(theme);
                }
            }
            if(m_diagram.Themes.Count ==1)
            {
                LoadPresetTheme(34);
            }
        }

        internal Theme LoadPresetTheme(int index)
        {
            string filepath = Theme.GetThemeTemplateName(index);
            Theme theme = new Theme(m_diagram.Themes.Node);
            ThemeMapperVsdx themeReader = new ThemeMapperVsdx(theme, new VsdxXmlHelperR(PalSystem.FetchResourceStream(filepath), false));
            themeReader.Load();
            m_diagram.Themes.Add(theme);
            return theme;
        }

        private VsdxXmlHelperR GetXmlHelperR(string opcPartName)
        {
            Stream doc = m_vsdxOpcHelper.GetDocument(opcPartName);
            if (doc != null)
                return new VsdxXmlHelperR(doc,false);
            else
                return null;
        }  

        private VsdxXmlHelperR GetXmlHelperR(string opcParentPartName, string relId, bool isGetEncoding)
        {
            Stream doc = null;
            String path = m_vsdxOpcHelper.GetDocumentPath(opcParentPartName, relId);
            if(path != null)
            {
                doc = m_vsdxOpcHelper.GetDocument(path);
            }
            Hashtable ole = m_vsdxOpcHelper.GetImages(opcParentPartName, relId);
            if (doc != null && doc.Length != 0)
                return new VsdxXmlHelperR(doc, ole, isGetEncoding);
            else
                return null;
        }



        public override void Save()
        {
            Aspose.Diagram.OpenXML.ExpWhole.WriteToZip(this.m_diagram, m_stream,m_format);
        }
    }
}
