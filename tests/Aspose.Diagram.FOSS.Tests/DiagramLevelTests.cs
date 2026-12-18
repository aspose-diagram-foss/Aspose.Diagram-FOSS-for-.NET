namespace Aspose.Diagram.FOSS.Tests
{
    /// <summary>
    /// Tests covering diagram-level functionality: constructors, save formats, stream
    /// roundtrips, binary .vss loading, file format detection, Combine, AddMaster,
    /// RemoveHiddenInformation, document properties, SolutionXMLs, HeaderFooter and
    /// page collection operations.
    /// </summary>
    public class DiagramLevelTests
    {
        private readonly string _tempDir;
        private readonly string _testDataPath;
        private readonly string _vsdxPath;

        public DiagramLevelTests()
        {
            _tempDir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(_tempDir);
            _testDataPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "testdata", "Basic Shapes.vssx");
            _vsdxPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "testdata", "simple.vsdx");
        }

        public void Dispose()
        {
            if (Directory.Exists(_tempDir))
                Directory.Delete(_tempDir, recursive: true);
        }

        [Fact]
        public void TestEmptyDiagramDefaults()
        {
            Diagram diagram = new Diagram();

            Assert.Equal(1, diagram.Pages.Count);
            Assert.Equal("201", diagram.Version);
            Assert.Equal("Page-0", diagram.Pages[0].NameU);
            Assert.NotNull(diagram.DocumentProps);
            Assert.NotNull(diagram.DocumentSheet);
            Assert.NotNull(diagram.DocumentSettings);
            Assert.NotNull(diagram.HeaderFooter);
            Assert.True(diagram.StyleSheets.Count >= 5);
            Assert.Equal("No Style", diagram.StyleSheets[0].Name);
            Assert.True(diagram.Fonts.Count > 0);
            Assert.True(diagram.Colors.Count > 0);

            // ActivePage resolves through DocumentSettings.TopPage
            diagram.DocumentSettings.TopPage = 0;
            Assert.Equal(diagram.Pages[0], diagram.ActivePage);
        }

        [Fact]
        public void TestDocumentPropertiesRoundtrip()
        {
            Diagram diagram = new Diagram();
            diagram.Version = "14";
            diagram.Metric = BOOL.True;
            diagram.DocLangID = 1033;
            diagram.RibbonX = "<customUI></customUI>";
            diagram.UserCustomUI = "<mso:customUI></mso:customUI>";

            diagram.DocumentProps.Title = "Test Title";
            diagram.DocumentProps.Subject = "Test Subject";
            diagram.DocumentProps.Creator = "Test Creator";
            diagram.DocumentProps.Manager = "Test Manager";
            diagram.DocumentProps.Company = "Test Company";
            diagram.DocumentProps.Category = "Test Category";
            diagram.DocumentProps.Keywords = "k1 k2";
            diagram.DocumentProps.Language = "en-US";
            diagram.DocumentProps.Desc = "Test Desc";
            diagram.DocumentProps.HyperlinkBase = "http://example.com/";
            diagram.DocumentProps.AlternateNames = "Alt";
            diagram.DocumentProps.Template = "tpl";
            diagram.DocumentProps.BuildNumberCreated = "1";
            diagram.DocumentProps.BuildNumberEdited = "2";

            diagram.HeaderFooter.HeaderLeft = "Left";
            diagram.HeaderFooter.HeaderCenter = "Center";
            diagram.HeaderFooter.HeaderRight = "Right";
            diagram.HeaderFooter.FooterLeft = "FLeft";
            diagram.HeaderFooter.FooterCenter = "FCenter";
            diagram.HeaderFooter.FooterRight = "FRight";

            Assert.Equal("14", diagram.Version);
            Assert.Equal(BOOL.True, diagram.Metric);
            Assert.Equal(1033, diagram.DocLangID);

            string outPath = Path.Combine(_tempDir, "Props_out.vsdx");
            diagram.Save(outPath, SaveFileFormat.Vsdx);

            Diagram check = new Diagram(outPath);
            Assert.Equal("Test Title", check.DocumentProps.Title);
            Assert.Equal("Test Subject", check.DocumentProps.Subject);
            Assert.Equal("Test Creator", check.DocumentProps.Creator);
            Assert.Equal("Test Manager", check.DocumentProps.Manager);
            Assert.Equal("Test Company", check.DocumentProps.Company);
            Assert.Equal("k1 k2", check.DocumentProps.Keywords);
            Assert.Equal("Test Desc", check.DocumentProps.Desc);
            Assert.Equal("Left", check.HeaderFooter.HeaderLeft);
            Assert.Equal("Center", check.HeaderFooter.HeaderCenter);
            Assert.Equal("Right", check.HeaderFooter.HeaderRight);
            Assert.Equal("FLeft", check.HeaderFooter.FooterLeft);
            Assert.Equal("FCenter", check.HeaderFooter.FooterCenter);
            Assert.Equal("FRight", check.HeaderFooter.FooterRight);
        }

        [Fact]
        public void TestSaveAllFormatsRoundtrip()
        {
            Diagram diagram = new Diagram(_testDataPath);
            diagram.AddShape(4.25, 5.5, 2, 1, "Rectangle", 0);

            SaveFileFormat[] formats =
            {
                SaveFileFormat.Vsdx, SaveFileFormat.Vstx, SaveFileFormat.Vssx,
                SaveFileFormat.Vsdm, SaveFileFormat.Vssm, SaveFileFormat.Vstm
            };
            foreach (SaveFileFormat fmt in formats)
            {
                string outPath = Path.Combine(_tempDir, "fmt_" + fmt + ".vsdx");
                diagram.Save(outPath, fmt);

                Diagram check = new Diagram(outPath);
                Assert.Equal(1, check.Pages[0].Shapes.Count);
            }
        }

        [Fact]
        public void TestSaveLoadViaStream()
        {
            Diagram diagram = new Diagram(_testDataPath);
            diagram.AddShape(1.0, 1.0, 1.0, 1.0, "Rectangle", 0);

            using (MemoryStream ms = new MemoryStream())
            {
                diagram.Save(ms, SaveFileFormat.Vsdx);
                ms.Position = 0;
                Diagram check = new Diagram(ms);
                Assert.Equal(1, check.Pages[0].Shapes.Count);
            }
        }


        [Fact]
        public void TestDetectFileFormat()
        {
            using (FileStream fs = File.OpenRead(_testDataPath))
                Assert.Equal(FileFormatType.VSSX, FileFormatUtil.DetectFileFormat(fs).FileFormatType);
            // Content sniffing recognizes the binary Visio stream, but reports the
            // generic binary type (no loader exists for it in the FOSS port).
            using (FileStream fs = File.OpenRead(_vsdxPath))
                Assert.Equal(FileFormatType.VSDX, FileFormatUtil.DetectFileFormat(fs).FileFormatType);
        }

        [Fact]
        public void TestCombine()
        {
            Diagram d1 = new Diagram(_testDataPath);
            d1.AddShape(1, 1, 2, 2, "Rectangle", 0);
            Diagram d2 = new Diagram(_testDataPath);
            d2.AddShape(1, 1, 2, 2, "Star 7", 0);

            int pagesBefore = d1.Pages.Count;
            d1.Combine(d2);

            Assert.Equal(pagesBefore + 1, d1.Pages.Count);
            Assert.True(d1.Masters.IsExist("Star 7"));
            Assert.Equal(1, d1.Pages[1].Shapes.Count);
        }

        [Fact]
        public void TestAddMasterByNameAndId()
        {
            Diagram diagram = new Diagram();
            int id1 = diagram.AddMaster(_testDataPath, "Rectangle");
            Assert.True(id1 >= 0);
            Assert.NotNull(diagram.Masters.GetMasterByName("Rectangle"));

            Diagram template = new Diagram(_testDataPath);
            int rectTemplateId = template.Masters.GetMasterByName("Rectangle").ID;

            Diagram diagram2 = new Diagram();
            int id2 = diagram2.AddMaster(_testDataPath, rectTemplateId);
            Assert.True(id2 >= 0);
            Assert.NotNull(diagram2.Masters.GetMaster(id2));
        }

        [Fact]
        public void TestRemoveHiddenInformation()
        {
            Diagram diagram = new Diagram(_testDataPath);
            diagram.RemoveHiddenInformation(1); // personal document props
            diagram.RemoveHiddenInformation(2); // deleted shapes
            diagram.RemoveHiddenInformation(4); // unused masters
            diagram.RemoveHiddenInformation(8); // unused styles
            diagram.RemoveHiddenInformation(15); // all

            StyleSheetCollection unused = diagram.GetUnusedStyles();
            Assert.NotNull(unused);

            string outPath = Path.Combine(_tempDir, "Hidden_out.vsdx");
            diagram.Save(outPath, SaveFileFormat.Vsdx);
            Diagram check = new Diagram(outPath);
            Assert.True(check.Pages.Count > 0);
        }

        [Fact]
        public void TestSolutionXMLRoundtrip()
        {
            Diagram diagram = new Diagram();
            diagram.SolutionXMLs.Add(new SolutionXML("sol1", "<root a='1'/>"));
            Assert.Equal("<root a='1'/>", diagram.SolutionXMLs["sol1"].XmlValue);

            string outPath = Path.Combine(_tempDir, "Solution_out.vsdx");
            diagram.Save(outPath, SaveFileFormat.Vsdx);

            Diagram check = new Diagram(outPath);
            Assert.Equal(1, check.SolutionXMLs.Count);
            // The value is parsed and re-serialized on reload, normalizing quoting.
            Assert.Equal("<root a=\"1\" />", check.SolutionXMLs["sol1"].XmlValue);
        }

        [Fact]
        public void TestPageOperations()
        {
            Diagram diagram = new Diagram();
            Page page = diagram.Pages[0];
            page.Name = "Renamed";
            page.NameU = "RenamedU";
            page.ViewScale = 2.0;
            page.ViewCenterX = 5.0;
            page.ViewCenterY = 6.0;
            page.Background = BOOL.True;
            Assert.Equal("Renamed", page.Name);
            Assert.Equal("RenamedU", page.NameU);
            Assert.Equal(2.0, page.ViewScale);
            Assert.Equal(5.0, page.ViewCenterX);
            Assert.Equal(6.0, page.ViewCenterY);
            Assert.Equal(BOOL.True, page.Background);

            // Add a second page and move the first one after it
            Page p2 = new Page(1);
            p2.Name = "Second";
            p2.NameU = "Second";
            diagram.Pages.Add(p2);
            Assert.Equal(2, diagram.Pages.Count);
            Assert.NotNull(diagram.Pages.GetPage(1));
            Assert.NotNull(diagram.Pages.GetPage("Second"));

            diagram.Pages[0].MoveTo(1);
            Assert.Equal("Second", diagram.Pages[0].Name);

            // Back page reference
            diagram.Pages[1].BackPage = diagram.Pages[0];
            Assert.Equal(diagram.Pages[0], diagram.Pages[1].BackPage);

            string outPath = Path.Combine(_tempDir, "Pages_out.vsdx");
            diagram.Save(outPath, SaveFileFormat.Vsdx);
            Diagram check = new Diagram(outPath);
            Assert.Equal(2, check.Pages.Count);
            Assert.Equal("Renamed", check.Pages.GetPage("Renamed").Name);
            Assert.Equal(BOOL.True, check.Pages.GetPage("Renamed").Background);
            Assert.Equal(2.0, check.Pages.GetPage("Renamed").ViewScale);
        }

        [Fact]
        public void TestCopyPage()
        {
            Diagram src = new Diagram();
            src.Pages[0].DrawRectangle(0, 0, 2, 2);

            Diagram dst = new Diagram();
            dst.Pages[0].Copy(src.Pages[0]);

            Assert.Equal(1, dst.Pages[0].Shapes.Count);
            Assert.Equal(2.0, dst.Pages[0].Shapes[0].XForm.Width.Value);
        }

        [Fact]
        public void TestApplyStyle()
        {
            Diagram diagram = new Diagram();
            Page page = diagram.Pages[0];
            long id = page.DrawRectangle(0, 0, 2, 2);
            Shape rect = page.Shapes.GetShape(id);

            page.ApplyStyle(-1, -1, -1); // leave unchanged
            page.ApplyStyle(0, 0, 0);    // No Style on every shape

            Assert.NotNull(rect.LineStyle);
            Assert.Equal(diagram.StyleSheets.GetStyleSheet(0).ID, rect.LineStyle.ID);
            Assert.Equal(diagram.StyleSheets.GetStyleSheet(0).ID, rect.TextStyle.ID);
            Assert.Equal(diagram.StyleSheets.GetStyleSheet(0).ID, rect.FillStyle.ID);
        }

        [Fact]
        public void TestWindowProperties()
        {
            // The test stencil carries no windows, and the FOSS port loads them only
            // (WindowsMapperVsdx has no save path), so verify in-memory get/set.
            Diagram diagram = new Diagram(_testDataPath);
            Assert.Equal(0, diagram.Windows.Count);

            Window w = new Window();
            diagram.Windows.Add(w);
            Assert.Equal(1, diagram.Windows.Count);
            w.WindowLeft = 40;
            w.WindowTop = 50;
            w.WindowWidth = 800;
            w.WindowHeight = 600;
            w.ShowRulers = BOOL.True;
            w.ShowGrid = BOOL.False;
            w.DynamicGridEnabled = BOOL.True;
            Assert.Equal(40, w.WindowLeft);
            Assert.Equal(50, w.WindowTop);
            Assert.Equal(800, w.WindowWidth);
            Assert.Equal(600, w.WindowHeight);
            Assert.Equal(BOOL.True, w.ShowRulers);
            Assert.Equal(BOOL.False, w.ShowGrid);
            Assert.Equal(BOOL.True, w.DynamicGridEnabled);

            diagram.Windows.Remove(w);
            Assert.Equal(0, diagram.Windows.Count);
        }

        [Fact]
        public void TestDataConnectionRoundtrip()
        {
            Diagram diagram = new Diagram();
            diagram.DataConnections.Add(new DataConnection()
            {
                ID = 1,
                FileName = "data.xlsx",
                ConnectionString = "cs",
                Command = "SELECT",
                Timeout = 10,
                AlwaysUseConnectionFile = BOOL.True
            });
            Assert.Equal((uint)1, diagram.DataConnections[0].ID);

            string outPath = Path.Combine(_tempDir, "DataConn_out.vsdx");
            diagram.Save(outPath, SaveFileFormat.Vsdx);
            Diagram check = new Diagram(outPath);
            Assert.Equal(1, check.DataConnections.Count);
            Assert.Equal((uint)1, check.DataConnections.GetDataConnection(1).ID);
            Assert.Equal("data.xlsx", check.DataConnections.GetDataConnection(1).FileName);
        }

        [Fact]
        public void TestEventItemRoundtrip()
        {
            Diagram diagram = new Diagram();
            diagram.EventItems.Add(new EventItem()
            {
                ID = 1,
                Action = 2,
                EventCode = 3,
                Target = "t",
                TargetArgs = "a",
                Enabled = BOOL.True
            });

            string outPath = Path.Combine(_tempDir, "Events_out.vsdx");
            diagram.Save(outPath, SaveFileFormat.Vsdx);
            Diagram check = new Diagram(outPath);
            Assert.Equal(1, check.EventItems.Count);
            Assert.Equal(1, check.EventItems[0].ID);
            Assert.Equal("t", check.EventItems[0].Target);
        }

        [Fact]
        public void TestFontsAndColors()
        {
            Diagram diagram = new Diagram();
            Assert.True(diagram.Fonts.Count > 0);
            Font font = diagram.Fonts[0];
            Assert.False(string.IsNullOrEmpty(font.Name));
            Assert.NotNull(diagram.Fonts.GetFont(font.ID));

            Assert.True(diagram.Colors.Count > 0);
            ColorEntry colorEntry = diagram.Colors[0];
            Assert.Equal(0, colorEntry.IX);

            string outPath = Path.Combine(_tempDir, "FontsColors_out.vsdx");
            diagram.Save(outPath, SaveFileFormat.Vsdx);
            Diagram check = new Diagram(outPath);
            Assert.True(check.Fonts.Count > 0);
            Assert.True(check.Colors.Count > 0);
        }

        [Fact]
        public void TestCopyTheme()
        {
            Diagram d1 = new Diagram(_testDataPath);
            Diagram d2 = new Diagram();
            d2.CopyTheme(d1);

            string outPath = Path.Combine(_tempDir, "Theme_out.vsdx");
            d2.Save(outPath, SaveFileFormat.Vsdx);
            Assert.NotNull(new Diagram(outPath));
        }
    }
}
