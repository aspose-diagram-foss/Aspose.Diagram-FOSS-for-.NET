namespace Aspose.Diagram
{
    internal class VisioDocumentMapperVsdx: VsdxMapper
    {
        private Diagram m_diagram;

        public VisioDocumentMapperVsdx(Diagram diagram, VsdxXmlHelperR vsdxXmlHelper)
            : base(diagram.Node, vsdxXmlHelper)
        {
            m_diagram = diagram;

            InitBuiltInFonts();
            
        }
        private void InitBuiltInFonts()
        {
            string[] fontNames = new string[]
                {"Arial Unicode MS",
                "Symbol",
                "Calibri",// J50073 FontName=="0"
                "Wingdings"               
                };
            foreach (string fontName in fontNames)
            {
                Font font = new Font(m_diagram.Fonts.Node);
                font.Name = fontName;
                font.ID = m_diagram.Fonts.Add(font) + 1;
            }
        }
        protected override void ReadChildElements()
        {
            NullableString element = new NullableString();
            element.Value = "";
            while (m_vsdxXmlHelperR.ReadElement(element, Node.NodeName))//some element exist 
            {
                if (element.Value == DocSetConst.DocumentSettings)
                {
                    LoadDocumentSettings();
                }
                else if (element.Value == DiagramConst.Colors)
                {
                    LoadColors();
                }
                else if (element.Value == DiagramConst.ColorEntry)
                {
                    LoadColorEntry();
                }
                else if (element.Value == DiagramConst.FaceNames)
                {
                    LoadFaceNames();
                }
                else if (element.Value == DiagramConst.FaceName)
                {
                    LoadFaceName();
                }
                else if (element.Value == DiagramConst.StyleSheets)
                {
                    LoadStyleSheets();
                }
                else if (element.Value == DiagramConst.DocumentSheet)
                {
                    LoadDocumentSheet();
                }
                else if (element.Value == DiagramConst.EventList)
                {
                    LoadEventList();
                }
                else if (element.Value == EventItemConst.EventItem)
                {
                    LoadEventItem();
                }
                else if (element.Value == DiagramConst.HeaderFooter)
                {
                    LoadHeaderFooter();
                }
            }
        }
        


        public override void Load()
        {
            try
            {
                NullableString element = new NullableString();
                element.Value = "";
                if (XmlHelperR.ReadElement(element) == false || element.Value != DiagramConst.Document)
                    Except.DiagramException(Resource.GetString("noexpelem", DiagramConst.Document));

                base.Load();

 
            }
            finally
            {
                XmlHelperR.Dispose();
            }
        }


        public void LoadDocumentSettings()
        {
            new DocumentSettingMapperVsdx(m_diagram.DocumentSettings,m_vsdxXmlHelperR).Load();
        }

        public void LoadColors() { }

        public void LoadColorEntry()
        {
            int colorIX = XmlHelperR.ReadAttributeInt(DiagramConst.IX, ShareConst.IntDefault);
            ColorEntry colorEntry = m_diagram.Colors.GetColorEntry(colorIX);
            if (colorEntry == null)
            {
                colorEntry = new ColorEntry(m_diagram.Colors.Node);
                colorEntry.IX = colorIX;
                m_diagram.Colors.Add(colorEntry);
            }
            colorEntry.Color = MiscUtils.ColorFromString(XmlHelperR.ReadAttribute(DiagramConst.RGB, ShareConst.ColorRGB));
        }

        public void LoadFaceNames() { }

        public void LoadFaceName()
        {
            Font font = new Font(m_diagram.Fonts.Node);
            new FontMapperVsdx(font, m_vsdxXmlHelperR).Load();
            if (m_diagram.Fonts.GetFontByName(font.Name) == null)
            {
                font.ID = m_diagram.Fonts.Add(font) + 1;
            }
        }

        public void LoadStyleSheets()
        {
            new StyleSheetsMapperVsdx(m_diagram, m_diagram.StyleSheets, m_vsdxXmlHelperR).Load();
        }

        public void LoadDocumentSheet()
        {
            new DocumentSheetMapperVsdx(m_diagram, m_vsdxXmlHelperR).Load();
        }
        public void LoadHeaderFooter()
        {
            new HeaderFooterMapperVsdx(m_diagram.HeaderFooter, m_vsdxXmlHelperR).Load();
        }
        public void LoadEventList()
        {
        }

        public void LoadEventItem()
        {
            EventItem eventItem = new EventItem(m_diagram.EventItems.Node);
            new EventItemMapperVsdx(eventItem, m_vsdxXmlHelperR).Load();
            m_diagram.EventItems.Add(eventItem);
        }
    }
}
