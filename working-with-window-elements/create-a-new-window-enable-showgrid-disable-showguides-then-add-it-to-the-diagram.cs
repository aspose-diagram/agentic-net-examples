using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Output file path for the resulting diagram
        string outputPath = "output.vsdx";

        try
        {
            // Create a new empty diagram inside a using block
            using (Diagram diagram = new Diagram())
            {
                // Create a new Window instance
                Window window = new Window();

                // Enable the grid display in the window
                window.ShowGrid = BOOL.True;

                // Disable the guides display in the window
                window.ShowGuides = BOOL.False;

                // Add the configured window to the diagram's window collection
                diagram.Windows.Add(window);

                // Save the diagram to a VSDX file
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }

            Console.WriteLine($"Diagram saved successfully to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Write any errors to the error output stream
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}