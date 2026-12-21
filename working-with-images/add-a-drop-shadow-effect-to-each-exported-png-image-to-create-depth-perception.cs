using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;
using Aspose.Diagram.Saving;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file
        string inputPath = "input.vsdx";
        // Output folder for PNG images with shadow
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
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate over each page in the diagram
                for (int pageIndex = 0; pageIndex < diagram.Pages.Count; pageIndex++)
                {
                    // Prepare image save options for PNG export of a single page
                    ImageSaveOptions pngOptions = new ImageSaveOptions(SaveFileFormat.Png)
                    {
                        PageIndex = pageIndex,
                        PageCount = 1
                    };

                    // Export the page to a memory stream
                    using (MemoryStream pngStream = new MemoryStream())
                    {
                        diagram.Save(pngStream, pngOptions);
                        pngStream.Position = 0;

                        // Load the exported PNG into Aspose.Drawing.Image
                        using (Aspose.Drawing.Image originalImage = Aspose.Drawing.Image.FromStream(pngStream))
                        {
                            // Create a bitmap to hold the image with shadow
                            using (Bitmap shadowBitmap = new Bitmap(originalImage.Width, originalImage.Height, originalImage.PixelFormat))
                            {
                                // Define shadow offset (e.g., 10 pixels right and down)
                                int offsetX = 10;
                                int offsetY = 10;

                                // Prepare graphics object for drawing
                                using (Graphics graphics = Graphics.FromImage(shadowBitmap))
                                {
                                    // Clear background with transparent color
                                    graphics.Clear(Color.Transparent);

                                    // Set up image attributes for shadow opacity (30% opacity)
                                    ImageAttributes imgAttr = new ImageAttributes();
                                    ColorMatrix colorMatrix = new ColorMatrix();
                                    colorMatrix.Matrix33 = 0.3f; // Alpha channel
                                    imgAttr.SetColorMatrix(colorMatrix, ColorMatrixFlag.Default, ColorAdjustType.Bitmap);

                                    // Draw the shadow (original image with reduced opacity) at the offset position
                                    graphics.DrawImage(
                                        originalImage,
                                        new Rectangle(offsetX, offsetY, originalImage.Width, originalImage.Height),
                                        0,
                                        0,
                                        originalImage.Width,
                                        originalImage.Height,
                                        GraphicsUnit.Pixel,
                                        imgAttr);

                                    // Draw the original image on top of the shadow at (0,0)
                                    graphics.DrawImage(
                                        originalImage,
                                        new Rectangle(0, 0, originalImage.Width, originalImage.Height),
                                        0,
                                        0,
                                        originalImage.Width,
                                        originalImage.Height,
                                        GraphicsUnit.Pixel,
                                        null);
                                }

                                // Save the final image with shadow to the output folder
                                string outputPath = Path.Combine(outputFolder, $"page_{pageIndex + 1}.png");
                                shadowBitmap.Save(outputPath, ImageFormat.Png);
                            }
                        }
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