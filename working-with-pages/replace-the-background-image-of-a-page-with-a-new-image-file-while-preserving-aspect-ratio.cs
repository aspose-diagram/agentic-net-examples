using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Drawing;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file, background image, and output file paths
        string inputPath = "input.vsdx";
        string imagePath = "background.png";
        string outputPath = "output.vsdx";

        // Verify that input files exist
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }
        if (!File.Exists(imagePath))
        {
            Console.Error.WriteLine($"Image file does not exist: {imagePath}");
            return;
        }

        try
        {
            // Load the Visio diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Work with the first page (index 0)
                Page page = diagram.Pages[0];

                // Ensure the page has a background page; create one if missing
                Page backgroundPage = page.BackPage;
                if (backgroundPage == null)
                {
                    backgroundPage = new Page();
                    // Mark the new page as a background page
                    backgroundPage.Background = BOOL.True;
                    // Add the background page to the diagram
                    diagram.Pages.Add(backgroundPage);
                    // Associate the background page with the foreground page
                    page.BackPage = backgroundPage;
                }

                // Load the new background image to obtain its dimensions
                using (Aspose.Drawing.Image img = Aspose.Drawing.Image.FromFile(imagePath))
                {
                    double imgWidth = img.Width;
                    double imgHeight = img.Height;

                    // Retrieve the size of the page (in Visio units)
                    double pageWidth = page.PageSheet.PageProps.PageWidth.Value;
                    double pageHeight = page.PageSheet.PageProps.PageHeight.Value;

                    // Calculate scaling factor to preserve aspect ratio and fit within the page
                    double widthRatio = pageWidth / imgWidth;
                    double heightRatio = pageHeight / imgHeight;
                    double scale = Math.Min(widthRatio, heightRatio);

                    double newImgWidth = imgWidth * scale;
                    double newImgHeight = imgHeight * scale;

                    // Center the image on the page
                    double pinX = (pageWidth - newImgWidth) / 2.0;
                    double pinY = (pageHeight - newImgHeight) / 2.0;

                    // Insert the image as a shape on the background page
                    using (FileStream fs = new FileStream(imagePath, FileMode.Open, FileAccess.Read))
                    {
                        long shapeId = backgroundPage.AddShape(pinX, pinY, newImgWidth, newImgHeight, fs);
                        Shape shape = backgroundPage.Shapes.GetShape(shapeId);
                        // Send the image shape to back so other content appears above it
                        shape.SendToBack();
                    }
                }

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}