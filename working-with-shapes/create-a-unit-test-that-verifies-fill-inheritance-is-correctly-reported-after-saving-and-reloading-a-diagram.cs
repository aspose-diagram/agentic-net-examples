using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input and output file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Guard for input file existence (if it were used)
        if (File.Exists(inputPath) == false && File.Exists(outputPath) == false)
        {
            // No existing input required for this test; continue to create a new diagram.
        }

        try
        {
            // Create a new empty diagram
            using (Diagram diagram = new Diagram())
            {
                // Add a window because a new diagram has none
                Window window = new Window();
                window.WindowType = WindowTypeValue.Drawing;
                window.WindowState = WindowStateValue.Maximized;
                window.WindowWidth = 1100;
                window.WindowHeight = 700;
                diagram.Windows.Add(window);

                // Add a page to the diagram
                Page page = new Page();
                page.Name = "Page-1";
                page.ID = diagram.Pages.Count > 0 ? diagram.Pages[diagram.Pages.Count - 1].ID + 1 : 1;
                diagram.Pages.Add(page);

                // Add a rectangle shape to the page (returns a shape ID)
                long shapeId = page.AddShape(1, 1, 2, 2, "Rectangle");
                Shape shape = page.Shapes.GetShape(shapeId);

                // Enable fill inheritance for the shape
                shape.Fill.FillForegnd.Ufe.F = "INHERITED()";

                // Save the diagram to a file
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }

            // Reload the saved diagram
            using (Diagram loadedDiagram = new Diagram(outputPath))
            {
                // Retrieve the same page and shape by ID
                Page loadedPage = loadedDiagram.Pages.GetPage("Page-1");
                // Assuming the shape ID is still the first shape added (ID 1)
                Shape loadedShape = loadedPage.Shapes.GetShape(1);

                // Verify that the fill inheritance is reported correctly
                string inheritedFill = loadedShape.InheritFill.FillForegnd.Value;
                string actualFill = loadedShape.Fill.FillForegnd.Value;

                if (inheritedFill != actualFill)
                {
                    throw new Exception("Fill inheritance verification failed: inherited fill does not match actual fill.");
                }

                Console.WriteLine("Fill inheritance verification succeeded.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}