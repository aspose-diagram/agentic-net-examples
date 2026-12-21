using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // Output folder for extracted OLE files
        string outputFolder = "output";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Ensure output folder exists
        Directory.CreateDirectory(outputFolder);

        try
        {
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Iterate through all pages
            foreach (Aspose.Diagram.Page page in diagram.Pages)
            {
                // Iterate through all shapes on the page
                foreach (Aspose.Diagram.Shape shape in page.Shapes)
                {
                    // Check if the shape contains foreign (OLE) data with binary content
                    if (shape.ForeignData != null && shape.ForeignData.ObjectData != null && shape.ForeignData.ObjectData.Length > 0)
                    {
                        // Determine file extension from the source full name, fallback to .bin
                        string ext = ".bin";
                        string sourceFullName = shape.ForeignData.ObjectSourceFullName;
                        if (!string.IsNullOrEmpty(sourceFullName))
                        {
                            string tempExt = Path.GetExtension(sourceFullName);
                            if (!string.IsNullOrEmpty(tempExt))
                                ext = tempExt;
                        }

                        // Build a unique file name using the shape ID
                        string fileName = $"ole_{shape.ID}{ext}";
                        string outputPath = Path.Combine(outputFolder, fileName);

                        // Write the binary OLE data to the file
                        File.WriteAllBytes(outputPath, shape.ForeignData.ObjectData);
                    }
                }
            }
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}