namespace Aspose.Diagram.FOSS.Tests
{
    /// <summary>
    /// Tests covering the shape creation pipeline: master-to-instance scaling of
    /// formulas, inherited F values and the save/reload roundtrip.
    /// </summary>
    public class ShapeGeometryTests
    {
        private readonly string _tempDir;
        private readonly string _testDataPath;

        public ShapeGeometryTests()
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

        private Diagram CreateDiagramWithShapes()
        {
            Diagram diagram = new Diagram(_testDataPath);

            // Add a new rectangle shape
            long shapeId = diagram.AddShape(4.25, 5.5, 2, 1, @"Rectangle", 0);
            Shape rect = diagram.Pages[0].Shapes.GetShape(shapeId);
            rect.Text.Value.Add(new Txt(@"Rectangle text."));

            // Add a new star shape
            shapeId = diagram.AddShape(2.0, 5.5, 2, 2, @"Star 7", 0);
            Shape star = diagram.Pages[0].Shapes.GetShape(shapeId);
            star.Text.Value.Add(new Txt(@"Star text."));

            // Add a new hexagon shape
            shapeId = diagram.AddShape(7.0, 5.5, 2, 2, @"Hexagon", 0);
            Shape hex = diagram.Pages[0].Shapes.GetShape(shapeId);
            hex.Text.Value.Add(new Txt(@"Hexagon text."));

            return diagram;
        }

        [Fact]
        public void TestAddShapeScaledGeometry()
        {
            Diagram diagram = CreateDiagramWithShapes();
            // Rectangle is the first added shape
            Shape shape = diagram.Pages[0].Shapes.GetShape(1);

            Assert.Equal(2.0, shape.XForm.Width.Value);
            Assert.Equal(1.0, shape.XForm.Height.Value);
            // LocPinX = Width*0.5 is evaluated with the shape's own width, not the master's
            Assert.Equal(1.0, shape.XForm.LocPinX.Value);
            Assert.Equal(0.5, shape.XForm.LocPinY.Value);

            // Geometry is recreated with scaled coordinates (MoveTo + 4 LineTo)
            Assert.Equal(5, shape.Geoms[0].CoordinateCol.Count);
            LineTo firstLineTo = (LineTo)shape.Geoms[0].CoordinateCol[1];
            Assert.Equal(2.0, firstLineTo.X.Value);
            Assert.Equal("Inh", firstLineTo.X.Ufe.F);

            // Connections are scaled as well
            Assert.Equal(1.0, shape.Connections[0].X.Value);
            Assert.Equal("Inh", shape.Connections[0].X.Ufe.F);
        }

        [Fact]
        public void TestAddStarLocPin()
        {
            Diagram diagram = CreateDiagramWithShapes();
            // Star 7 is the second added shape
            Shape star = diagram.Pages[0].Shapes.GetShape(2);

            Assert.Equal(1.0, star.XForm.LocPinX.Value);
            // LocPinY = Height*0.47395241803701 evaluated with Height = 2
            Assert.Equal(2.0 * 0.47395241803701, star.XForm.LocPinY.Value);
        }

        [Fact]
        public void TestInheritedUserFormulaAfterAddShape()
        {
            Diagram diagram = CreateDiagramWithShapes();

            // Adding a shape rewrites the master user cell formula to "Inh"
            Master hexagon = diagram.Masters.GetMasterByName("Hexagon");
            User visVersion = hexagon.Shapes[0].Users.GetUser("visVersion");
            Assert.Equal("Inh", visVersion.Value.Ufev.F);
            Assert.Equal("11", visVersion.Value.Val);
        }

        [Fact]
        public void TestSaveReloadRoundtrip()
        {
            Diagram diagram = CreateDiagramWithShapes();
            string outPath = Path.Combine(_tempDir, "Roundtrip_out.vsdx");
            diagram.Save(outPath, SaveFileFormat.Vsdx);

            Diagram diagramCheck = new Diagram(outPath, LoadFileFormat.Vsdx);
            Assert.Equal(3, diagramCheck.Pages[0].Shapes.Count);

            Shape rect = diagramCheck.Pages[0].Shapes.GetShape(1);
            Assert.Equal(2.0, rect.XForm.Width.Value);
            Assert.Equal(1.0, rect.XForm.LocPinX.Value);
            Assert.Equal("Rectangle text.", ((Txt)rect.Text.Value[0]).Text);
            LineTo firstLineTo = (LineTo)rect.Geoms[0].CoordinateCol[1];
            Assert.Equal(2.0, firstLineTo.X.Value);

            // The saved master keeps F='Inh' on the user value cell
            User visVersion = diagramCheck.Masters.GetMasterByName("Hexagon").Shapes[0].Users.GetUser("visVersion");
            Assert.Equal("Inh", visVersion.Value.Ufev.F);
        }
    }
}
