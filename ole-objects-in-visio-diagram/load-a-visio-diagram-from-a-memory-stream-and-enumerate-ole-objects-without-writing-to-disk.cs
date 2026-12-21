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
            // Load the file into a memory stream
            byte[] fileBytes = File.ReadAllBytes(inputPath);
            using (MemoryStream memoryStream = new MemoryStream(fileBytes))
            {
                // Load diagram from the memory stream
                using (Diagram diagram = new Diagram(memoryStream))
                {
                    // Iterate through pages and shapes to find OLE (foreign) objects
                    foreach (Aspose.Diagram.Page page in diagram.Pages)
                    {
                        foreach (Aspose.Diagram.Shape shape in page.Shapes)
                        {
                            // OLE objects are represented by non‑null ForeignData with ObjectData
                            if (shape.ForeignData != null &&
                                shape.ForeignData.ObjectData != null &&
                                shape.ForeignData.ObjectData.Length > 0)
                            {
                                // Gather basic information about the OLE object
                                string pageName = page.NameU ?? $"Page_{page.ID}";
                                string shapeName = shape.NameU ?? $"Shape_{shape.ID}";
                                string source = shape.ForeignData.ObjectSourceFullName ?? "Unknown";

                                // Output the OLE object details
                                Console.WriteLine("OLE Object found:");
                                Console.WriteLine($"  Page: {pageName} (ID: {page.ID})");
                                Console.WriteLine($"  Shape: {shapeName} (ID: {shape.ID})");
                                Console.WriteLine($"  Source: {source}");
                                Console.WriteLine($"  Data size: {shape.ForeignData.ObjectData.Length} bytes");
                            }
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