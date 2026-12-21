using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Define output file path.
        string outputPath = "output.vsdx";

        try
        {
            // Create a new empty diagram.
            using (Diagram diagram = new Diagram())
            {
                // Add a window to the diagram (required for a non‑empty diagram).
                Window window = new Window();
                window.WindowType = WindowTypeValue.Drawing;
                window.WindowState = WindowStateValue.Maximized;
                window.WindowWidth = 1100;
                window.WindowHeight = 700;
                diagram.Windows.Add(window);

                // Add a new blank page to the diagram.
                Page newPage = new Page();
                diagram.Pages.Add(newPage);

                // Save the diagram with the newly added page.
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }

            Console.WriteLine($"Diagram saved successfully to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}