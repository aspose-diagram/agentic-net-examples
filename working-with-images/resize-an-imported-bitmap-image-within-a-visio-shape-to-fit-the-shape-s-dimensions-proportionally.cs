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
        // Input Visio file containing the bitmap image.
        string inputPath = "input.vsdx";
        // Output Visio file after resizing the image.
        string outputPath = "output.vsdx";

        // Verify the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram inside a using block.
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate through all pages.
                foreach (Page page in diagram.Pages)
                {
                    // Iterate through all shapes on the page.
                    foreach (Shape shape in page.Shapes)
                    {
                        // Process only foreign (image) shapes.
                        if (shape.Type == TypeValue.Foreign && shape.ForeignData != null && shape.ForeignData.Value != null)
                        {
                            // Load the original image bytes into a memory stream.
                            using (MemoryStream originalStream = new MemoryStream(shape.ForeignData.Value))
                            {
                                // Load the image using Aspose.Drawing (fully qualified to avoid ambiguity).
                                using (Aspose.Drawing.Image originalImage = Aspose.Drawing.Image.FromStream(originalStream))
                                {
                                    int origWidthPx = originalImage.Width;
                                    int origHeightPx = originalImage.Height;

                                    // Shape dimensions are in inches; convert to pixels (assuming 96 DPI).
                                    const double dpi = 96.0;
                                    double shapeWidthIn = shape.XForm.Width.Value;
                                    double shapeHeightIn = shape.XForm.Height.Value;
                                    int targetWidthPx = (int)Math.Round(shapeWidthIn * dpi);
                                    int targetHeightPx = (int)Math.Round(shapeHeightIn * dpi);

                                    // Compute scaling factor to maintain aspect ratio.
                                    double widthRatio = (double)targetWidthPx / origWidthPx;
                                    double heightRatio = (double)targetHeightPx / origHeightPx;
                                    double scale = Math.Min(widthRatio, heightRatio);

                                    int newWidthPx = (int)Math.Round(origWidthPx * scale);
                                    int newHeightPx = (int)Math.Round(origHeightPx * scale);

                                    // Resize the image proportionally.
                                    using (Bitmap resizedBitmap = new Bitmap(newWidthPx, newHeightPx))
                                    {
                                        using (Graphics graphics = Graphics.FromImage(resizedBitmap))
                                        {
                                            graphics.DrawImage(originalImage, 0, 0, newWidthPx, newHeightPx);
                                        }

                                        // Save the resized image back to a byte array (PNG format).
                                        using (MemoryStream resizedStream = new MemoryStream())
                                        {
                                            resizedBitmap.Save(resizedStream, ImageFormat.Png);
                                            shape.ForeignData.Value = resizedStream.ToArray();
                                        }
                                    }
                                }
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
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}