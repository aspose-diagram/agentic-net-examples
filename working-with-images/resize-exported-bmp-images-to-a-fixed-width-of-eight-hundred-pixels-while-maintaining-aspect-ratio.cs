using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;
using Aspose.Drawing.Imaging;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file
        string inputPath = "input.vsdx";
        // Output folder for BMP images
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
            // Load the Visio diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate through each page in the diagram
                for (int i = 0; i < diagram.Pages.Count; i++)
                {
                    // Define BMP file path for the current page
                    string bmpPath = Path.Combine(outputFolder, $"page_{i + 1}.bmp");

                    // Export the current page to BMP
                    try
                    {
                        ImageSaveOptions imgOptions = new ImageSaveOptions(SaveFileFormat.Bmp);
                        imgOptions.PageIndex = i;
                        imgOptions.PageCount = 1;
                        diagram.Save(bmpPath, imgOptions);
                    }
                    catch (Exception ex)
                    {
                        Console.Error.WriteLine($"Failed to export page {i + 1} to BMP: {ex.Message}");
                        continue;
                    }

                    // Resize the exported BMP to a width of 800 pixels while maintaining aspect ratio
                    try
                    {
                        using (Aspose.Drawing.Image originalImage = Aspose.Drawing.Image.FromFile(bmpPath))
                        {
                            int originalWidth = originalImage.Width;
                            int originalHeight = originalImage.Height;

                            // Resize only if the width is not already 800 pixels
                            if (originalWidth != 800)
                            {
                                float scale = 800f / originalWidth;
                                int newHeight = (int)(originalHeight * scale);

                                // Create a new bitmap with the target dimensions
                                using (Aspose.Drawing.Bitmap resizedBitmap = new Aspose.Drawing.Bitmap(800, newHeight))
                                {
                                    // Draw the original image onto the resized bitmap
                                    using (Aspose.Drawing.Graphics graphics = Aspose.Drawing.Graphics.FromImage(resizedBitmap))
                                    {
                                        graphics.DrawImage(originalImage, 0, 0, 800, newHeight);
                                    }

                                    // Overwrite the original BMP file with the resized image
                                    resizedBitmap.Save(bmpPath, Aspose.Drawing.Imaging.ImageFormat.Bmp);
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.Error.WriteLine($"Failed to resize BMP for page {i + 1}: {ex.Message}");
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