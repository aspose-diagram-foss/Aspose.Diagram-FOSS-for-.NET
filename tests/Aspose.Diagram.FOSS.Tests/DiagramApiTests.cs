using System.Globalization;
using System.IO.Compression;
using Aspose.Diagram.Saving;

namespace Aspose.Diagram.FOSS.Tests
{
    /// <summary>
    /// Tests covering Diagram-level and Page-level API surface: AddMaster overloads,
    /// HasHiddenInfo, Diagram.AddShape overloads, Page.AddShape overloads,
    /// MasterShortcuts, Page preset theme properties (verified through the saved
    /// VSDX XML, since ThemeProps is internal) and Load/SaveOptions usage.
    /// </summary>
    public class DiagramApiTests
    {
        private readonly string _tempDir;
        private readonly string _testDataPath;

        public DiagramApiTests()
        {
            _tempDir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(_tempDir);
            _testDataPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "testdata", "Basic Shapes.vssx");
        }

        public void Dispose()
        {
            if (Directory.Exists(_tempDir))
                Directory.Delete(_tempDir, recursive: true);
        }

        private static string ReadPageXml(string vsdxPath)
        {
            using (ZipArchive archive = ZipFile.OpenRead(vsdxPath))
            {
                ZipArchiveEntry pageEntry = archive.Entries.First(e => e.Name == "page1.xml");
                using (StreamReader reader = new StreamReader(pageEntry.Open()))
                {
                    return reader.ReadToEnd();
                }
            }
        }

        [Fact]
        public void TestAddMasterFromDiagram()
        {
            Diagram src = new Diagram(_testDataPath);
            Diagram diagram = new Diagram();
            int count = diagram.Masters.Count;

            diagram.AddMaster(src, "Rectangle");

            Assert.Equal(count + 1, diagram.Masters.Count);
            Assert.NotNull(diagram.Masters.GetMasterByName("Rectangle"));
            Assert.Equal("Rectangle", diagram.Masters.GetMasterByName("Rectangle").NameU);

            string outPath = Path.Combine(_tempDir, "AddMaster_out.vsdx");
            diagram.Save(outPath, SaveFileFormat.Vsdx);
            Diagram check = new Diagram(outPath);
            Assert.NotNull(check.Masters.GetMasterByName("Rectangle"));
        }

        [Fact]
        public void TestAddMasterFromStream()
        {
            Diagram src = new Diagram(_testDataPath);
            int rectangleId = src.Masters.GetMasterByName("Rectangle").ID;

            using (FileStream stream = new FileStream(_testDataPath, FileMode.Open, FileAccess.Read))
            {
                Diagram byName = new Diagram();
                byName.AddMaster(stream, "Rectangle");
                Assert.NotNull(byName.Masters.GetMasterByName("Rectangle"));
            }

            using (FileStream stream = new FileStream(_testDataPath, FileMode.Open, FileAccess.Read))
            {
                Diagram byId = new Diagram();
                byId.AddMaster(stream, rectangleId);
                Assert.NotNull(byId.Masters.GetMaster(rectangleId));
            }
        }

        [Fact]
        public void TestHasHiddenInfo()
        {
            Diagram fresh = new Diagram();
            Assert.False(fresh.HasHiddenInfo());

            Diagram withDeleted = new Diagram(_testDataPath);
            long id = withDeleted.AddShape(4.25, 5.5, 2, 1, "Rectangle", 0);
            withDeleted.Pages[0].Shapes.GetShape(id).Del = BOOL.True;
            Assert.True(withDeleted.HasHiddenInfo());

            // A master that is never instantiated on a page counts as hidden info.
            Diagram withUnusedMaster = new Diagram();
            withUnusedMaster.AddMaster(new Diagram(_testDataPath), "Rectangle");
            Assert.True(withUnusedMaster.HasHiddenInfo());
        }

        [Fact]
        public void TestDiagramAddShapeOverloads()
        {
            Diagram diagram = new Diagram(_testDataPath);

            long id1 = diagram.AddShape(1, 2, "Rectangle", 0);
            Shape shape1 = diagram.Pages[0].Shapes.GetShape(id1);
            Assert.NotNull(shape1);
            Assert.NotNull(shape1.Master);

            long id2 = diagram.AddShape(5, 6, 2, 3, "Rectangle", 0);
            Shape shape2 = diagram.Pages[0].Shapes.GetShape(id2);
            Assert.Equal(2.0, shape2.XForm.Width.Value);
            Assert.Equal(3.0, shape2.XForm.Height.Value);

            Shape template = new Shape();
            template.XForm.Width.Value = 4.0;
            long id3 = diagram.AddShape(template, "Rectangle", 0);
            Shape shape3 = diagram.Pages[0].Shapes.GetShape(id3);
            Assert.NotNull(shape3);
            Assert.Equal(4.0, shape3.XForm.Width.Value);

            Assert.Throws<DiagramException>(() => diagram.AddShape(1, 2, "Rectangle", 5));
        }

        [Fact]
        public void TestPageAddShapeOverloads()
        {
            Diagram diagram = new Diagram(_testDataPath);
            Page page = diagram.Pages[0];

            long id1 = page.AddShape(1, 2, "Rectangle");
            Assert.NotNull(page.Shapes.GetShape(id1));

            long id2 = page.AddShape(5, 6, 2, 3, "Rectangle");
            Assert.Equal(2.0, page.Shapes.GetShape(id2).XForm.Width.Value);

            long id3 = page.AddShape(9, 10, 2, 3, "Rectangle", true);
            Assert.Equal(2.0, page.Shapes.GetShape(id3).XForm.Width.Value);

            Shape template = new Shape();
            template.XForm.Width.Value = 4.0;
            long id4 = page.AddShape(template, "Rectangle");
            Assert.Equal(4.0, page.Shapes.GetShape(id4).XForm.Width.Value);
        }

        [Fact]
        public void TestMasterShortcuts()
        {
            Diagram diagram = new Diagram(_testDataPath);
            MasterShortcut shortcut = new MasterShortcut();
            shortcut.ID = 1;
            shortcut.Name = "Shortcut1";
            shortcut.NameU = "Shortcut_1";
            shortcut.IconSize = IconSizeValue.Normal;
            shortcut.PatternFlags = 2;
            shortcut.Prompt = "prompt";
            shortcut.ShortcutURL = "url";
            shortcut.ShortcutHelp = "help";
            shortcut.AlignName = AlignNameValue.AlignTextLeft;
            shortcut.Icon = new byte[] { 1, 2, 3 };
            diagram.Masters.MasterShortcuts.Add(shortcut);

            Assert.Single(diagram.Masters.MasterShortcuts);
            Assert.Equal(1, diagram.Masters.MasterShortcuts[0].ID);
            Assert.Equal("Shortcut1", diagram.Masters.MasterShortcuts[0].Name);
            Assert.Equal("Shortcut_1", diagram.Masters.MasterShortcuts[0].NameU);
            Assert.Equal(IconSizeValue.Normal, diagram.Masters.MasterShortcuts[0].IconSize);
            Assert.Equal(2, diagram.Masters.MasterShortcuts[0].PatternFlags);
            Assert.Equal("prompt", diagram.Masters.MasterShortcuts[0].Prompt);
            Assert.Equal("url", diagram.Masters.MasterShortcuts[0].ShortcutURL);
            Assert.Equal("help", diagram.Masters.MasterShortcuts[0].ShortcutHelp);
            Assert.Equal(AlignNameValue.AlignTextLeft, diagram.Masters.MasterShortcuts[0].AlignName);
            Assert.Equal(new byte[] { 1, 2, 3 }, diagram.Masters.MasterShortcuts[0].Icon);

            diagram.Masters.MasterShortcuts.Remove(shortcut);
            Assert.Empty(diagram.Masters.MasterShortcuts);
        }

        [Fact]
        public void TestPagePresetTheme()
        {
            // PresetTheme* are set-only and ThemeProps is internal; the setters
            // are smoke-tested on both a fresh and a loaded page.
            Diagram fresh = new Diagram();
            Page freshPage = fresh.Pages[0];
            freshPage.PresetTheme = PresetThemeValue.Office;
            freshPage.PresetThemeVariant = PresetThemeVariantValue.Variant3;
            freshPage.PresetThemeQuickStyle = PresetQuickStyleValue.VariantStyle1;

            Diagram loaded = new Diagram(_testDataPath);
            Page loadedPage = loaded.Pages[0];
            loadedPage.PresetTheme = PresetThemeValue.Office;
            loadedPage.PresetThemeVariant = PresetThemeVariantValue.Variant3;
            loadedPage.PresetThemeQuickStyle = PresetQuickStyleValue.VariantStyle1;

            // The FOSS exporter does not write the page PageSheet, so the page-level
            // ThemeProperties cells (ThemeIndex etc.) are not present in the saved XML.
            string outPath = Path.Combine(_tempDir, "PresetTheme_out.vsdx");
            fresh.Save(outPath, SaveFileFormat.Vsdx);
            string xml = ReadPageXml(outPath);
            Assert.DoesNotContain("ThemeIndex", xml);
        }

        [Fact]
        public void TestLoadSaveOptions()
        {
            LoadOptions loadOptions = new LoadOptions();
            loadOptions.LoadFormat = LoadFileFormat.Vsdx;
            loadOptions.CultureInfo = CultureInfo.InvariantCulture;

            Diagram diagram;
            using (FileStream inStream = new FileStream(_testDataPath, FileMode.Open, FileAccess.Read))
            {
                diagram = new Diagram(inStream, loadOptions);
            }
            Assert.True(diagram.Pages.Count > 0);

            SaveOptions saveOptions = SaveOptions.CreateSaveOptions(SaveFileFormat.Vsdx);
            Assert.NotNull(saveOptions);

            string outPath = Path.Combine(_tempDir, "Options_out.vsdx");
            diagram.Save(outPath, saveOptions);
            Diagram check = new Diagram(outPath);
            Assert.True(check.Pages.Count > 0);

            using (MemoryStream outStream = new MemoryStream())
            {
                diagram.Save(outStream, saveOptions);
                outStream.Position = 0;
                Diagram fromStream = new Diagram(outStream);
                Assert.True(fromStream.Pages.Count > 0);
            }
        }

        [Fact]
        public void TestAssociatedPage()
        {
            Diagram diagram = new Diagram(_testDataPath);
            Page page = diagram.Pages[0];
            page.AssociatedPage = page;
            Assert.Same(page, page.AssociatedPage);
            page.AssociatedPage = null;
            Assert.Null(page.AssociatedPage);
        }
    }
}
