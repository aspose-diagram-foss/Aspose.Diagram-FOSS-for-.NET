

using System.Drawing;

namespace Aspose.Diagram.FOSS.Tests
{
    /// <summary>
    /// Tests covering Page drawing, text and comment creation: DrawLine, DrawRectangle,
    /// DrawOwal, DrawPolyline, DrawBezier, DrawSpline, AddText and AddComment.
    /// </summary>
    public class PageDrawTests
    {
        private readonly string _tempDir;

        public PageDrawTests()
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
        public void TestDrawLine()
        {
            Diagram diagram = new Diagram();
            Page page = diagram.Pages[0];
            // 3-4-5 triangle: width = sqrt(4^2 + 3^2) = 5
            long id = page.DrawLine(1.0, 1.0, 5.0, 4.0);
            Shape shape = page.Shapes.GetShape(id);

            Assert.True(shape.OneD);
            Assert.Equal(5.0, shape.XForm.Width.Value);
            Assert.Equal(0.0, shape.XForm.Height.Value);
            Assert.Equal(3.0, shape.XForm.PinX.Value);
            Assert.Equal(2.5, shape.XForm.PinY.Value);
            Assert.Equal(Math.Atan2(3, 4), shape.XForm.Angle.Value, 10);
            Assert.Equal(5.0, shape.XForm1D.BeginX.Value);
            Assert.Equal(1.0, shape.XForm1D.BeginY.Value);
            Assert.Equal(1.0, shape.XForm1D.EndX.Value);
            Assert.Equal(4.0, shape.XForm1D.EndY.Value);
            Assert.Equal(id.ToString(), shape.NameU);

            // MoveTo + LineTo with Width-based formulas
            Assert.Equal(2, shape.Geoms[0].CoordinateCol.Count);
            Assert.IsType<MoveTo>(shape.Geoms[0].CoordinateCol[0]);
            Assert.IsType<LineTo>(shape.Geoms[0].CoordinateCol[1]);
            Assert.Equal("Width*0", ((MoveTo)shape.Geoms[0].CoordinateCol[0]).X.Ufe.F);
            Assert.Equal("Width*1", ((LineTo)shape.Geoms[0].CoordinateCol[1]).X.Ufe.F);
        }

        [Fact]
        public void TestDrawRectangle()
        {
            Diagram diagram = new Diagram();
            Page page = diagram.Pages[0];
            long id = page.DrawRectangle(1.0, 1.0, 5.0, 3.0);
            Shape shape = page.Shapes.GetShape(id);

            Assert.Equal(4.0, shape.XForm.Width.Value);
            Assert.Equal(2.0, shape.XForm.Height.Value);
            Assert.Equal(3.0, shape.XForm.PinX.Value);
            Assert.Equal(2.0, shape.XForm.PinY.Value);
            Assert.Equal("Width*0.5", shape.XForm.LocPinX.Ufe.F);
            Assert.Equal("Height*0.5", shape.XForm.LocPinY.Ufe.F);
            Assert.Equal(id.ToString(), shape.NameU);

            // RelMoveTo + 4 RelLineTo (AddRectangle uses relative rows)
            Assert.Equal(5, shape.Geoms[0].CoordinateCol.Count);
            Assert.IsType<RelMoveTo>(shape.Geoms[0].CoordinateCol[0]);
            Assert.IsType<RelLineTo>(shape.Geoms[0].CoordinateCol[1]);
            Assert.IsType<RelLineTo>(shape.Geoms[0].CoordinateCol[4]);
        }

        [Fact]
        public void TestDrawOwal()
        {
            Diagram diagram = new Diagram();
            Page page = diagram.Pages[0];
            long id = page.DrawOwal(1.0, 1.0, 5.0, 3.0);
            Shape shape = page.Shapes.GetShape(id);

            Assert.Equal(4.0, shape.XForm.Width.Value);
            Assert.Equal(2.0, shape.XForm.Height.Value);
            Assert.Equal(3.0, shape.XForm.PinX.Value);
            Assert.Equal(2.0, shape.XForm.PinY.Value);
            Assert.Equal(2.0, shape.XForm.LocPinX.Value);
            Assert.Equal(1.0, shape.XForm.LocPinY.Value);

            Assert.Contains(shape.Geoms[0].CoordinateCol, c => c is Ellipse);
        }

        [Fact]
        public void TestDrawLineWithPointsArray()
        {
            Diagram diagram = new Diagram();
            Page page = diagram.Pages[0];
            double[] xy = { 0, 0, 1, 1, 2, 0 };
            long id = page.DrawLine(1.0, 2.0, 2.0, 1.0, xy);
            Shape shape = page.Shapes.GetShape(id);

            Assert.Equal(2.0, shape.XForm.Width.Value);
            Assert.Equal(1.0, shape.XForm.Height.Value);
            Assert.Equal(1.0, shape.XForm.PinX.Value);
            Assert.Equal(2.0, shape.XForm.PinY.Value);

            // MoveTo + 2 LineTo
            Assert.Equal(3, shape.Geoms[0].CoordinateCol.Count);
            Assert.IsType<MoveTo>(shape.Geoms[0].CoordinateCol[0]);
            Assert.IsType<LineTo>(shape.Geoms[0].CoordinateCol[1]);
            Assert.IsType<LineTo>(shape.Geoms[0].CoordinateCol[2]);
        }

        [Fact]
        public void TestDrawLineWithPoints()
        {
            Diagram diagram = new Diagram();
            Page page = diagram.Pages[0];
            PointF[] points =
            {
                new PointF(0, 0), new PointF(2, 0), new PointF(2, 2), new PointF(0, 2)
            };
            long id = page.DrawLine(3.0, 3.0, 2.0, 2.0, points);
            Shape shape = page.Shapes.GetShape(id);

            Assert.Equal(2.0, shape.XForm.Width.Value);
            Assert.Equal(2.0, shape.XForm.Height.Value);
            Assert.Equal(3.0, shape.XForm.PinX.Value);
            Assert.Equal(3.0, shape.XForm.PinY.Value);

            // MoveTo + 3 LineTo
            Assert.Equal(4, shape.Geoms[0].CoordinateCol.Count);
            Assert.IsType<LineTo>(shape.Geoms[0].CoordinateCol[3]);
        }

        [Fact]
        public void TestDrawPolyline()
        {
            Diagram diagram = new Diagram();
            Page page = diagram.Pages[0];
            double[] xy = { 0, 0, 1, 2, 3, 0 };
            long id = page.DrawPolyline(xy);
            Shape shape = page.Shapes.GetShape(id);

            Assert.Equal(3.0, shape.XForm.Width.Value);
            Assert.Equal(2.0, shape.XForm.Height.Value);
            Assert.Equal(0.0, shape.XForm.PinX.Value);
            Assert.Equal(0.0, shape.XForm.PinY.Value);

            Assert.Contains(shape.Geoms[0].CoordinateCol, c => c is MoveTo);
            Assert.Contains(shape.Geoms[0].CoordinateCol, c => c is PolylineTo);
        }

        [Fact]
        public void TestDrawBezier()
        {
            Diagram diagram = new Diagram();
            Page page = diagram.Pages[0];
            PointF[] points =
            {
                new PointF(0, 0), new PointF(1, 4), new PointF(3, 4), new PointF(4, 0)
            };
            long id = page.DrawBezier(2.0, 2.0, 4.0, 4.0, points);
            Shape shape = page.Shapes.GetShape(id);

            Assert.Equal(4.0, shape.XForm.Width.Value);
            Assert.Equal(4.0, shape.XForm.Height.Value);
            Assert.Contains(shape.Geoms[0].CoordinateCol, c => c is MoveTo);
            Assert.Contains(shape.Geoms[0].CoordinateCol, c => c is RelCubBezTo);

            // Fewer than 3 points must throw
            Assert.Throws<DiagramException>(() => page.DrawBezier(0, 0, 1, 1, new PointF[] { new PointF(0, 0), new PointF(1, 1) }));
        }

        [Fact]
        public void TestDrawSpline()
        {
            Diagram diagram = new Diagram();
            Page page = diagram.Pages[0];
            PointF[] points =
            {
                new PointF(0, 0), new PointF(2, 4), new PointF(4, 0)
            };
            long id = page.DrawSpline(2.0, 2.0, 4.0, 4.0, points);
            Shape shape = page.Shapes.GetShape(id);

            Assert.Contains(shape.Geoms[0].CoordinateCol, c => c is SplineStart);
            Assert.Contains(shape.Geoms[0].CoordinateCol, c => c is SplineKnot);
        }

        [Fact]
        public void TestAddText()
        {
            Diagram diagram = new Diagram();
            Page page = diagram.Pages[0];
            Shape shape = page.AddText(2.0, 3.0, 4.0, 2.0, "Hello", "Arial", "#ff0000", 12.0);

            Assert.Equal(TypeValue.Shape, shape.Type);
            Assert.Equal(4.0, shape.XForm.Width.Value);
            Assert.Equal(2.0, shape.XForm.Height.Value);
            Assert.Equal(2.0, shape.XForm.PinX.Value);
            Assert.Equal(3.0, shape.XForm.PinY.Value);
            Assert.Equal(2.0, shape.XForm.LocPinX.Value);
            Assert.Equal(1.0, shape.XForm.LocPinY.Value);
            Assert.Equal(0.0, shape.XForm.Angle.Value);
            Assert.Equal("Hello", ((Txt)shape.Text.Value[0]).Text);
            Assert.Equal("0", shape.Line.LineColor.Value);
            Assert.Equal((LinePatternValue)0, shape.Line.LinePattern.Value);
            Assert.Equal("#ffffff", shape.Fill.FillForegnd.Value);
            Assert.Equal("#000000", shape.Fill.FillBkgnd.Value);
            Assert.Equal(1, shape.Fill.FillPattern.Value);
            Assert.Equal("#000000", shape.Fill.ShdwForegnd.Value);
            Assert.Equal("#ffffff", shape.Fill.ShdwBkgnd.Value);
            Assert.Equal(0, shape.Fill.ShdwPattern.Value);
            Assert.Equal(1.0, shape.Fill.FillForegndTrans.Value);
            Assert.Single(shape.Chars);
            Assert.Equal("Arial", shape.Chars[0].FontName.Value);
            Assert.Equal("#ff0000", shape.Chars[0].Color.Value);
            Assert.Equal(12.0, shape.Chars[0].Size.Value);
        }

        [Fact]
        public void TestAddTextDefaultFormatting()
        {
            Diagram diagram = new Diagram();
            Page page = diagram.Pages[0];
            Shape shape = page.AddText(1.0, 1.0, 2.0, 1.0, "Plain");

            Assert.Equal("Plain", ((Txt)shape.Text.Value[0]).Text);
            Assert.Empty(shape.Chars);
            Assert.Equal(1.0, shape.XForm.LocPinX.Value);
            Assert.Equal(0.5, shape.XForm.LocPinY.Value);
        }

        [Fact]
        public void TestAddCommentById()
        {
            Diagram diagram = new Diagram();
            Page page = diagram.Pages[0];
            long rectId = page.DrawRectangle(0, 0, 1, 1);
            page.AddComment(rectId, "a comment");

            Assert.Single(page.PageSheet.Annotations);
            Annotation annotation = page.PageSheet.Annotations[0];
            Assert.Equal("a comment", annotation.Comment.Value);
            Assert.Equal((int)rectId, annotation.ShapeID);
            Assert.Equal(0, annotation.IX);
            Assert.Equal(1033, annotation.LangID.Value);
            Assert.Equal(0, annotation.MarkerIndex.Value);
            Assert.Equal(1, annotation.ReviewerID.Value);
            Assert.NotEqual(default(DateTime), annotation.Date.Value);

            Assert.Single(diagram.DocumentSheet.Reviewers);
            Assert.Equal(1, diagram.DocumentSheet.Reviewers[0].ReviewerID.Value);
        }

        [Fact]
        public void TestAddCommentByShape()
        {
            Diagram diagram = new Diagram();
            Page page = diagram.Pages[0];
            long rectId = page.DrawRectangle(0, 0, 1, 1);
            Shape shape = page.Shapes.GetShape(rectId);
            page.AddComment(shape, "c2");

            Assert.Equal(1, page.PageSheet.Annotations.Count);
            Assert.Equal("c2", page.PageSheet.Annotations[0].Comment.Value);
            Assert.Equal((int)rectId, page.PageSheet.Annotations[0].ShapeID);
        }

        [Fact]
        public void TestAddCommentAtCoordinates()
        {
            Diagram diagram = new Diagram();
            Page page = diagram.Pages[0];
            page.AddComment(2.5, 3.5, "pinned comment");

            Assert.Single(page.PageSheet.Annotations);
            Annotation annotation = page.PageSheet.Annotations[0];
            Assert.Equal(2.5, annotation.X.Value);
            Assert.Equal(3.5, annotation.Y.Value);
            Assert.Equal("pinned comment", annotation.Comment.Value);
            Assert.Equal(1, annotation.ReviewerID.Value);
            Assert.Equal(1033, annotation.LangID.Value);
        }

        [Fact]
        public void TestAddTextAndCommentsPersistAfterSaveReload()
        {
            Diagram diagram = new Diagram();
            Page page = diagram.Pages[0];
            long rectId = page.DrawRectangle(0, 0, 4, 2);
            page.AddComment(rectId, "rect comment");
            page.AddComment(2.0, 1.0, "free comment");
            Shape textShape = page.AddText(1.0, 5.0, 2.0, 1.0, "Caption");

            string outPath = Path.Combine(_tempDir, "Comments_out.vsdx");
            diagram.Save(outPath, SaveFileFormat.Vsdx);

            Diagram check = new Diagram(outPath, LoadFileFormat.Vsdx);
            Page checkPage = check.Pages[0];
            // Comments are annotations on the page sheet, not shapes: rectangle + text = 2 shapes.
            Assert.Equal(2, checkPage.Shapes.Count);
            Assert.Equal(2, checkPage.PageSheet.Annotations.Count);
            Assert.Equal("rect comment", checkPage.PageSheet.Annotations[0].Comment.Value);
            Assert.Equal((int)rectId, checkPage.PageSheet.Annotations[0].ShapeID);
            Assert.Equal("free comment", checkPage.PageSheet.Annotations[1].Comment.Value);
            // X/Y pin cells of an annotation are not written back by the FOSS serializer.
            Assert.Equal("Caption", ((Txt)checkPage.Shapes.GetShape(textShape.ID).Text.Value[0]).Text);
        }

        [Fact]
        public void TestDrawShapesPersistAfterSaveReload()
        {
            Diagram diagram = new Diagram();
            Page page = diagram.Pages[0];
            long lineId = page.DrawLine(0, 0, 10, 0);
            long rectId = page.DrawRectangle(0, 0, 4, 2);
            long owalId = page.DrawOwal(0, 0, 4, 2);
            long polylineId = page.DrawPolyline(new double[] { 0, 0, 2, 2, 4, 0 });
            long bezierId = page.DrawBezier(0, 0, 4, 4,
                new PointF[] { new PointF(0, 0), new PointF(1, 4), new PointF(3, 4), new PointF(4, 0) });
            long splineId = page.DrawSpline(0, 0, 4, 4,
                new PointF[] { new PointF(0, 0), new PointF(2, 4), new PointF(4, 0) });
            page.AddText(1, 1, 2, 1, "Text");
            Assert.Equal(7, page.Shapes.Count);

            string outPath = Path.Combine(_tempDir, "Draw_out.vsdx");
            diagram.Save(outPath, SaveFileFormat.Vsdx);

            Diagram check = new Diagram(outPath, LoadFileFormat.Vsdx);
            Assert.Equal(7, check.Pages[0].Shapes.Count);
            Assert.Equal(10.0, check.Pages[0].Shapes.GetShape(lineId).XForm.Width.Value);
            Assert.Equal(4.0, check.Pages[0].Shapes.GetShape(rectId).XForm.Width.Value);
            Assert.Contains(check.Pages[0].Shapes.GetShape(owalId).Geoms[0].CoordinateCol, c => c is Ellipse);
            Assert.Contains(check.Pages[0].Shapes.GetShape(bezierId).Geoms[0].CoordinateCol, c => c is RelCubBezTo);
            Assert.Contains(check.Pages[0].Shapes.GetShape(splineId).Geoms[0].CoordinateCol, c => c is SplineKnot);
            Assert.Contains(check.Pages[0].Shapes.GetShape(polylineId).Geoms[0].CoordinateCol, c => c is PolylineTo);
        }
    }
}
