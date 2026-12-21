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
        // Input Visio file, watermark image, and output folder
        string inputPath = "input.vsdx";
        string imagePath = "watermark.png";
        string outputFolder = "output";

        // Verify input files exist
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }
        if (!File.Exists(imagePath))
        {
            Console.Error.WriteLine($"Watermark image does not exist: {imagePath}");
            return;
        }

        // Ensure output folder exists
        Directory.CreateDirectory(outputFolder);

        try
        {
            // Load the Visio diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Load the watermark image once
                using (Aspose.Drawing.Image watermarkImg = Aspose.Drawing.Image.FromFile(imagePath))
                {
                    // Iterate through each page in the diagram
                    for (int i = 0; i < diagram.Pages.Count; i++)
                    {
                        try
                        {
                            // Export the current page to a memory stream as PNG
                            using (MemoryStream ms = new MemoryStream())
                            {
                                ImageSaveOptions pngOptions = new ImageSaveOptions(SaveFileFormat.Png)
                                {
                                    PageIndex = i,
                                    PageCount = 1
                                };
                                diagram.Save(ms, pngOptions);
                                ms.Position = 0;

                                // Load the exported PNG image
                                using (Aspose.Drawing.Image baseImg = Aspose.Drawing.Image.FromStream(ms))
                                {
                                    // Prepare graphics object for drawing
                                    using (Aspose.Drawing.Graphics g = Aspose.Drawing.Graphics.FromImage(baseImg))
                                    {
                                        // Calculate centered position for the watermark
                                        int x = (baseImg.Width - watermarkImg.Width) / 2;
                                        int y = (baseImg.Height - watermarkImg.Height) / 2;

                                        // Set up semi‑transparent image attributes
                                        using (Aspose.Drawing.Imaging.ImageAttributes imgAttr = new Aspose.Drawing.Imaging.ImageAttributes())
                                        {
                                            // Alpha matrix (0.3 = 30% opacity)
                                            Aspose.Drawing.Imaging.ColorMatrix cm = new Aspose.Drawing.Imaging.ColorMatrix();
                                            cm.Matrix33 = 0.3f;
                                            imgAttr.SetColorMatrix(cm, Aspose.Drawing.Imaging.ColorMatrixFlag.Default, Aspose.Drawing.Imaging.ColorAdjustType.Bitmap);

                                            // Draw the watermark onto the base image
                                            g.DrawImage(
                                                watermarkImg,
                                                new Aspose.Drawing.Rectangle(x, y, watermarkImg.Width, watermarkImg.Height),
                                                0,
                                                0,
                                                watermarkImg.Width,
                                                watermarkImg.Height,
                                                Aspose.Drawing.GraphicsUnit.Pixel,
                                                imgAttr);
                                        }
                                    }

                                    // Save the watermarked PNG to the output folder
                                    string outputPath = Path.Combine(outputFolder, $"page_{i + 1}.png");
                                    baseImg.Save(outputPath, Aspose.Drawing.Imaging.ImageFormat.Png);
                                }
                            }
                        }
                        catch (Exception exPage)
                        {
                            Console.Error.WriteLine($"Error processing page {i + 1}: {exPage.Message}");
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"General error: {ex.Message}");
        }
    }
}