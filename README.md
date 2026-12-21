# Aspose.Diagram-FOSS-for-.NET

Aspose.Diagram FOSS for .NET is an MIT-licensed Microsoft Visio library for .NET. It provides an Aspose.Diagram-style API for creating, loading, editing, and saving Visio .vsdx formats.Developers can create diagrams from scratch as well as easily load existing files and manipulate the elements of the diagram.


## Highlights

- Aspose.Diagram-compatible API surface for common VSDX scenarios
- `.vsdx` load/save from file paths and streams
- Read the properties of different objects of the diagram
- Manipulate Visio document properties
- Get all Props value for a Shape
- Support of drawing Polyline and Bezier shapes

## Installation

```bash
dotnet add package Aspose.Diagram.FOSS --version 26.12.0
```

## Product Links

- Open-source product page: <https://products.aspose.org/diagram>
- Aspose.Diagram product page: <https://products.aspose.com/diagram>

## Quick start

### Create a new diagram with master file, then save to vsdx format

C#:

```csharp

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
```

### Load vsdx file and print document properties

```csharp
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
```

## Building and testing

- open `Aspose.Diagram.FOSS.sln` (Visual Studio) and run the xUnit
  suite in `tests/`.


See [`AGENTS.md`](AGENTS.md) for AI coding agents

## License

MIT. See [LICENSE](https://github.com/aspose-diagram-foss/Aspose.Diagram-FOSS-for-.NET/blob/master/LICENSE).

## Support

- Issues: <https://github.com/aspose-diagram-foss/Aspose.Diagram-FOSS-for-.NET/issues>
