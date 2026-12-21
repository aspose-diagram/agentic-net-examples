using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";

        // Verify the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Retrieve diagram creation date from document properties
            DateTime diagramCreated = diagram.DocumentProps.TimeCreated;

            // Iterate through all pages and shapes to find OLE objects
            foreach (Aspose.Diagram.Page page in diagram.Pages)
            {
                foreach (Aspose.Diagram.Shape shape in page.Shapes)
                {
                    // Check if the shape contains foreign (OLE) data
                    if (shape.ForeignData != null &&
                        shape.ForeignData.ObjectData != null &&
                        shape.ForeignData.ObjectData.Length > 0)
                    {
                        // Source file name of the embedded OLE object
                        string sourceFileName = shape.ForeignData.ObjectSourceFullName ?? "Unknown";

                        // Output metadata for audit
                        Console.WriteLine($"Page ID: {page.ID}, Shape ID: {shape.ID}");
                        Console.WriteLine($"  OLE Source File: {sourceFileName}");
                        Console.WriteLine($"  Diagram Creation Date: {diagramCreated}");
                        Console.WriteLine();
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}