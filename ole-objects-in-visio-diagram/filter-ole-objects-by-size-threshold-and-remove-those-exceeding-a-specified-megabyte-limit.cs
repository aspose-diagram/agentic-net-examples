using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // Output Visio file path
        string outputPath = "output.vsdx";
        // Size limit in megabytes (shapes larger than this will be removed)
        double sizeLimitMb = 1.0;

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram
            Diagram diagram = new Diagram(inputPath);

            // Convert size limit to bytes
            long sizeLimitBytes = (long)(sizeLimitMb * 1024 * 1024);

            // Iterate through all pages
            foreach (Page page in diagram.Pages)
            {
                // Collect shapes that exceed the size limit
                List<Shape> shapesToRemove = new List<Shape>();

                // Iterate through shapes on the page
                foreach (Shape shape in page.Shapes)
                {
                    // Check if the shape contains foreign (OLE) data
                    if (shape.ForeignData != null && shape.ForeignData.ObjectData != null)
                    {
                        // Determine the size of the OLE object
                        long oleSize = shape.ForeignData.ObjectData.Length;

                        // If the OLE object exceeds the threshold, mark for removal
                        if (oleSize > sizeLimitBytes)
                        {
                            shapesToRemove.Add(shape);
                        }
                    }
                }

                // Remove the identified shapes from the page
                foreach (Shape shape in shapesToRemove)
                {
                    page.Shapes.Remove(shape);
                }
            }

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}