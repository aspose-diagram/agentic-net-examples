using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file
        string inputPath = "input.vsdx";
        // Output Visio file after modification
        string outputPath = "output.vsdx";
        // Output PNG to observe rendering
        string outputImagePath = "output.png";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block (Diagram implements IDisposable)
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Work with the first page
                Page page = diagram.Pages[0];

                // Find the first connector shape (OneD == true)
                Shape connector = null;
                foreach (Shape shape in page.Shapes)
                {
                    // shape.OneD is a native bool, not BOOL
                    if (shape.OneD)
                    {
                        connector = shape;
                        break;
                    }
                }

                if (connector == null)
                {
                    Console.Error.WriteLine("No connector shape found in the diagram.");
                    return;
                }

                // Change connector appearance to curved lines
                connector.SetConnectorsType(ConnectorsTypeValue.CurvedLines);

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);

                // Export the whole diagram to PNG to observe the curved rendering
                ImageSaveOptions imgOptions = new ImageSaveOptions(SaveFileFormat.Png);
                diagram.Save(outputImagePath, imgOptions);
            }

            Console.WriteLine("Connector style changed to curved. Files saved successfully.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}