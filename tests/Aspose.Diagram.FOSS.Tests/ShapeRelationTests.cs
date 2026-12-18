using System.IO.Compression;

namespace Aspose.Diagram.FOSS.Tests
{
    /// <summary>
    /// Tests covering shape relations and shape-level manipulation: Shape.Copy,
    /// ConnectedShapes/IsConnected (paired Connect rows through a shared 1D connector),
    /// GluedShapes/IsGlued (1D connector glued to 2D shapes), DependsOnShapes via
    /// Layout.Relationships DEPENDSON formulas, GetRelationShapeCollection/GetRelationFlag,
    /// connectors type (Set/GetConnectorsType), preset theme styles and the
    /// Master/MasterShape/ParentShape/RootShape hierarchy.
    /// </summary>
    public class ShapeRelationTests
    {
        private readonly string _tempDir;
        private readonly string _testDataPath;

        public ShapeRelationTests()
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

        private static Connect CreateConnect(long fromSheet, long toSheet, string fromCell, string toCell)
        {
            return new Connect()
            {
                FromSheet = fromSheet,
                ToSheet = toSheet,
                FromCell = fromCell,
                ToCell = toCell,
                FromPart = FromPartValue.None,
                ToPart = ToPartValue.WholeShape
            };
        }

        [Fact]
        public void TestShapeCopy()
        {
            Diagram diagram = new Diagram(_testDataPath);
            long id = diagram.AddShape(4.25, 5.5, 2, 1, "Rectangle", 0);
            Shape source = diagram.Pages[0].Shapes.GetShape(id);
            source.Name = "CopiedSource";
            source.XForm.PinX.Value = 12.0;
            source.XForm.PinY.Value = 13.0;
            source.Text.Value.Add(new Txt("copy me"));

            Shape copy = new Shape();
            copy.Copy(source);

            Assert.Equal(source.Name, copy.Name);
            Assert.Equal(source.XForm.PinX.Value, copy.XForm.PinX.Value);
            Assert.Equal(source.XForm.PinY.Value, copy.XForm.PinY.Value);
            Assert.Equal(source.XForm.Width.Value, copy.XForm.Width.Value);
            Assert.Equal(source.XForm.Height.Value, copy.XForm.Height.Value);
            Assert.Equal("copy me", ((Txt)copy.Text.Value[0]).Text);
            // The Protection section is not deep-copied by Shape.Copy in the FOSS port;
            // the copy keeps the default Undefined cells.

            // The copy is not part of the page; the source is untouched.
            Assert.Equal(id, source.ID);
            Assert.Null(copy.Page);
        }

        [Fact]
        public void TestConnectedShapes()
        {
            Diagram diagram = new Diagram(_testDataPath);
            Page page = diagram.Pages[0];
            long lineId = page.DrawLine(0, 0, 4, 3);
            long idA = diagram.AddShape(1, 1, 2, 2, "Rectangle", 0);
            long idB = diagram.AddShape(5, 1, 2, 2, "Rectangle", 0);
            long idC = diagram.AddShape(9, 1, 2, 2, "Rectangle", 0);

            // Two Connect rows sharing the same FromSheet (the 1D connector) make
            // the two 2D shapes "connected" through it.
            page.Connects.Add(CreateConnect(lineId, idA, "EndX", "PinX"));
            page.Connects.Add(CreateConnect(lineId, idB, "EndX", "PinX"));
            Shape shapeA = page.Shapes.GetShape(idA);
            Shape shapeB = page.Shapes.GetShape(idB);
            Shape shapeC = page.Shapes.GetShape(idC);

            long[] connected = shapeA.ConnectedShapes(ConnectedShapesFlags.ConnectedShapesAllNodes, null);
            Assert.Single(connected);
            Assert.Equal(idB, connected[0]);

            Assert.True(shapeA.IsConnected(shapeB));
            Assert.False(shapeA.IsConnected(shapeC));

            // ConnectedShapes is not supported on 1D shapes.
            Assert.Throws<DiagramException>(
                () => page.Shapes.GetShape(lineId).ConnectedShapes(ConnectedShapesFlags.ConnectedShapesAllNodes, null));
        }

        [Fact]
        public void TestConnectedShapesIncomingOutgoing()
        {
            Diagram diagram = new Diagram(_testDataPath);
            Page page = diagram.Pages[0];
            long lineId = page.DrawLine(0, 0, 4, 3);
            Shape line = page.Shapes.GetShape(lineId);
            line.Line.BeginArrow.Value = 0;
            line.Line.EndArrow.Value = 0;
            long idA = diagram.AddShape(1, 1, 2, 2, "Rectangle", 0);
            long idB = diagram.AddShape(5, 1, 2, 2, "Rectangle", 0);

            page.Connects.Add(CreateConnect(lineId, idA, "EndX", "PinX"));
            page.Connects.Add(CreateConnect(lineId, idB, "EndX", "PinX"));
            Shape shapeA = page.Shapes.GetShape(idA);

            // FromCell "EndX" with no arrowheads: incoming nodes are found,
            // outgoing nodes are not.
            long[] incoming = shapeA.ConnectedShapes(ConnectedShapesFlags.ConnectedShapesIncomingNodes, null);
            Assert.Single(incoming);
            Assert.Equal(idB, incoming[0]);
            Assert.Empty(shapeA.ConnectedShapes(ConnectedShapesFlags.ConnectedShapesOutgoingNodes, null));
        }

        [Fact]
        public void TestGluedShapes()
        {
            Diagram diagram = new Diagram(_testDataPath);
            Page page = diagram.Pages[0];
            long lineId = page.DrawLine(0, 0, 4, 3);
            long idA = diagram.AddShape(1, 1, 2, 2, "Rectangle", 0);
            long idB = diagram.AddShape(5, 1, 2, 2, "Rectangle", 0);

            // A 1D connector glued to a 2D shape: FromSheet = line, ToSheet = rectangle.
            page.Connects.Add(CreateConnect(lineId, idA, "EndX", "PinX"));
            Shape line = page.Shapes.GetShape(lineId);
            Shape shapeA = page.Shapes.GetShape(idA);
            Shape shapeB = page.Shapes.GetShape(idB);

            // 2D shape -> glued 1D shapes (incoming keeps FromCell == EndX, outgoing keeps FromCell == BeginX).
            long[] all1D = shapeA.GluedShapes(GluedShapesFlags.GluedShapesAll1D, null, null);
            Assert.Single(all1D);
            Assert.Equal(lineId, all1D[0]);
            Assert.Equal(lineId,
                shapeA.GluedShapes(GluedShapesFlags.GluedShapesIncoming1D, null, null)[0]);
            Assert.Empty(shapeA.GluedShapes(GluedShapesFlags.GluedShapesOutgoing1D, null, null));

            // 1D shape -> glued 2D shapes.
            long[] all2D = line.GluedShapes(GluedShapesFlags.GluedShapesAll2D, null, null);
            Assert.Single(all2D);
            Assert.Equal(idA, all2D[0]);
            Assert.Empty(line.GluedShapes(GluedShapesFlags.GluedShapesIncoming2D, null, null));
            Assert.Equal(idA,
                line.GluedShapes(GluedShapesFlags.GluedShapesOutgoing2D, null, null)[0]);

            Assert.True(shapeA.IsGlued(line));
            Assert.False(shapeA.IsGlued(shapeB));
        }

        [Fact]
        public void TestDependsOnShapes()
        {
            Diagram diagram = new Diagram(_testDataPath);
            Page page = diagram.Pages[0];
            long idA = diagram.AddShape(1, 1, 2, 2, "Rectangle", 0);
            long idB = diagram.AddShape(5, 1, 2, 2, "Rectangle", 0);
            Shape shapeA = page.Shapes.GetShape(idA);
            Shape shapeB = page.Shapes.GetShape(idB);

            shapeB.Layout.Relationships.Ufe.F = "DEPENDSON(1,Sheet." + idA + "!SheetRef)";

            // Shapes whose formula references shapeA.
            long[] depends = shapeA.DependsOnShapes();
            Assert.Single(depends);
            Assert.Equal(idB, depends[0]);
            Assert.Empty(shapeB.DependsOnShapes());

            RelationShapeCollection relationShapes = shapeB.GetRelationShapeCollection();
            Assert.Single(relationShapes);
            Assert.Equal(idA, relationShapes[0].Shape.ID);
            Assert.Equal(RelationFlag.MembersOfContainerShapes, relationShapes[0].Flag);

            Assert.Equal(RelationFlag.MembersOfContainerShapes, shapeB.GetRelationFlag(shapeA));
            Assert.Equal(RelationFlag.Undefined, shapeB.GetRelationFlag(shapeB));
        }

        [Fact]
        public void TestConnectorsType()
        {
            Diagram diagram = new Diagram(_testDataPath);
            Page page = diagram.Pages[0];
            long lineId = page.DrawLine(0, 0, 4, 3);
            Shape line = page.Shapes.GetShape(lineId);

            // DrawLine leaves the routing cells at their defaults -> Undefined.
            Assert.Equal(ConnectorsTypeValue.Undefined, line.GetConnectorsType());

            line.SetConnectorsType(ConnectorsTypeValue.StraightLines);
            Assert.Equal(ConnectorsTypeValue.StraightLines, line.GetConnectorsType());

            line.SetConnectorsType(ConnectorsTypeValue.CurvedLines);
            Assert.Equal(ConnectorsTypeValue.CurvedLines, line.GetConnectorsType());

            line.SetConnectorsType(ConnectorsTypeValue.RightAngle);
            Assert.Equal(ConnectorsTypeValue.RightAngle, line.GetConnectorsType());
        }

        [Fact]
        public void TestPresetThemeStyleMatrics()
        {
            Diagram diagram = new Diagram(_testDataPath);
            long id = diagram.AddShape(4.25, 5.5, 2, 1, "Rectangle", 0);
            Shape shape = diagram.Pages[0].Shapes.GetShape(id);

            shape.SetPresetThemeStyleMatrics(PresetStyleMatricsValue.Style1, PresetColorMatricsValue.Color1);

            // ThemeProps is internal in the FOSS port, so the QuickStyle cells are
            // verified through the saved VSDX XML.
            string outPath = Path.Combine(_tempDir, "ThemeStyle_out.vsdx");
            diagram.Save(outPath, SaveFileFormat.Vsdx);
            using (ZipArchive archive = ZipFile.OpenRead(outPath))
            {
                ZipArchiveEntry pageEntry = archive.Entries.First(e => e.Name == "page1.xml");
                using (StreamReader reader = new StreamReader(pageEntry.Open()))
                {
                    string xml = reader.ReadToEnd();
                    Assert.Contains("QuickStyleLineMatrix", xml);
                    Assert.Contains("QuickStyleLineColor", xml);
                    Assert.Contains("V='1'", xml);
                    Assert.Contains("V='200'", xml);
                }
            }
        }

        [Fact]
        public void TestShapeMasterHierarchy()
        {
            Diagram diagram = new Diagram(_testDataPath);
            long id = diagram.AddShape(4.25, 5.5, 2, 1, "Rectangle", 0);
            Shape shape = diagram.Pages[0].Shapes.GetShape(id);

            Assert.NotNull(shape.Master);
            Assert.Equal("Rectangle", shape.Master.NameU);
            Assert.NotNull(shape.MasterShape);
            Assert.Equal(shape.Master.Shapes[0].ID, shape.MasterShape.ID);
            Assert.Null(shape.ParentShape);
            Assert.Same(shape, shape.RootShape);

            string outPath = Path.Combine(_tempDir, "MasterHierarchy_out.vsdx");
            diagram.Save(outPath, SaveFileFormat.Vsdx);
            Diagram check = new Diagram(outPath);
            Shape checkShape = check.Pages[0].Shapes.GetShape(id);
            Assert.NotNull(checkShape.Master);
            Assert.Equal("Rectangle", checkShape.Master.NameU);
            Assert.NotNull(checkShape.MasterShape);
            Assert.Same(checkShape, checkShape.RootShape);
        }
    }
}
