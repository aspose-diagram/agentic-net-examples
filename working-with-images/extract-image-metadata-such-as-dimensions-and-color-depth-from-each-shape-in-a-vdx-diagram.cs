using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Drawing;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio diagram path (VDX format)
        string inputPath = "input.vdx";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Load the diagram and process image shapes
        try
        {
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate through all pages in the diagram
                foreach (Page page in diagram.Pages)
                {
                    // Iterate through all shapes on the current page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Identify image (foreign) shapes
                        if (shape.Type == TypeValue.Foreign)
                        {
                            // Retrieve shape dimensions (in inches)
                            double widthInches = shape.XForm.Width.Value;
                            double heightInches = shape.XForm.Height.Value;

                            // Retrieve the raw image bytes stored in the shape
                            byte[] imageBytes = shape.ForeignData?.Value;

                            if (imageBytes != null && imageBytes.Length > 0)
                            {
                                // Load the image using Aspose.Drawing to extract pixel metadata
                                using (MemoryStream ms = new MemoryStream(imageBytes))
                                {
                                    using (Aspose.Drawing.Image img = Aspose.Drawing.Image.FromStream(ms))
                                    {
                                        int pixelWidth = img.Width;
                                        int pixelHeight = img.Height;
                                        int colorDepth = Aspose.Drawing.Image.GetPixelFormatSize(img.PixelFormat);

                                        // Output the collected metadata
                                        Console.WriteLine($"Shape ID {shape.ID}:");
                                        Console.WriteLine($"  Shape size (inches) - Width: {widthInches}, Height: {heightInches}");
                                        Console.WriteLine($"  Image size (pixels) - Width: {pixelWidth}, Height: {pixelHeight}");
                                        Console.WriteLine($"  Color depth: {colorDepth} bits");
                                    }
                                }
                            }
                            else
                            {
                                // No image data found in the shape
                                Console.WriteLine($"Shape ID {shape.ID}: No image data available.");
                            }
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            // Write any errors that occur during processing to the error stream
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}