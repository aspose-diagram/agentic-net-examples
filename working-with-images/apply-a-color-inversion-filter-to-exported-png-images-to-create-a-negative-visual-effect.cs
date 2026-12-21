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
        // Output folder for inverted PNG images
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
                try
                {
                    // Export the current page to a PNG image in memory
                    using (MemoryStream ms = new MemoryStream())
                    {
                        ImageSaveOptions imgOptions = new ImageSaveOptions(SaveFileFormat.Png);
                        imgOptions.PageIndex = i;
                        imgOptions.PageCount = 1;
                        diagram.Save(ms, imgOptions);
                        ms.Position = 0;

                        // Load the PNG image using Aspose.Drawing
                        using (Aspose.Drawing.Image img = Aspose.Drawing.Image.FromStream(ms))
                        {
                            // Prepare color matrix for color inversion
                            float[][] matrixElements = new float[][]
                            {
                                new float[] { -1,  0,  0, 0, 0 },
                                new float[] {  0, -1,  0, 0, 0 },
                                new float[] {  0,  0, -1, 0, 0 },
                                new float[] {  0,  0,  0, 1, 0 },
                                new float[] {  1,  1,  1, 0, 1 }
                            };
                            Aspose.Drawing.Imaging.ColorMatrix colorMatrix = new Aspose.Drawing.Imaging.ColorMatrix(matrixElements);

                            // Set up image attributes with the inversion matrix
                            using (Aspose.Drawing.Imaging.ImageAttributes imgAttr = new Aspose.Drawing.Imaging.ImageAttributes())
                            {
                                imgAttr.SetColorMatrix(
                                    colorMatrix,
                                    Aspose.Drawing.Imaging.ColorMatrixFlag.Default,
                                    Aspose.Drawing.Imaging.ColorAdjustType.Bitmap);

                                // Draw the image onto itself applying the inversion
                                using (Aspose.Drawing.Graphics graphics = Aspose.Drawing.Graphics.FromImage(img))
                                {
                                    graphics.DrawImage(
                                        img,
                                        new Aspose.Drawing.Rectangle(0, 0, img.Width, img.Height),
                                        0,
                                        0,
                                        img.Width,
                                        img.Height,
                                        Aspose.Drawing.GraphicsUnit.Pixel,
                                        imgAttr);
                                }
                            }

                            // Save the inverted image to the output folder
                            string outputPath = Path.Combine(outputFolder, $"page_{i + 1}_inverted.png");
                            img.Save(outputPath, Aspose.Drawing.Imaging.ImageFormat.Png);
                        }
                    }
                }
                catch (Exception exPage)
                {
                    Console.Error.WriteLine($"Error processing page {i + 1}: {exPage.Message}");
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error loading diagram: {ex.Message}");
        }
    }
}