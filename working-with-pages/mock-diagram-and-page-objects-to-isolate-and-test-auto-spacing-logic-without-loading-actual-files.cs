using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.AutoLayout;

class Program
{
    static void Main(string[] args)
    {
        try
        {
            // Create a mock diagram to test auto-spacing without loading a file.
            MockDiagram mockDiagram = new MockDiagram();

            // Add a page to the mock diagram.
            MockPage mockPage = mockDiagram.AddPage();

            // Add shapes with overlapping positions.
            mockPage.AddShape(1.0, 1.0, 2.0, 2.0);
            mockPage.AddShape(1.5, 1.2, 2.0, 2.0);
            mockPage.AddShape(1.2, 1.8, 2.0, 2.0);

            // Display positions before auto-spacing.
            Console.WriteLine("Positions before auto-spacing:");
            foreach (MockShape shape in mockPage.Shapes)
            {
                Console.WriteLine($"Shape Id={shape.Id}, X={shape.PinX}, Y={shape.PinY}");
            }

            // Configure auto-space options.
            AutoSpaceOptions options = new AutoSpaceOptions();
            options.DistanceInHorizontal = 0.5;
            options.DistanceInVertical = 0.5;

            // Perform auto-spacing on the mock page.
            mockPage.AutoSpaceShapes(options);

            // Display positions after auto-spacing.
            Console.WriteLine("\nPositions after auto-spacing:");
            foreach (MockShape shape in mockPage.Shapes)
            {
                Console.WriteLine($"Shape Id={shape.Id}, X={shape.PinX}, Y={shape.PinY}");
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error stream.
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}

// Mock representation of a Diagram.
class MockDiagram
{
    public System.Collections.Generic.List<MockPage> Pages { get; } = new System.Collections.Generic.List<MockPage>();

    // Adds a new page to the mock diagram.
    public MockPage AddPage()
    {
        MockPage page = new MockPage();
        Pages.Add(page);
        return page;
    }
}

// Mock representation of a Page.
class MockPage
{
    public System.Collections.Generic.List<MockShape> Shapes { get; } = new System.Collections.Generic.List<MockShape>();
    private long _nextShapeId = 1;

    // Adds a shape to the page and returns the created mock shape.
    public MockShape AddShape(double pinX, double pinY, double width, double height)
    {
        MockShape shape = new MockShape
        {
            Id = _nextShapeId++,
            PinX = pinX,
            PinY = pinY,
            Width = width,
            Height = height
        };
        Shapes.Add(shape);
        return shape;
    }

    // Simulates the Aspose auto-spacing algorithm.
    public void AutoSpaceShapes(AutoSpaceOptions options)
    {
        // Simple horizontal spacing: sort by current X and apply horizontal distance.
        Shapes.Sort((a, b) => a.PinX.CompareTo(b.PinX));
        double currentX = Shapes.Count > 0 ? Shapes[0].PinX : 0.0;
        foreach (MockShape shape in Shapes)
        {
            shape.PinX = currentX;
            currentX += shape.Width + options.DistanceInHorizontal;
        }

        // Simple vertical spacing: sort by current Y and apply vertical distance.
        Shapes.Sort((a, b) => a.PinY.CompareTo(b.PinY));
        double currentY = Shapes.Count > 0 ? Shapes[0].PinY : 0.0;
        foreach (MockShape shape in Shapes)
        {
            shape.PinY = currentY;
            currentY += shape.Height + options.DistanceInVertical;
        }
    }
}

// Mock representation of a Shape.
class MockShape
{
    public long Id { get; set; }
    public double PinX { get; set; }
    public double PinY { get; set; }
    public double Width { get; set; }
    public double Height { get; set; }
}