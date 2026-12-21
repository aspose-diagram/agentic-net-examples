using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file containing OLE objects.
        string inputPath = "input.vsdx";
        // Placeholder image to replace PowerPoint OLE objects.
        string placeholderImagePath = "placeholder.png";
        // Output Visio file after replacement.
        string outputPath = "output.vsdx";

        // Verify input Visio file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Verify placeholder image file exists.
        if (!File.Exists(placeholderImagePath))
        {
            Console.Error.WriteLine($"Placeholder image does not exist: {placeholderImagePath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block.
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Read placeholder image bytes once.
                byte[] placeholderBytes = File.ReadAllBytes(placeholderImagePath);

                // Iterate through all pages.
                foreach (Aspose.Diagram.Page page in diagram.Pages)
                {
                    // Iterate through all shapes on the page.
                    foreach (Aspose.Diagram.Shape shape in page.Shapes)
                    {
                        // Identify foreign (OLE) shapes.
                        if (shape.ForeignData != null && shape.ForeignData.ObjectData != null && shape.ForeignData.ObjectData.Length > 0)
                        {
                            // Check if the OLE object is a PowerPoint file.
                            string sourceName = shape.ForeignData.ObjectSourceFullName ?? string.Empty;
                            if (sourceName.IndexOf("PowerPoint", StringComparison.OrdinalIgnoreCase) >= 0)
                            {
                                // Replace the OLE binary data with the placeholder image bytes.
                                shape.ForeignData.ObjectData = placeholderBytes;

                                // Optionally update the source name to reflect the new content.
                                shape.ForeignData.ObjectSourceFullName = placeholderImagePath;

                                // Ensure the OLE object is displayed as an image rather than an icon.
                                shape.ForeignData.ShowAsIcon = BOOL.False;
                            }
                        }
                    }
                }

                // Save the modified diagram.
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing.
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}