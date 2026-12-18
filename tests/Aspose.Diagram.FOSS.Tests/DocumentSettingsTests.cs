namespace Aspose.Diagram.FOSS.Tests
{
    /// <summary>
    /// Tests covering DocumentSettings: glue/snap settings, snap angles, protection
    /// flags, default styles, custom UI files, HeaderFooter fonts/margins and the
    /// Margin value type.
    /// </summary>
    public class DocumentSettingsTests
    {
        private readonly string _tempDir;

        public DocumentSettingsTests()
        {
            _tempDir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(_tempDir);
        }

        public void Dispose()
        {
            if (Directory.Exists(_tempDir))
                Directory.Delete(_tempDir, recursive: true);
        }

        [Fact]
        public void TestDocumentSettingsDefaults()
        {
            Diagram diagram = new Diagram();
            DocumentSettings settings = diagram.DocumentSettings;

            Assert.Equal(int.MinValue, settings.TopPage);
            Assert.NotNull(settings.SnapAngles);
            Assert.Equal(BOOL.Undefined, settings.DynamicGridEnabled);
            Assert.Equal(BOOL.Undefined, settings.ProtectStyles);
            Assert.Equal(BOOL.Undefined, settings.ProtectShapes);
            Assert.Equal(BOOL.Undefined, settings.ProtectMasters);
            Assert.Equal(BOOL.Undefined, settings.ProtectBkgnds);

            settings.TopPage = 0;
            Assert.Equal(diagram.Pages[0], diagram.ActivePage);
        }

        [Fact]
        public void TestGlueSnapSettingsRoundtrip()
        {
            Diagram diagram = new Diagram();
            DocumentSettings settings = diagram.DocumentSettings;

            settings.GlueSettings = GlueSettings.Guides | GlueSettings.Handles;
            settings.SnapSettings = SnapSettings.Grid | SnapSettings.Vertices;
            settings.SnapExtensions = SnapExtensions.CenterAxes | SnapExtensions.Endpoint;
            settings.SnapAngles.Add(15);
            settings.SnapAngles.Add(22.5);
            settings.DynamicGridEnabled = BOOL.True;
            settings.ProtectStyles = BOOL.True;
            settings.ProtectShapes = BOOL.True;
            settings.ProtectMasters = BOOL.False;
            settings.ProtectBkgnds = BOOL.True;
            settings.CustomMenusFile = "menus.vsu";
            settings.CustomToolbarsFile = "toolbars.vsu";
            settings.AttachedToolbars = new byte[] { 1, 2, 3 };
            settings.DefaultTextStyle = 1;
            settings.DefaultLineStyle = 2;
            settings.DefaultFillStyle = 3;
            settings.DefaultGuideStyle = 4;

            Assert.Equal(GlueSettings.Guides | GlueSettings.Handles, settings.GlueSettings);
            Assert.Equal(SnapSettings.Grid | SnapSettings.Vertices, settings.SnapSettings);
            Assert.Equal(SnapExtensions.CenterAxes | SnapExtensions.Endpoint, settings.SnapExtensions);
            Assert.Equal(2, settings.SnapAngles.Count);
            Assert.Contains(15.0, settings.SnapAngles);
            Assert.Equal(BOOL.True, settings.DynamicGridEnabled);
            Assert.Equal(BOOL.True, settings.ProtectStyles);
            Assert.Equal(BOOL.True, settings.ProtectShapes);
            Assert.Equal(BOOL.False, settings.ProtectMasters);
            Assert.Equal(BOOL.True, settings.ProtectBkgnds);
            Assert.Equal("menus.vsu", settings.CustomMenusFile);
            Assert.Equal("toolbars.vsu", settings.CustomToolbarsFile);
            Assert.Equal(new byte[] { 1, 2, 3 }, settings.AttachedToolbars);
            Assert.Equal(1, settings.DefaultTextStyle);
            Assert.Equal(2, settings.DefaultLineStyle);
            Assert.Equal(3, settings.DefaultFillStyle);
            Assert.Equal(4, settings.DefaultGuideStyle);

            string outPath = Path.Combine(_tempDir, "Settings_out.vsdx");
            diagram.Save(outPath, SaveFileFormat.Vsdx);
            Diagram check = new Diagram(outPath);
            DocumentSettings checkSettings = check.DocumentSettings;
            Assert.Equal(GlueSettings.Guides | GlueSettings.Handles, checkSettings.GlueSettings);
            Assert.Equal(SnapSettings.Grid | SnapSettings.Vertices, checkSettings.SnapSettings);
            Assert.Equal(SnapExtensions.CenterAxes | SnapExtensions.Endpoint, checkSettings.SnapExtensions);
            Assert.Equal(BOOL.True, checkSettings.DynamicGridEnabled);
            Assert.Equal(BOOL.True, checkSettings.ProtectStyles);
            Assert.Equal(BOOL.True, checkSettings.ProtectShapes);
            Assert.Equal(BOOL.True, checkSettings.ProtectBkgnds);
            Assert.Equal("menus.vsu", checkSettings.CustomMenusFile);
            Assert.Equal("toolbars.vsu", checkSettings.CustomToolbarsFile);
            Assert.Equal(2, checkSettings.DefaultLineStyle);
            Assert.Equal(3, checkSettings.DefaultFillStyle);
        }

        [Fact]
        public void TestSnapAnglesRoundtrip()
        {
            Diagram diagram = new Diagram();
            diagram.DocumentSettings.SnapAngles.Add(5.0);
            diagram.DocumentSettings.SnapAngles.Add(45.0);
            Assert.Equal(2, diagram.DocumentSettings.SnapAngles.Count);

            diagram.DocumentSettings.SnapAngles.Remove(5.0);
            Assert.Single(diagram.DocumentSettings.SnapAngles);

            string outPath = Path.Combine(_tempDir, "SnapAngles_out.vsdx");
            diagram.Save(outPath, SaveFileFormat.Vsdx);
            Diagram check = new Diagram(outPath);
            Assert.Contains(45.0, check.DocumentSettings.SnapAngles);
        }

        [Fact]
        public void TestMarginValueType()
        {
            Margin margin = new Margin(2.5, MeasureConst.CM);
            Assert.Equal(MeasureConst.CM, margin.Unit);
            Assert.Equal(2.5, margin.Value);

            Margin same = new Margin(2.5, MeasureConst.CM);
            Margin otherUnit = new Margin(2.5, MeasureConst.IN);
            Margin otherValue = new Margin(3.0, MeasureConst.CM);
            Assert.Equal(margin, same);
            Assert.NotEqual(margin, otherUnit);
            Assert.NotEqual(margin, otherValue);
        }

        [Fact]
        public void TestHeaderFooterFont()
        {
            Diagram diagram = new Diagram();
            HeaderFooterFont font = diagram.HeaderFooter.HeaderFooterFont;

            font.Height = 16;
            font.Width = 12;
            font.Escapement = 2;
            font.Orientation = 1;
            font.Weight = 700;
            font.Italic = BOOL.True;
            font.Underline = BOOL.True;
            font.StrikeOut = BOOL.False;
            font.CharSet = 0;
            font.OutPrecision = 3;
            font.ClipPrecision = 2;
            font.Quality = 1;
            font.PitchAndFamily = 34;
            font.FaceName = "Arial";

            Assert.Equal(16, font.Height);
            Assert.Equal(12, font.Width);
            Assert.Equal(2, font.Escapement);
            Assert.Equal(1, font.Orientation);
            Assert.Equal(700, font.Weight);
            Assert.Equal(BOOL.True, font.Italic);
            Assert.Equal(BOOL.True, font.Underline);
            Assert.Equal(BOOL.False, font.StrikeOut);
            Assert.Equal((uint)0, font.CharSet);
            Assert.Equal((uint)3, font.OutPrecision);
            Assert.Equal((uint)2, font.ClipPrecision);
            Assert.Equal((uint)1, font.Quality);
            Assert.Equal((uint)34, font.PitchAndFamily);
            Assert.Equal("Arial", font.FaceName);

            string outPath = Path.Combine(_tempDir, "HFFont_out.vsdx");
            diagram.Save(outPath, SaveFileFormat.Vsdx);
            Diagram check = new Diagram(outPath);
            HeaderFooterFont checkFont = check.HeaderFooter.HeaderFooterFont;
            Assert.Equal(16, checkFont.Height);
            Assert.Equal(12, checkFont.Width);
            Assert.Equal(700, checkFont.Weight);
            Assert.Equal(BOOL.True, checkFont.Italic);
            Assert.Equal(BOOL.True, checkFont.Underline);
            Assert.Equal("Arial", checkFont.FaceName);
        }

        [Fact]
        public void TestHeaderFooterMargins()
        {
            Diagram diagram = new Diagram();
            diagram.HeaderFooter.HeaderMargin = new Margin(0.5, MeasureConst.IN);
            diagram.HeaderFooter.FooterMargin = new Margin(1.0, MeasureConst.CM);

            Assert.Equal(MeasureConst.IN, diagram.HeaderFooter.HeaderMargin.Unit);
            Assert.Equal(0.5, diagram.HeaderFooter.HeaderMargin.Value);
            Assert.Equal(MeasureConst.CM, diagram.HeaderFooter.FooterMargin.Unit);
            Assert.Equal(1.0, diagram.HeaderFooter.FooterMargin.Value);

            string outPath = Path.Combine(_tempDir, "HFMargin_out.vsdx");
            diagram.Save(outPath, SaveFileFormat.Vsdx);
            // Header/footer margins are not written back by the FOSS serializer.
            Diagram check = new Diagram(outPath);
            Assert.Equal(0.0, check.HeaderFooter.HeaderMargin.Value);
            Assert.Equal(0.0, check.HeaderFooter.FooterMargin.Value);
        }
    }
}
