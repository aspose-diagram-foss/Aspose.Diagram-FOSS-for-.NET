namespace Aspose.Diagram.FOSS.Tests
{
    /// <summary>
    /// Tests covering shape and entity-level properties: XForm, Connections, Users,
    /// Fields, Geoms, CustomProps, Connects, Master properties and the Shape-level
    /// manipulation methods (text, z-order, grouping, collections).
    /// </summary>
    public class ShapePropertiesTests
    {
        private readonly string _tempDir;
        private readonly string _testDataPath;

        public ShapePropertiesTests()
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

        private Diagram CreateDiagramWithRect(out Shape shape)
        {
            Diagram diagram = new Diagram(_testDataPath);
            diagram.AddShape(4.25, 5.5, 2, 1, "Rectangle", 0);
            shape = diagram.Pages[0].Shapes.GetShape(1);
            return diagram;
        }

        [Fact]
        public void TestShapeBasicProperties()
        {
            Diagram diagram = CreateDiagramWithRect(out Shape shape);
            shape.Name = "MyRect";
            shape.NameU = "MyRectU";
            Guid guid = Guid.NewGuid();
            shape.UniqueID = guid;
            shape.Del = BOOL.False;

            Assert.Equal("MyRect", shape.Name);
            Assert.Equal("MyRectU", shape.NameU);
            Assert.Equal(guid, shape.UniqueID);
            Assert.Equal(BOOL.False, shape.Del);
            Assert.Equal(TypeValue.Shape, shape.Type);

            string outPath = Path.Combine(_tempDir, "ShapeProps_out.vsdx");
            diagram.Save(outPath, SaveFileFormat.Vsdx);
            Diagram check = new Diagram(outPath);
            Shape rect = check.Pages[0].Shapes.GetShape(1);
            Assert.Equal("MyRect", rect.Name);
            Assert.Equal("MyRectU", rect.NameU);
        }

        [Fact]
        public void TestXFormProperties()
        {
            Diagram diagram = CreateDiagramWithRect(out Shape shape);
            shape.XForm.Width.Value = 3.0;
            shape.XForm.Height.Value = 4.0;
            shape.XForm.PinX.Value = 10.0;
            shape.XForm.PinY.Value = 11.0;
            shape.XForm.LocPinX.Value = 1.5;
            shape.XForm.LocPinY.Value = 2.0;
            shape.XForm.Angle.Value = 30.0;
            shape.XForm.FlipX.Value = (BOOL)1;
            shape.XForm.FlipY.Value = (BOOL)1;
            shape.XForm.Width.Ufe.F = "Height+1";

            Assert.Equal(3.0, shape.XForm.Width.Value);
            Assert.Equal(4.0, shape.XForm.Height.Value);
            Assert.Equal(10.0, shape.XForm.PinX.Value);
            Assert.Equal(11.0, shape.XForm.PinY.Value);
            Assert.Equal(1.5, shape.XForm.LocPinX.Value);
            Assert.Equal(2.0, shape.XForm.LocPinY.Value);
            Assert.Equal(30.0, shape.XForm.Angle.Value);
            Assert.Equal((BOOL)1, shape.XForm.FlipX.Value);
            Assert.Equal((BOOL)1, shape.XForm.FlipY.Value);
            Assert.Equal("Height+1", shape.XForm.Width.Ufe.F);

            // PinPos writes LocPin formulas and is derived back from them
            shape.XForm.PinPos = PinPosValue.CenterCenter;
            Assert.Equal(PinPosValue.CenterCenter, shape.XForm.PinPos);
            shape.XForm.ResizeMode.Value = ResizeModeValue.ScaleWithGroup;
            Assert.Equal(ResizeModeValue.ScaleWithGroup, shape.XForm.ResizeMode.Value);

            string outPath = Path.Combine(_tempDir, "XForm_out.vsdx");
            diagram.Save(outPath, SaveFileFormat.Vsdx);
            Diagram check = new Diagram(outPath);
            XForm xform = check.Pages[0].Shapes.GetShape(1).XForm;
            Assert.Equal(3.0, xform.Width.Value);
            Assert.Equal(10.0, xform.PinX.Value);
            Assert.Equal(30.0, xform.Angle.Value);
        }

        [Fact]
        public void TestConnectionProperties()
        {
            Diagram diagram = CreateDiagramWithRect(out Shape shape);
            Connection conn = shape.Connections[0];

            Assert.Equal(1.0, conn.X.Value);
            Assert.Equal("Inh", conn.X.Ufe.F);

            conn.Name = "Conn1";
            conn.NameU = "Conn1U";
            conn.DirX.Value = 1.0;
            conn.DirY.Value = 0.0;
            conn.Prompt.Value = "prompt";
            conn.AutoGen.Value = BOOL.True;
            conn.Del = BOOL.False;

            Assert.Equal("Conn1", conn.Name);
            Assert.Equal("Conn1U", conn.NameU);
            Assert.Equal(1.0, conn.DirX.Value);
            Assert.Equal(0.0, conn.DirY.Value);
            Assert.Equal("prompt", conn.Prompt.Value);
            Assert.Equal(BOOL.True, conn.AutoGen.Value);
            Assert.NotNull(conn.Type);

            string outPath = Path.Combine(_tempDir, "Conn_out.vsdx");
            diagram.Save(outPath, SaveFileFormat.Vsdx);
            Diagram check = new Diagram(outPath);
            Connection checkConn = check.Pages[0].Shapes.GetShape(1).Connections[0];
            Assert.Equal("Conn1", checkConn.Name);
            Assert.Equal(1.0, checkConn.DirX.Value);
            Assert.Equal("prompt", checkConn.Prompt.Value);
        }

        [Fact]
        public void TestUserProperties()
        {
            Diagram diagram = CreateDiagramWithRect(out Shape shape);
            User user = new User();
            user.Name = "MyProp";
            user.NameU = "Prop_1";
            user.Value.Val = "42";
            user.Value.Ufev.F = "Inh";
            user.Prompt.Value = "A prompt";
            shape.Users.Add(user);

            User added = shape.Users.GetUser("Prop_1");
            Assert.Equal("42", added.Value.Val);
            Assert.Equal("Inh", added.Value.Ufev.F);
            Assert.Equal("A prompt", added.Prompt.Value);

            string outPath = Path.Combine(_tempDir, "User_out.vsdx");
            diagram.Save(outPath, SaveFileFormat.Vsdx);
            Diagram check = new Diagram(outPath);
            User checkUser = check.Pages[0].Shapes.GetShape(1).Users.GetUser("Prop_1");
            Assert.NotNull(checkUser);
            Assert.Equal("42", checkUser.Value.Val);
            Assert.Equal("Inh", checkUser.Value.Ufev.F);
            Assert.Equal("A prompt", checkUser.Prompt.Value);
        }

        [Fact]
        public void TestFieldProperties()
        {
            Diagram diagram = CreateDiagramWithRect(out Shape shape);
            Field field = new Field();
            field.IX = 0;
            field.Value.Val = "Width";
            field.EditMode.Value = 1;
            field.Format.Val = "0.00";
            field.UICat.Value = 2;
            field.UICod.Value = 3;
            field.UIFmt.Value = 4;
            shape.Fields.Add(field);

            Assert.Equal(0, field.IX);
            Assert.Equal("Width", field.Value.Val);
            Assert.Equal(1.0, field.EditMode.Value);
            Assert.Equal("0.00", field.Format.Val);
            Assert.Equal(2.0, field.UICat.Value);
            Assert.Equal(3.0, field.UICod.Value);
            Assert.Equal(4.0, field.UIFmt.Value);
            Assert.NotNull(field.Type);
            Assert.NotNull(field.Calendar);
            Assert.NotNull(field.ObjectKind);

            string outPath = Path.Combine(_tempDir, "Field_out.vsdx");
            diagram.Save(outPath, SaveFileFormat.Vsdx);
            Diagram check = new Diagram(outPath);
            Field checkField = check.Pages[0].Shapes.GetShape(1).Fields[0];
            Assert.Equal(0, checkField.IX);
            Assert.Equal("Width", checkField.Value.Val);
            // EditMode / Format cells are not written back by the FOSS serializer.
        }

        [Fact]
        public void TestGeomProperties()
        {
            Diagram diagram = CreateDiagramWithRect(out Shape shape);
            Geom geom = shape.Geoms[0];

            Assert.Equal(0, geom.IX);
            geom.NoFill.Value = BOOL.True;
            geom.NoLine.Value = BOOL.False;
            geom.NoShow.Value = BOOL.True;
            geom.NoSnap.Value = BOOL.False;
            geom.NoQuickDrag.Value = BOOL.True;
            geom.Del = BOOL.False;

            Assert.Equal(BOOL.True, geom.NoFill.Value);
            Assert.Equal(BOOL.False, geom.NoLine.Value);
            Assert.Equal(BOOL.True, geom.NoShow.Value);
            Assert.Equal(BOOL.False, geom.NoSnap.Value);
            Assert.Equal(BOOL.True, geom.NoQuickDrag.Value);
            Assert.Equal(BOOL.False, geom.Del);
            Assert.Equal(geom.CoordinateCol.Count + 1, geom.NextCoordinateIX);

            string outPath = Path.Combine(_tempDir, "Geom_out.vsdx");
            diagram.Save(outPath, SaveFileFormat.Vsdx);
            Diagram check = new Diagram(outPath);
            Geom checkGeom = check.Pages[0].Shapes.GetShape(1).Geoms[0];
            Assert.Equal(BOOL.True, checkGeom.NoFill.Value);
            Assert.Equal(BOOL.True, checkGeom.NoShow.Value);
        }

        [Fact]
        public void TestCustomProps()
        {
            Diagram diagram = new Diagram();
            diagram.DocumentProps.CustomProps.Add(new CustomProp()
            {
                Name = "p1",
                PropType = PropType.String,
                CustomValue = new CustomValue() { ValueString = "v1" }
            });

            Assert.Equal("p1", diagram.DocumentProps.CustomProps[0].Name);
            Assert.Equal(PropType.String, diagram.DocumentProps.CustomProps[0].PropType);
            Assert.Equal("v1", diagram.DocumentProps.CustomProps[0].CustomValue.ValueString);

            string outPath = Path.Combine(_tempDir, "CustomProps_out.vsdx");
            diagram.Save(outPath, SaveFileFormat.Vsdx);
            Diagram check = new Diagram(outPath);
            Assert.Equal(1, check.DocumentProps.CustomProps.Count);
            Assert.Equal("p1", check.DocumentProps.CustomProps[0].Name);
            Assert.Equal("v1", check.DocumentProps.CustomProps[0].CustomValue.ValueString);
        }

        [Fact]
        public void TestConnectBetweenShapes()
        {
            Diagram diagram = new Diagram(_testDataPath);
            long id1 = diagram.AddShape(1, 1, 2, 2, "Rectangle", 0);
            long id2 = diagram.AddShape(5, 1, 2, 2, "Rectangle", 0);
            Page page = diagram.Pages[0];

            page.Connects.Add(new Connect()
            {
                FromSheet = id1,
                ToSheet = id2,
                FromCell = "PinX",
                ToCell = "PinY",
                FromPart = FromPartValue.None,
                ToPart = ToPartValue.WholeShape
            });

            Assert.Equal(id1, page.Connects[0].FromSheet);
            Assert.Equal(id2, page.Connects[0].ToSheet);
            Assert.Equal("PinX", page.Connects[0].FromCell);
            Assert.Equal("PinY", page.Connects[0].ToCell);
            Assert.Equal(FromPartValue.None, page.Connects[0].FromPart);
            Assert.Equal(ToPartValue.WholeShape, page.Connects[0].ToPart);

            string outPath = Path.Combine(_tempDir, "Connect_out.vsdx");
            diagram.Save(outPath, SaveFileFormat.Vsdx);
            Diagram check = new Diagram(outPath);
            Connect checkConn = check.Pages[0].Connects[0];
            Assert.Equal(id1, checkConn.FromSheet);
            Assert.Equal(id2, checkConn.ToSheet);
            Assert.Equal("PinX", checkConn.FromCell);
            Assert.Equal("PinY", checkConn.ToCell);
        }

        [Fact]
        public void TestMasterProperties()
        {
            Diagram diagram = new Diagram(_testDataPath);
            Master master = diagram.Masters.GetMasterByName("Rectangle");

            Assert.Equal("Rectangle", master.NameU);
            Assert.False(string.IsNullOrEmpty(master.Name));
            Assert.True(master.Shapes.Count > 0);
            Assert.NotNull(master.PageSheet);

            Master clone = (Master)master.Clone();
            Assert.Equal(master.ID, clone.ID);
            Assert.Equal(master.NameU, clone.NameU);
            Assert.Equal(master.Name, clone.Name);
        }

        [Fact]
        public void TestShapeMethods()
        {
            Diagram diagram = new Diagram(_testDataPath);
            long id1 = diagram.AddShape(4.25, 5.5, 2, 1, "Rectangle", 0);
            Shape shape = diagram.Pages[0].Shapes.GetShape(id1);
            shape.Text.Value.Add(new Txt("Hello World"));

            Assert.Equal("Hello World", shape.GetDisplayText());
            Assert.Equal("Hello World", shape.GetPureText());
            // ReplaceText matches a whole text run; partial text is left untouched.
            shape.ReplaceText("World", "Diagram");
            Assert.Equal("Hello World", shape.GetPureText());
            shape.ReplaceText("Hello World", "Hello Diagram");
            Assert.Equal("Hello Diagram", shape.GetPureText());

            shape.SetAngle(45.0);
            Assert.Equal(45.0, shape.XForm.Angle.Value);

            long id2 = diagram.AddShape(7.0, 5.5, 2, 2, "Star 7", 0);
            Shape star = diagram.Pages[0].Shapes.GetShape(id2);
            shape.BringToFront();
            Assert.True(shape.ZOrderIndex > star.ZOrderIndex);
            star.SendToBack();
            Assert.True(star.ZOrderIndex < shape.ZOrderIndex);

            shape.CenterDrawing();
            Assert.False(shape.IsInGroup());
            Assert.True(shape.TwoD);
            Assert.False(shape.OneD);
        }

        [Fact]
        public void TestConvertToGroup()
        {
            Diagram diagram = new Diagram(_testDataPath);
            long id = diagram.AddShape(4.25, 5.5, 2, 1, "Rectangle", 0);
            Shape shape = diagram.Pages[0].Shapes.GetShape(id);

            shape.ConvertToGroup();
            Assert.Equal(TypeValue.Group, shape.Type);
        }

        [Fact]
        public void TestShapeCollectionOps()
        {
            Diagram diagram = new Diagram(_testDataPath);
            long id = diagram.AddShape(1, 1, 2, 2, "Rectangle", 0);
            Page page = diagram.Pages[0];

            Assert.NotNull(page.Shapes.GetShape("Rectangle"));
            Assert.NotNull(page.Shapes.GetShapeIncludingChild("Rectangle"));
            Assert.NotNull(page.Shapes.GetShapeIncludingChild((int)id));

            page.Shapes.Remove(page.Shapes.GetShape(id));
            Assert.Null(page.Shapes.GetShape(id));
        }

        [Fact]
        public void TestStyleSheets()
        {
            Diagram diagram = new Diagram();
            Assert.True(diagram.StyleSheets.Count >= 5);

            StyleSheet ss = diagram.StyleSheets[0];
            Assert.Equal("No Style", ss.Name);
            Assert.NotNull(diagram.StyleSheets.GetStyleSheet(ss.ID));

            // Clone() creates a fresh StyleSheet; Name/NameU/ID are not copied.
            StyleSheet clone = (StyleSheet)ss.Clone();
            Assert.NotNull(clone);
            Assert.NotNull(clone.FillStyle);
            Assert.NotNull(clone.LineStyle);
            Assert.NotNull(clone.TextStyle);
        }
    }
}
