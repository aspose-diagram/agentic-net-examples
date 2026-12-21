using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file
        string inputPath = "input.vsdx";
        // Output folder for resized images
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
            // Load diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate over each page in the diagram
                for (int i = 0; i < diagram.Pages.Count; i++)
                {
                    // Configure image export options for the current page
                    ImageSaveOptions imgOptions = new ImageSaveOptions(SaveFileFormat.Png);
                    imgOptions.PageIndex = i;
                    imgOptions.PageCount = 1;

                    // Export the page to a memory stream
                    using (MemoryStream ms = new MemoryStream())
                    {
                        diagram.Save(ms, imgOptions);
                        ms.Position = 0;

                        // Load the exported PNG using Aspose.Drawing
                        using (Aspose.Drawing.Image original = Aspose.Drawing.Image.FromStream(ms))
                        {
                            // Desired uniform height
                            int targetHeight = 500;
                            // Calculate width to preserve aspect ratio
                            int targetWidth = (int)(original.Width * (double)targetHeight / original.Height);

                            // Create a new bitmap with the target dimensions
                            using (Aspose.Drawing.Bitmap resized = new Aspose.Drawing.Bitmap(targetWidth, targetHeight))
                            {
                                // Draw the original image onto the new bitmap with scaling
                                using (Aspose.Drawing.Graphics g = Aspose.Drawing.Graphics.FromImage(resized))
                                {
                                    g.InterpolationMode = Aspose.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                                    g.DrawImage(original, 0, 0, targetWidth, targetHeight);
                                }

                                // Save the resized image to the output folder
                                string outputPath = Path.Combine(outputFolder, $"page_{i + 1}.png");
                                resized.Save(outputPath, Aspose.Drawing.Imaging.ImageFormat.Png);
                            }
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}