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

        try
        {
            // Create a new empty diagram
            using (Diagram diagram = new Diagram())
            {
                // Ensure the diagram has at least one window (required for saving)
                if (diagram.Windows.Count == 0)
                {
                    Window window = new Window();
                    window.WindowType = WindowTypeValue.Drawing;
                    window.WindowState = WindowStateValue.Maximized;
                    window.WindowWidth = 1100;
                    window.WindowHeight = 700;
                    diagram.Windows.Add(window);
                }

                // Get the active page (the default page)
                Page page = diagram.ActivePage;

                // Define text shape parameters
                double pinX = 2.0;      // X coordinate
                double pinY = 3.0;      // Y coordinate
                double width = 2.0;     // Width of the text shape
                double height = 1.0;    // Height of the text shape
                string text = "Sample Text";

                // Add a text shape to the page
                Shape textShape = page.AddText(pinX, pinY, width, height, text);

                // Save the diagram to a VSDX file
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}