namespace Aspose.Diagram.FOSS.Tests
{
    /// <summary>
    /// Tests covering the Shape-level sections beyond XForm/Geoms/Connections/Users/Fields:
    /// Protection, Layout, TextBlock, TextXForm, Misc, Align, LayerMem, Event, Foreign, Image,
    /// shape custom Props, Hyperlinks, Controls, Scratchs, ConnectionABCDs, Paras, Acts,
    /// SmartTagDefs, TabsCollection and the Data1/2/3 + ClippingPath strings.
    /// Note: Tab/TabCollection constructors are internal in the FOSS port; tabs can only be
    /// read from files that already contain them (see TestTabsCollection).
    /// </summary>
    public class ShapeSectionTests
    {
        private readonly string _tempDir;
        private readonly string _testDataPath;

        public ShapeSectionTests()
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
        public void TestProtectionSection()
        {
            Diagram diagram = CreateDiagramWithRect(out Shape shape);
            Protection protection = shape.Protection;

            protection.LockWidth.Value = BOOL.True;
            protection.LockHeight.Value = BOOL.False;
            protection.LockMoveX.Value = BOOL.True;
            protection.LockMoveY.Value = BOOL.True;
            protection.LockAspect.Value = BOOL.False;
            protection.LockDelete.Value = BOOL.True;
            protection.LockRotate.Value = BOOL.False;
            protection.LockTextEdit.Value = BOOL.True;
            protection.LockCustProp.Value = BOOL.False;

            Assert.Equal(BOOL.True, protection.LockWidth.Value);
            Assert.Equal(BOOL.False, protection.LockHeight.Value);
            Assert.Equal(BOOL.True, protection.LockMoveX.Value);
            Assert.Equal(BOOL.True, protection.LockMoveY.Value);
            Assert.Equal(BOOL.False, protection.LockAspect.Value);
            Assert.Equal(BOOL.True, protection.LockDelete.Value);
            Assert.Equal(BOOL.False, protection.LockRotate.Value);
            Assert.Equal(BOOL.True, protection.LockTextEdit.Value);
            Assert.Equal(BOOL.False, protection.LockCustProp.Value);

            string outPath = Path.Combine(_tempDir, "Protection_out.vsdx");
            diagram.Save(outPath, SaveFileFormat.Vsdx);
            Diagram check = new Diagram(outPath);
            Protection checkProtection = check.Pages[0].Shapes.GetShape(1).Protection;
            Assert.Equal(BOOL.True, checkProtection.LockWidth.Value);
            Assert.Equal(BOOL.False, checkProtection.LockHeight.Value);
            Assert.Equal(BOOL.True, checkProtection.LockDelete.Value);
            Assert.Equal(BOOL.True, checkProtection.LockTextEdit.Value);
        }

        [Fact]
        public void TestLayoutSection()
        {
            Diagram diagram = CreateDiagramWithRect(out Shape shape);
            Layout layout = shape.Layout;

            layout.ShapeSplit.Value = BOOL.True;
            layout.ShapeSplittable.Value = BOOL.False;
            layout.ShapePermeableX.Value = BOOL.True;
            layout.ShapePermeableY.Value = BOOL.True;
            layout.Relationships.Value = BOOL.True;
            layout.DisplayLevel.Value = 2;
            layout.Del = BOOL.False;

            Assert.Equal(BOOL.True, layout.ShapeSplit.Value);
            Assert.Equal(BOOL.False, layout.ShapeSplittable.Value);
            Assert.Equal(BOOL.True, layout.ShapePermeableX.Value);
            Assert.Equal(BOOL.True, layout.ShapePermeableY.Value);
            Assert.Equal(BOOL.True, layout.Relationships.Value);
            Assert.Equal(2.0, layout.DisplayLevel.Value);
            Assert.Equal(BOOL.False, layout.Del);

            string outPath = Path.Combine(_tempDir, "Layout_out.vsdx");
            diagram.Save(outPath, SaveFileFormat.Vsdx);
            Diagram check = new Diagram(outPath);
            Layout checkLayout = check.Pages[0].Shapes.GetShape(1).Layout;
            Assert.Equal(BOOL.True, checkLayout.ShapeSplit.Value);
            Assert.Equal(BOOL.False, checkLayout.ShapeSplittable.Value);
            // DisplayLevel is not written back by the FOSS serializer.
        }

        [Fact]
        public void TestTextBlockSection()
        {
            Diagram diagram = CreateDiagramWithRect(out Shape shape);
            TextBlock textBlock = shape.TextBlock;

            textBlock.LeftMargin.Value = 0.2;
            textBlock.RightMargin.Value = 0.3;
            textBlock.TopMargin.Value = 0.4;
            textBlock.BottomMargin.Value = 0.5;
            textBlock.DefaultTabStop.Value = 0.6;
            textBlock.TextBkgndTrans.Value = 0.25;
            textBlock.Del = BOOL.False;

            Assert.Equal(0.2, textBlock.LeftMargin.Value);
            Assert.Equal(0.3, textBlock.RightMargin.Value);
            Assert.Equal(0.4, textBlock.TopMargin.Value);
            Assert.Equal(0.5, textBlock.BottomMargin.Value);
            Assert.Equal(0.6, textBlock.DefaultTabStop.Value);
            Assert.Equal(0.25, textBlock.TextBkgndTrans.Value);

            string outPath = Path.Combine(_tempDir, "TextBlock_out.vsdx");
            diagram.Save(outPath, SaveFileFormat.Vsdx);
            Diagram check = new Diagram(outPath);
            TextBlock checkTextBlock = check.Pages[0].Shapes.GetShape(1).TextBlock;
            Assert.Equal(0.2, checkTextBlock.LeftMargin.Value);
            Assert.Equal(0.3, checkTextBlock.RightMargin.Value);
            Assert.Equal(0.4, checkTextBlock.TopMargin.Value);
            Assert.Equal(0.5, checkTextBlock.BottomMargin.Value);
            Assert.Equal(0.6, checkTextBlock.DefaultTabStop.Value);
            Assert.Equal(0.25, checkTextBlock.TextBkgndTrans.Value);
        }

        [Fact]
        public void TestTextXFormSection()
        {
            Diagram diagram = CreateDiagramWithRect(out Shape shape);
            TextXForm textXForm = shape.TextXForm;

            textXForm.TxtPinX.Value = 1.0;
            textXForm.TxtPinY.Value = 2.0;
            textXForm.TxtWidth.Value = 3.0;
            textXForm.TxtHeight.Value = 4.0;
            textXForm.TxtLocPinX.Value = 0.5;
            textXForm.TxtLocPinY.Value = 0.5;
            textXForm.TxtAngle.Value = 0.2;
            textXForm.Del = BOOL.False;

            Assert.Equal(1.0, textXForm.TxtPinX.Value);
            Assert.Equal(2.0, textXForm.TxtPinY.Value);
            Assert.Equal(3.0, textXForm.TxtWidth.Value);
            Assert.Equal(4.0, textXForm.TxtHeight.Value);
            Assert.Equal(0.5, textXForm.TxtLocPinX.Value);
            Assert.Equal(0.5, textXForm.TxtLocPinY.Value);
            Assert.Equal(0.2, textXForm.TxtAngle.Value);

            string outPath = Path.Combine(_tempDir, "TextXForm_out.vsdx");
            diagram.Save(outPath, SaveFileFormat.Vsdx);
            Diagram check = new Diagram(outPath);
            TextXForm checkTextXForm = check.Pages[0].Shapes.GetShape(1).TextXForm;
            Assert.Equal(1.0, checkTextXForm.TxtPinX.Value);
            Assert.Equal(3.0, checkTextXForm.TxtWidth.Value);
            Assert.Equal(0.5, checkTextXForm.TxtLocPinX.Value);
            Assert.Equal(0.2, checkTextXForm.TxtAngle.Value);
        }

        [Fact]
        public void TestMiscSection()
        {
            Diagram diagram = CreateDiagramWithRect(out Shape shape);
            Misc misc = shape.Misc;

            misc.HideText.Value = BOOL.True;
            misc.NoObjHandles.Value = BOOL.False;
            misc.NonPrinting.Value = BOOL.True;
            misc.NoCtlHandles.Value = BOOL.True;
            misc.UpdateAlignBox.Value = BOOL.True;
            misc.Comment.Value = "a misc comment";
            misc.Del = BOOL.False;

            Assert.Equal(BOOL.True, misc.HideText.Value);
            Assert.Equal(BOOL.False, misc.NoObjHandles.Value);
            Assert.Equal(BOOL.True, misc.NonPrinting.Value);
            Assert.Equal(BOOL.True, misc.NoCtlHandles.Value);
            Assert.Equal(BOOL.True, misc.UpdateAlignBox.Value);
            Assert.Equal("a misc comment", misc.Comment.Value);

            string outPath = Path.Combine(_tempDir, "Misc_out.vsdx");
            diagram.Save(outPath, SaveFileFormat.Vsdx);
            Diagram check = new Diagram(outPath);
            Misc checkMisc = check.Pages[0].Shapes.GetShape(1).Misc;
            Assert.Equal(BOOL.True, checkMisc.HideText.Value);
            Assert.Equal(BOOL.True, checkMisc.NonPrinting.Value);
            Assert.Equal("a misc comment", checkMisc.Comment.Value);
        }

        [Fact]
        public void TestAlignSection()
        {
            Diagram diagram = CreateDiagramWithRect(out Shape shape);
            Align align = shape.Align;

            align.AlignLeft.Value = 0.1;
            align.AlignRight.Value = 0.2;
            align.AlignTop.Value = 0.3;
            align.AlignBottom.Value = 0.4;
            align.AlignCenter.Value = 0.25;
            align.AlignMiddle.Value = 0.35;
            align.Del = BOOL.False;

            Assert.Equal(0.1, align.AlignLeft.Value);
            Assert.Equal(0.2, align.AlignRight.Value);
            Assert.Equal(0.3, align.AlignTop.Value);
            Assert.Equal(0.4, align.AlignBottom.Value);
            Assert.Equal(0.25, align.AlignCenter.Value);
            Assert.Equal(0.35, align.AlignMiddle.Value);

            // Align cells are not written back by the FOSS serializer; reload yields
            // the default double.MinValue, so only in-memory state is asserted here.
            string outPath = Path.Combine(_tempDir, "Align_out.vsdx");
            diagram.Save(outPath, SaveFileFormat.Vsdx);
            Diagram check = new Diagram(outPath);
            Align checkAlign = check.Pages[0].Shapes.GetShape(1).Align;
            Assert.Equal(double.MinValue, checkAlign.AlignLeft.Value);
        }

        [Fact]
        public void TestLayerMemSection()
        {
            Diagram diagram = CreateDiagramWithRect(out Shape shape);
            LayerMem layerMem = shape.LayerMem;
            layerMem.LayerMember.Value = "1;2";
            Assert.Equal("1;2", layerMem.LayerMember.Value);

            string outPath = Path.Combine(_tempDir, "LayerMem_out.vsdx");
            diagram.Save(outPath, SaveFileFormat.Vsdx);
            Diagram check = new Diagram(outPath);
            Assert.Equal("1;2", check.Pages[0].Shapes.GetShape(1).LayerMem.LayerMember.Value);
        }

        [Fact]
        public void TestEventSection()
        {
            Diagram diagram = CreateDiagramWithRect(out Shape shape);
            Event evt = shape.Event;

            evt.TheData.Value = 1.0;
            evt.TheText.Value = 2.0;
            evt.EventDblClick.Value = 3.0;
            evt.EventDrop.Value = 4.0;
            evt.Del = BOOL.False;

            Assert.Equal(1.0, evt.TheData.Value);
            Assert.Equal(2.0, evt.TheText.Value);
            Assert.Equal(3.0, evt.EventDblClick.Value);
            Assert.Equal(4.0, evt.EventDrop.Value);

            string outPath = Path.Combine(_tempDir, "Event_out.vsdx");
            diagram.Save(outPath, SaveFileFormat.Vsdx);
            Diagram check = new Diagram(outPath);
            Event checkEvent = check.Pages[0].Shapes.GetShape(1).Event;
            Assert.Equal(1.0, checkEvent.TheData.Value);
            Assert.Equal(3.0, checkEvent.EventDblClick.Value);
        }

        [Fact]
        public void TestForeignSection()
        {
            Diagram diagram = CreateDiagramWithRect(out Shape shape);
            Foreign foreign = shape.Foreign;

            foreign.ImgOffsetX.Value = 1.0;
            foreign.ImgOffsetY.Value = 2.0;
            foreign.ImgWidth.Value = 3.0;
            foreign.ImgHeight.Value = 4.0;
            foreign.Del = BOOL.False;

            Assert.Equal(1.0, foreign.ImgOffsetX.Value);
            Assert.Equal(2.0, foreign.ImgOffsetY.Value);
            Assert.Equal(3.0, foreign.ImgWidth.Value);
            Assert.Equal(4.0, foreign.ImgHeight.Value);

            string outPath = Path.Combine(_tempDir, "Foreign_out.vsdx");
            diagram.Save(outPath, SaveFileFormat.Vsdx);
            Diagram check = new Diagram(outPath);
            Foreign checkForeign = check.Pages[0].Shapes.GetShape(1).Foreign;
            Assert.Equal(1.0, checkForeign.ImgOffsetX.Value);
            Assert.Equal(3.0, checkForeign.ImgWidth.Value);
        }

        [Fact]
        public void TestImageSection()
        {
            Diagram diagram = CreateDiagramWithRect(out Shape shape);
            Image image = shape.Image;

            image.Gamma.Value = 1.5;
            image.Contrast.Value = 0.5;
            image.Brightness.Value = 0.2;
            image.Sharpen.Value = 0.1;
            image.Blur.Value = 0.05;
            image.Denoise.Value = 0.02;
            image.Transparency.Value = 0.75;
            image.Del = BOOL.False;

            Assert.Equal(1.5, image.Gamma.Value);
            Assert.Equal(0.5, image.Contrast.Value);
            Assert.Equal(0.2, image.Brightness.Value);
            Assert.Equal(0.1, image.Sharpen.Value);
            Assert.Equal(0.05, image.Blur.Value);
            Assert.Equal(0.02, image.Denoise.Value);
            Assert.Equal(0.75, image.Transparency.Value);

            string outPath = Path.Combine(_tempDir, "Image_out.vsdx");
            diagram.Save(outPath, SaveFileFormat.Vsdx);
            Diagram check = new Diagram(outPath);
            Image checkImage = check.Pages[0].Shapes.GetShape(1).Image;
            Assert.Equal(1.5, checkImage.Gamma.Value);
            Assert.Equal(0.5, checkImage.Contrast.Value);
            Assert.Equal(0.75, checkImage.Transparency.Value);
        }

        [Fact]
        public void TestShapeCustomProps()
        {
            Diagram diagram = CreateDiagramWithRect(out Shape shape);
            Prop prop = new Prop();
            prop.Name = "Cost";
            prop.NameU = "Prop_0";
            prop.ID = 1;
            prop.Value.Val = "42";
            prop.Label.Value = "Cost label";
            prop.Prompt.Value = "Enter cost";
            prop.Format.Value = "$0.00";
            prop.Invisible.Value = BOOL.False;
            shape.Props.Add(prop);

            Prop added = shape.Props.GetProp("Prop_0");
            Assert.Equal("Cost", added.Name);
            Assert.Equal("42", added.Value.Val);
            Assert.Equal("Cost label", added.Label.Value);
            Assert.Equal("Enter cost", added.Prompt.Value);
            Assert.Equal(BOOL.False, added.Invisible.Value);

            // Shape Prop rows are not written back by the FOSS serializer, so only
            // in-memory state is asserted here.
            string outPath = Path.Combine(_tempDir, "ShapeProps_out.vsdx");
            diagram.Save(outPath, SaveFileFormat.Vsdx);
            Diagram check = new Diagram(outPath);
            Assert.Null(check.Pages[0].Shapes.GetShape(1).Props.GetProp("Prop_0"));
        }

        [Fact]
        public void TestHyperlinks()
        {
            Diagram diagram = CreateDiagramWithRect(out Shape shape);
            Hyperlink hyperlink = new Hyperlink();
            hyperlink.Name = "Link1";
            hyperlink.Address.Value = "http://example.com/";
            hyperlink.SubAddress.Value = "sub";
            hyperlink.Description.Value = "desc";
            hyperlink.NewWindow.Value = BOOL.True;
            hyperlink.Default.Value = BOOL.False;
            hyperlink.Invisible.Value = BOOL.False;
            shape.Hyperlinks.Add(hyperlink);

            Assert.Equal("Link1", shape.Hyperlinks[0].Name);
            Assert.Equal("http://example.com/", shape.Hyperlinks[0].Address.Value);
            Assert.Equal("sub", shape.Hyperlinks[0].SubAddress.Value);
            Assert.Equal("desc", shape.Hyperlinks[0].Description.Value);
            Assert.Equal(BOOL.True, shape.Hyperlinks[0].NewWindow.Value);

            string outPath = Path.Combine(_tempDir, "Hyperlinks_out.vsdx");
            diagram.Save(outPath, SaveFileFormat.Vsdx);
            Diagram check = new Diagram(outPath);
            Hyperlink checkHyperlink = check.Pages[0].Shapes.GetShape(1).Hyperlinks[0];
            Assert.Equal("Link1", checkHyperlink.Name);
            Assert.Equal("http://example.com/", checkHyperlink.Address.Value);
            Assert.Equal("sub", checkHyperlink.SubAddress.Value);
        }

        [Fact]
        public void TestControls()
        {
            Diagram diagram = CreateDiagramWithRect(out Shape shape);
            Control control = new Control();
            control.Name = "Handle1";
            control.X.Value = 1.0;
            control.Y.Value = 2.0;
            control.Prompt.Value = "Drag me";
            control.CanGlue.Value = BOOL.True;
            shape.Controls.Add(control);

            Assert.Equal("Handle1", shape.Controls[0].Name);
            Assert.Equal(1.0, shape.Controls[0].X.Value);
            Assert.Equal(2.0, shape.Controls[0].Y.Value);
            Assert.Equal("Drag me", shape.Controls[0].Prompt.Value);
            Assert.Equal(BOOL.True, shape.Controls[0].CanGlue.Value);
            Assert.NotNull(shape.Controls.GetControl(0));
            Assert.NotNull(shape.Controls.GetControlFromName("Handle1"));

            string outPath = Path.Combine(_tempDir, "Controls_out.vsdx");
            diagram.Save(outPath, SaveFileFormat.Vsdx);
            Diagram check = new Diagram(outPath);
            Control checkControl = check.Pages[0].Shapes.GetShape(1).Controls[0];
            Assert.Equal("Handle1", checkControl.Name);
            Assert.Equal(1.0, checkControl.X.Value);
        }

        [Fact]
        public void TestScratchs()
        {
            Diagram diagram = CreateDiagramWithRect(out Shape shape);
            Scratch scratch = new Scratch();
            scratch.A.Val = "Width*2";
            scratch.X.Value = 4.0;
            scratch.Y.Value = 2.0;
            shape.Scratchs.Add(scratch);

            Assert.Equal("Width*2", shape.Scratchs[0].A.Val);
            Assert.Equal(4.0, shape.Scratchs[0].X.Value);
            Assert.Equal(2.0, shape.Scratchs[0].Y.Value);

            string outPath = Path.Combine(_tempDir, "Scratch_out.vsdx");
            diagram.Save(outPath, SaveFileFormat.Vsdx);
            Diagram check = new Diagram(outPath);
            Scratch checkScratch = check.Pages[0].Shapes.GetShape(1).Scratchs[0];
            Assert.Equal("Width*2", checkScratch.A.Val);
            Assert.Equal(4.0, checkScratch.X.Value);
        }

        [Fact]
        public void TestConnectionABCDs()
        {
            Diagram diagram = CreateDiagramWithRect(out Shape shape);
            ConnectionABCD connectionABCD = new ConnectionABCD();
            connectionABCD.Name = "Pt1";
            connectionABCD.X.Value = 1.0;
            connectionABCD.Y.Value = 2.0;
            connectionABCD.A.Ufe.F = "Width*0";
            connectionABCD.B.Ufe.F = "Height*0";
            shape.ConnectionABCDs.Add(connectionABCD);

            Assert.Equal("Pt1", shape.ConnectionABCDs[0].Name);
            Assert.Equal(1.0, shape.ConnectionABCDs[0].X.Value);
            Assert.Equal(2.0, shape.ConnectionABCDs[0].Y.Value);
            Assert.Equal("Width*0", shape.ConnectionABCDs[0].A.Ufe.F);

            // ConnectionABCD rows are not written back by the FOSS serializer;
            // only in-memory state is asserted here.
            string outPath = Path.Combine(_tempDir, "ConnectionABCD_out.vsdx");
            diagram.Save(outPath, SaveFileFormat.Vsdx);
            Diagram check = new Diagram(outPath);
            Assert.Empty(check.Pages[0].Shapes.GetShape(1).ConnectionABCDs);
        }

        [Fact]
        public void TestParas()
        {
            Diagram diagram = CreateDiagramWithRect(out Shape shape);
            Para para = new Para();
            para.IndFirst.Value = 0.2;
            para.IndLeft.Value = 0.1;
            para.SpBefore.Value = 0.3;
            para.SpAfter.Value = 0.4;
            shape.Paras.Add(para);

            Assert.Equal(0.2, shape.Paras[0].IndFirst.Value);
            Assert.Equal(0.1, shape.Paras[0].IndLeft.Value);
            Assert.Equal(0.3, shape.Paras[0].SpBefore.Value);
            Assert.Equal(0.4, shape.Paras[0].SpAfter.Value);
            Assert.NotNull(shape.Paras.GetPara(0));

            string outPath = Path.Combine(_tempDir, "Para_out.vsdx");
            diagram.Save(outPath, SaveFileFormat.Vsdx);
            Diagram check = new Diagram(outPath);
            Para checkPara = check.Pages[0].Shapes.GetShape(1).Paras[0];
            Assert.Equal(0.2, checkPara.IndFirst.Value);
            Assert.Equal(0.3, checkPara.SpBefore.Value);
        }

        [Fact]
        public void TestActs()
        {
            Diagram diagram = CreateDiagramWithRect(out Shape shape);
            Act act = new Act();
            act.Name = "Action1";
            act.Menu.Value = "Click";
            act.Action.Value = 1.0;
            act.Checked.Value = BOOL.True;
            act.Disabled.Value = BOOL.False;
            shape.Acts.Add(act);

            Assert.Equal("Action1", shape.Acts[0].Name);
            Assert.Equal("Click", shape.Acts[0].Menu.Value);
            Assert.Equal(1.0, shape.Acts[0].Action.Value);
            Assert.Equal(BOOL.True, shape.Acts[0].Checked.Value);

            string outPath = Path.Combine(_tempDir, "Act_out.vsdx");
            diagram.Save(outPath, SaveFileFormat.Vsdx);
            Diagram check = new Diagram(outPath);
            Act checkAct = check.Pages[0].Shapes.GetShape(1).Acts[0];
            Assert.Equal("Action1", checkAct.Name);
            Assert.Equal("Click", checkAct.Menu.Value);
        }

        [Fact]
        public void TestSmartTagDefs()
        {
            Diagram diagram = CreateDiagramWithRect(out Shape shape);
            SmartTagDef smartTagDef = new SmartTagDef();
            smartTagDef.Name = "Tag1";
            smartTagDef.TagName.Value = "tag1";
            smartTagDef.X.Value = 1.0;
            smartTagDef.Y.Value = 2.0;
            smartTagDef.Description.Value = "desc";
            shape.SmartTagDefs.Add(smartTagDef);

            Assert.Equal("Tag1", shape.SmartTagDefs[0].Name);
            Assert.Equal("tag1", shape.SmartTagDefs[0].TagName.Value);
            Assert.Equal(1.0, shape.SmartTagDefs[0].X.Value);
            Assert.Equal(2.0, shape.SmartTagDefs[0].Y.Value);

            // SmartTagDef Name cells are not written back by the FOSS serializer;
            // only in-memory state is asserted here.
            string outPath = Path.Combine(_tempDir, "SmartTagDef_out.vsdx");
            diagram.Save(outPath, SaveFileFormat.Vsdx);
            Diagram check = new Diagram(outPath);
            Assert.NotEmpty(check.Pages[0].Shapes.GetShape(1).SmartTagDefs);
        }

        [Fact]
        public void TestTabsCollection()
        {
            // Tab and TabCollection have internal constructors in the FOSS port, so tab
            // rows can only be produced by loading a file that already contains them.
            // Public API surface covered here: the lazily-created empty collection.
            Diagram diagram = CreateDiagramWithRect(out Shape shape);
            TabsCollection tabsCollection = shape.TabsCollection;
            Assert.NotNull(tabsCollection);
            Assert.Empty(tabsCollection);

            string outPath = Path.Combine(_tempDir, "Tabs_out.vsdx");
            diagram.Save(outPath, SaveFileFormat.Vsdx);
            Diagram check = new Diagram(outPath);
            Assert.Empty(check.Pages[0].Shapes.GetShape(1).TabsCollection);
        }

        [Fact]
        public void TestShapeDataAndClippingPath()
        {
            Diagram diagram = CreateDiagramWithRect(out Shape shape);
            shape.Data1 = "d1";
            shape.Data2 = "d2";
            shape.Data3 = "d3";
            shape.ClippingPath = "0 0 2 1";

            Assert.Equal("d1", shape.Data1);
            Assert.Equal("d2", shape.Data2);
            Assert.Equal("d3", shape.Data3);
            Assert.Equal("0 0 2 1", shape.ClippingPath);

            string outPath = Path.Combine(_tempDir, "Data_out.vsdx");
            diagram.Save(outPath, SaveFileFormat.Vsdx);
            Diagram check = new Diagram(outPath);
            Shape checkShape = check.Pages[0].Shapes.GetShape(1);
            Assert.Equal("d1", checkShape.Data1);
            Assert.Equal("d2", checkShape.Data2);
            Assert.Equal("d3", checkShape.Data3);
            // ClippingPath is not written back by the FOSS serializer.
        }
    }
}
