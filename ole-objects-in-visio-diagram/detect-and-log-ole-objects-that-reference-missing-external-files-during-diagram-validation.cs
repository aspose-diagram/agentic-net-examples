using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate through all pages
                foreach (Aspose.Diagram.Page page in diagram.Pages)
                {
                    // Iterate through all shapes on the page
                    foreach (Aspose.Diagram.Shape shape in page.Shapes)
                    {
                        // Skip deleted shapes
                        if (shape.Del == BOOL.True)
                            continue;

                        // Check if the shape contains foreign (OLE) data
                        if (shape.ForeignData != null && shape.ForeignData.ObjectData != null && shape.ForeignData.ObjectData.Length > 0)
                        {
                            // Attempt to get the source file reference (if any)
                            string sourcePath = shape.ForeignData.ObjectSourceFullName;

                            // If a source path is defined, verify the external file exists
                            if (!string.IsNullOrEmpty(sourcePath) && !File.Exists(sourcePath))
                            {
                                // Log missing OLE reference details
                                Console.WriteLine($"Missing OLE reference detected:");
                                Console.WriteLine($"  Page ID: {page.ID}");
                                Console.WriteLine($"  Shape ID: {shape.ID}");
                                Console.WriteLine($"  Expected file: {sourcePath}");
                            }
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            // Log any errors that occur during processing
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}