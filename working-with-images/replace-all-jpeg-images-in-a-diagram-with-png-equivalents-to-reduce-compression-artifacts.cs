using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

class Program
{
    static void Main(string[] args)
    {
        // Input and output Visio file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify the input file exists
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
                foreach (Page page in diagram.Pages)
                {
                    // Iterate through all shapes on the page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Process only non‑deleted foreign (image) shapes
                        if (shape.Type == TypeValue.Foreign && shape.Del == BOOL.False)
                        {
                            // Ensure the shape contains image data
                            if (shape.ForeignData != null && shape.ForeignData.Value != null && shape.ForeignData.Value.Length > 0)
                            {
                                byte[] imageData = shape.ForeignData.Value;

                                // Detect JPEG format by checking the SOI marker (0xFF, 0xD8)
                                if (imageData.Length >= 2 && imageData[0] == 0xFF && imageData[1] == 0xD8)
                                {
                                    // Convert JPEG to PNG using Aspose.Drawing
                                    using (MemoryStream jpegStream = new MemoryStream(imageData))
                                    {
                                        using (Aspose.Drawing.Image jpegImage = Aspose.Drawing.Image.FromStream(jpegStream))
                                        {
                                            using (MemoryStream pngStream = new MemoryStream())
                                            {
                                                jpegImage.Save(pngStream, Aspose.Drawing.Imaging.ImageFormat.Png);
                                                // Replace the shape's image data with the PNG bytes
                                                shape.ForeignData.Value = pngStream.ToArray();
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Output any errors to the error console
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}