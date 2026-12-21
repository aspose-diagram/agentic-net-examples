using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;
using Aspose.Diagram.Saving;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;
using Aspose.Drawing.Drawing2D;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio diagram path
        string inputPath = "input.vsdx";
        // Output sprite sheet image path
        string outputPath = "sprite.png";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                int pageCount = diagram.Pages.Count;
                if (pageCount == 0)
                {
                    Console.Error.WriteLine("The diagram contains no pages.");
                    return;
                }

                // List to hold exported page images
                List<Aspose.Drawing.Image> pageImages = new List<Aspose.Drawing.Image>();

                // Export each page to a PNG image stored in memory
                for (int i = 0; i < pageCount; i++)
                {
                    // Configure image save options for a single page
                    ImageSaveOptions imgOptions = new ImageSaveOptions(SaveFileFormat.Png)
                    {
                        PageIndex = i,
                        PageCount = 1
                    };

                    using (MemoryStream ms = new MemoryStream())
                    {
                        // Save the specific page to the memory stream
                        diagram.Save(ms, imgOptions);
                        ms.Position = 0;

                        // Load the image from the stream
                        Aspose.Drawing.Image img = Aspose.Drawing.Image.FromStream(ms);
                        pageImages.Add(img);
                    }
                }

                // Determine sprite sheet dimensions (horizontal strip)
                int totalWidth = 0;
                int maxHeight = 0;
                foreach (var img in pageImages)
                {
                    totalWidth += img.Width;
                    if (img.Height > maxHeight)
                        maxHeight = img.Height;
                }

                // Create the sprite sheet bitmap
                using (Bitmap sprite = new Bitmap(totalWidth, maxHeight))
                {
                    using (Graphics g = Graphics.FromImage(sprite))
                    {
                        // Draw each page image onto the sprite sheet
                        int offsetX = 0;
                        foreach (var img in pageImages)
                        {
                            // Destination rectangle for the current image
                            Rectangle destRect = new Rectangle(offsetX, 0, img.Width, img.Height);
                            // Draw the image
                            g.DrawImage(img, destRect, 0, 0, img.Width, img.Height, GraphicsUnit.Pixel);
                            offsetX += img.Width;
                        }
                    }

                    // Save the combined sprite sheet to file
                    sprite.Save(outputPath, ImageFormat.Png);
                }

                // Dispose individual page images
                foreach (var img in pageImages)
                {
                    img.Dispose();
                }

                Console.WriteLine($"Sprite sheet created successfully: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}