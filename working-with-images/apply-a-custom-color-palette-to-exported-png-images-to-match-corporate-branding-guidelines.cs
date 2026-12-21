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
        // Input Visio file
        string inputPath = "input.vsdx";
        // Output folder for PNG images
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

            // Iterate through each page in the diagram
            for (int i = 0; i < diagram.Pages.Count; i++)
            {
                // Configure PNG export options for the current page
                ImageSaveOptions pngOptions = new ImageSaveOptions(SaveFileFormat.Png);
                pngOptions.PageIndex = i;
                pngOptions.PageCount = 1;
                pngOptions.Resolution = 300; // High resolution for better quality

                // Export the page to a memory stream
                using (MemoryStream ms = new MemoryStream())
                {
                    diagram.Save(ms, pngOptions);
                    ms.Position = 0;

                    // Load the exported PNG into Aspose.Drawing.Image
                    Aspose.Drawing.Image originalImage = Aspose.Drawing.Image.FromStream(ms);

                    // Create a new bitmap to apply the custom color palette (tint)
                    Aspose.Drawing.Bitmap tintedBitmap = new Aspose.Drawing.Bitmap(originalImage.Width, originalImage.Height);

                    // Prepare graphics object for drawing
                    using (Aspose.Drawing.Graphics graphics = Aspose.Drawing.Graphics.FromImage(tintedBitmap))
                    {
                        // Define a color matrix that tints the image to corporate branding colors
                        // Example: slight reduction of red, increase green, keep blue unchanged
                        float[][] matrixElements = new float[][]
                        {
                            new float[] { 0.8f, 0.0f, 0.0f, 0.0f, 0.0f }, // Red scaling
                            new float[] { 0.0f, 0.9f, 0.0f, 0.0f, 0.0f }, // Green scaling
                            new float[] { 0.0f, 0.0f, 1.0f, 0.0f, 0.0f }, // Blue scaling
                            new float[] { 0.0f, 0.0f, 0.0f, 1.0f, 0.0f }, // Alpha scaling
                            new float[] { 0.0f, 0.0f, 0.0f, 0.0f, 1.0f }  // No offset
                        };
                        Aspose.Drawing.Imaging.ColorMatrix colorMatrix = new Aspose.Drawing.Imaging.ColorMatrix(matrixElements);

                        // Set up image attributes with the color matrix
                        Aspose.Drawing.Imaging.ImageAttributes imgAttr = new Aspose.Drawing.Imaging.ImageAttributes();
                        imgAttr.SetColorMatrix(
                            colorMatrix,
                            Aspose.Drawing.Imaging.ColorMatrixFlag.Default,
                            Aspose.Drawing.Imaging.ColorAdjustType.Bitmap);

                        // Draw the original image onto the bitmap applying the color matrix
                        graphics.DrawImage(
                            originalImage,
                            new Aspose.Drawing.Rectangle(0, 0, originalImage.Width, originalImage.Height),
                            0,
                            0,
                            originalImage.Width,
                            originalImage.Height,
                            Aspose.Drawing.GraphicsUnit.Pixel,
                            imgAttr);
                    }

                    // Save the tinted PNG to the output folder
                    string outputPath = Path.Combine(outputFolder, $"page_{i + 1}.png");
                    tintedBitmap.Save(outputPath, Aspose.Drawing.Imaging.ImageFormat.Png);

                    // Clean up resources
                    originalImage.Dispose();
                    tintedBitmap.Dispose();
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}