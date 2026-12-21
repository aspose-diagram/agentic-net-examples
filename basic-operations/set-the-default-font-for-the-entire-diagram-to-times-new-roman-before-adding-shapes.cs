using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Output file path
        string outputPath = "output.vsdx";

        // Set the default font for the entire diagram before any diagram operations
        try
        {
            // This config will be used for any text rendering where the font is not explicitly set
            FontConfigs.DefaultFontName = "Times New Roman";
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to configure default font: {ex.Message}");
            return;
        }

        // Create a new diagram and add a shape using the default font
        try
        {
            using (Diagram diagram = new Diagram())
            {
                // Add a drawing window (new diagrams have no windows by default)
                Window window = new Window
                {
                    WindowType = WindowTypeValue.Drawing,
                    WindowState = WindowStateValue.Maximized,
                    WindowWidth = 1100,
                    WindowHeight = 700
                };
                diagram.Windows.Add(window);

                // Add a blank page to the diagram
                Page page = new Page();
                diagram.Pages.Add(page);

                // Add a rectangle shape to the page (master name "Rectangle")
                // Parameters: pinX, pinY, width, height, master name, isCalculate (bool)
                long shapeId = page.AddShape(2.0, 2.0, 1.0, 1.0, "Rectangle", false);
                Shape shape = page.Shapes.GetShape(shapeId);

                // Add some sample text to the shape; it will inherit the default font
                shape.Text.Value.Clear();
                shape.Text.Value.Add(new Txt("Sample Text"));

                // Save the diagram with the default font applied
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
            return;
        }
    }
}