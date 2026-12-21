using System;
using System.IO;
using System.IO.Compression;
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
        // Folder to store extracted images and the final ZIP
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
                // Iterate through all pages
                foreach (Page page in diagram.Pages)
                {
                    // Iterate through all shapes on the page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip deleted shapes
                        if (shape.Del == BOOL.True)
                            continue;

                        // Prepare image file path for the shape
                        string imagePath = Path.Combine(outputFolder, $"shape_{shape.ID}.png");

                        try
                        {
                            // Export shape to PNG image
                            shape.ToImage(imagePath, new ImageSaveOptions(SaveFileFormat.Png));
                        }
                        catch (Exception exportEx)
                        {
                            Console.Error.WriteLine($"Failed to export shape ID {shape.ID}: {exportEx.Message}");
                            continue;
                        }

                        try
                        {
                            // Load the exported image using Aspose.Drawing
                            using (Bitmap bmp = new Bitmap(imagePath))
                            {
                                // Convert each pixel to grayscale
                                for (int y = 0; y < bmp.Height; y++)
                                {
                                    for (int x = 0; x < bmp.Width; x++)
                                    {
                                        Color original = bmp.GetPixel(x, y);
                                        int gray = (int)(original.R * 0.3 + original.G * 0.59 + original.B * 0.11);
                                        Color grayColor = Color.FromArgb(original.A, gray, gray, gray);
                                        bmp.SetPixel(x, y, grayColor);
                                    }
                                }

                                // Save the grayscale image back to the same path
                                bmp.Save(imagePath, ImageFormat.Png);
                            }
                        }
                        catch (Exception imgEx)
                        {
                            Console.Error.WriteLine($"Failed to convert image to grayscale for shape ID {shape.ID}: {imgEx.Message}");
                        }
                    }
                }
            }

            // Create ZIP archive of all extracted grayscale images
            string zipPath = Path.Combine(outputFolder, "shapes.zip");
            try
            {
                using (FileStream zipToOpen = new FileStream(zipPath, FileMode.Create))
                using (ZipArchive archive = new ZipArchive(zipToOpen, ZipArchiveMode.Create))
                {
                    foreach (string file in Directory.GetFiles(outputFolder, "shape_*.png"))
                    {
                        archive.CreateEntryFromFile(file, Path.GetFileName(file));
                    }
                }
            }
            catch (Exception zipEx)
            {
                Console.Error.WriteLine($"Failed to create ZIP archive: {zipEx.Message}");
                return;
            }

            Console.WriteLine($"Extraction and archiving completed successfully. ZIP file: {zipPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred processing the diagram: {ex.Message}");
        }
    }
}