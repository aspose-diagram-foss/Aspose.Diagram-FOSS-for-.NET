using static System.Net.Mime.MediaTypeNames;

namespace Aspose.Diagram.FOSS.Tests
{
    public class TestDiagram
    {
        private readonly string _tempDir;

        public TestDiagram()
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
        public void TestCreateDiagram()
        {
            var path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "testdata", "Basic Shapes.vssx");
            // Create a new diagram with master file path
            Diagram diagram = new Diagram(path);

            // Add a new rectangle shape
            long shapeId = diagram.AddShape(4.25, 5.5, 2, 1, @"Rectangle", 0);
            Shape shape = diagram.Pages[0].Shapes.GetShape(shapeId);
            shape.Text.Value.Add(new Txt(@"Rectangle text."));

            // Add a new star shape
            shapeId = diagram.AddShape(2.0, 5.5, 2, 2, @"Star 7", 0);
            shape = diagram.Pages[0].Shapes.GetShape(shapeId);
            shape.Text.Value.Add(new Txt(@"Star text."));

            // Add a new hexagon shape
            shapeId = diagram.AddShape(7.0, 5.5, 2, 2, @"Hexagon", 0);
            shape = diagram.Pages[0].Shapes.GetShape(shapeId);
            shape.Text.Value.Add(new Txt(@"Hexagon text."));

            // Save the new diagram
            diagram.Save(Path.Combine(_tempDir, "CreatingDiagramWithAspose_out.vsdx"), SaveFileFormat.Vsdx);

            Diagram diagramCheck = new Diagram(Path.Combine(_tempDir, "CreatingDiagramWithAspose_out.vsdx"), LoadFileFormat.Vsdx);
            Assert.Equal(3, diagramCheck.Pages[0].Shapes.Count);

        }

        [Fact]
        public void TestAccessAccessingDocumentProperties()
        {
            var path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "testdata", "simple.vsdx");
            // Load test vsdx file
            Diagram diagram = new Diagram(path);

            //// Display Visio version and document modification time at different stages 
            Console.WriteLine("Visio Instance Version : " + diagram.Version);
            Console.WriteLine("Full Build Number Created : " + diagram.DocumentProps.BuildNumberCreated);
            Console.WriteLine("Full Build Number Edited : " + diagram.DocumentProps.BuildNumberEdited);
            Console.WriteLine("Date Created : " + diagram.DocumentProps.TimeCreated);
            Console.WriteLine("Date Last Edited : " + diagram.DocumentProps.TimeEdited);
            Console.WriteLine("Date Last Printed : " + diagram.DocumentProps.TimePrinted);
            Console.WriteLine("Date Last Saved : " + diagram.DocumentProps.TimeSaved);
            Console.WriteLine("CustomProps Length " + diagram.DocumentProps.CustomProps.Count);
        }
    }
}