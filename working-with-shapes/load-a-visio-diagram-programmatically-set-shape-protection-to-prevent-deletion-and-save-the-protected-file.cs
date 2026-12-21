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

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Iterate through all pages and shapes to set deletion protection
            foreach (Page page in diagram.Pages)
            {
                // Ensure the page has shapes
                if (page.Shapes == null) continue;

                foreach (Shape shape in page.Shapes)
                {
                    // Protect the shape from being deleted
                    shape.Protection.LockDelete.Value = BOOL.True;
                }
            }

            // Save the protected diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}