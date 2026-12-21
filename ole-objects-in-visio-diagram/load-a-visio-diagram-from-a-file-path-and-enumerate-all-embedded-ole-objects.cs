using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file
        string inputPath = "input.vsdx";

        // Verify the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram within a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate over each page in the diagram
                foreach (Aspose.Diagram.Page page in diagram.Pages)
                {
                    // Iterate over each shape on the current page
                    foreach (Aspose.Diagram.Shape shape in page.Shapes)
                    {
                        // Detect embedded OLE objects via ForeignData
                        if (shape.ForeignData != null &&
                            shape.ForeignData.ObjectData != null &&
                            shape.ForeignData.ObjectData.Length > 0)
                        {
                            // Output basic information about the OLE object
                            Console.WriteLine($"Page: {page.NameU}, Shape ID: {shape.ID}, Name: {shape.NameU}");
                            Console.WriteLine($"  Object Type: {shape.ForeignData.ObjectType}");
                            Console.WriteLine($"  Source: {shape.ForeignData.ObjectSourceFullName}");
                            Console.WriteLine($"  Data Size: {shape.ForeignData.ObjectData.Length} bytes");
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            // Report any errors encountered during processing
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}