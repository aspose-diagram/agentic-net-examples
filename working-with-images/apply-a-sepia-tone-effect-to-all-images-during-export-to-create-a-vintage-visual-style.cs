using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

using AsposeImage = Aspose.Drawing.Image;
using AsposeBitmap = Aspose.Drawing.Bitmap;
using AsposeColor = Aspose.Drawing.Color;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file
        string inputPath = "input.vsdx";
        // Output folder for exported images
        string outputFolder = "output";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Ensure output folder exists
        if (!Directory.Exists(outputFolder))
        {
            Directory.CreateDirectory(outputFolder);
        }

        try
        {
            // Load diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate through all pages
                foreach (Page page in diagram.Pages)
                {
                    // Iterate through all shapes on the page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip deleted shapes
                        if (shape.Del == BOOL.True)
                            continue;

                        // Identify image shapes (foreign data)
                        if (shape.Type == TypeValue.Foreign && shape.ForeignData != null && shape.ForeignData.Value != null)
                        {
                            // Load image bytes into a bitmap
                            byte[] imageBytes = shape.ForeignData.Value;
                            using (MemoryStream ms = new MemoryStream(imageBytes))
                            {
                                using (AsposeBitmap bitmap = new AsposeBitmap(ms))
                                {
                                    // Apply sepia tone per pixel
                                    for (int y = 0; y < bitmap.Height; y++)
                                    {
                                        for (int x = 0; x < bitmap.Width; x++)
                                        {
                                            AsposeColor original = bitmap.GetPixel(x, y);
                                            int r = original.R;
                                            int g = original.G;
                                            int b = original.B;

                                            int tr = (int)(0.393 * r + 0.769 * g + 0.189 * b);
                                            int tg = (int)(0.349 * r + 0.686 * g + 0.168 * b);
                                            int tb = (int)(0.272 * r + 0.534 * g + 0.131 * b);

                                            tr = tr > 255 ? 255 : tr;
                                            tg = tg > 255 ? 255 : tg;
                                            tb = tb > 255 ? 255 : tb;

                                            AsposeColor sepia = AsposeColor.FromArgb(original.A, tr, tg, tb);
                                            bitmap.SetPixel(x, y, sepia);
                                        }
                                    }

                                    // Save modified bitmap back to byte array
                                    using (MemoryStream outMs = new MemoryStream())
                                    {
                                        bitmap.Save(outMs, Aspose.Drawing.Imaging.ImageFormat.Png);
                                        shape.ForeignData.Value = outMs.ToArray();
                                    }
                                }
                            }
                        }
                    }
                }

                // Export each page as a PNG image with the sepia‑toned images embedded
                for (int i = 0; i < diagram.Pages.Count; i++)
                {
                    string outputPath = Path.Combine(outputFolder, $"page_{i + 1}.png");
                    ImageSaveOptions saveOptions = new ImageSaveOptions(SaveFileFormat.Png)
                    {
                        PageIndex = i,
                        PageCount = 1
                    };
                    diagram.Save(outputPath, saveOptions);
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}