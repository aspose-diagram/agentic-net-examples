using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file and background image file
        string inputPath = "input.vsdx";
        string imagePath = "background.png";
        string outputPath = "output.vsdx";

        // Verify input files exist
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }
        if (!File.Exists(imagePath))
        {
            Console.Error.WriteLine($"Image file does not exist: {imagePath}");
            return;
        }

        try
        {
            // Load the diagram
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Process each page (add tiled background)
                foreach (Page page in diagram.Pages)
                {
                    // Retrieve page dimensions
                    double pageWidth = page.PageSheet.PageProps.PageWidth.Value;
                    double pageHeight = page.PageSheet.PageProps.PageHeight.Value;

                    // Define tile size (you can adjust as needed)
                    double tileWidth = 2.0;
                    double tileHeight = 2.0;

                    // Loop over the page area and add image tiles
                    for (double y = 0; y < pageHeight; y += tileHeight)
                    {
                        for (double x = 0; x < pageWidth; x += tileWidth)
                        {
                            // Insert the image as a shape
                            long shapeId;
                            using (FileStream fs = new FileStream(imagePath, FileMode.Open, FileAccess.Read))
                            {
                                shapeId = page.AddShape(x, y, tileWidth, tileHeight, fs);
                            }

                            // Retrieve the shape and send it to back so it acts as a background
                            Shape shape = page.Shapes.GetShape(shapeId);
                            shape.SendToBack();
                        }
                    }
                }

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}