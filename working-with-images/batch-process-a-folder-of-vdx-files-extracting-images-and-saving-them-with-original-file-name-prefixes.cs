using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input folder containing VDX files
        string inputFolder = "input";
        // Output folder for extracted images
        string outputFolder = "output";

        // Verify input folder exists
        if (!Directory.Exists(inputFolder))
        {
            Console.Error.WriteLine($"Input folder does not exist: {inputFolder}");
            return;
        }

        // Ensure output folder exists
        Directory.CreateDirectory(outputFolder);

        // Get all VDX files in the input folder
        string[] vdxFiles = Directory.GetFiles(inputFolder, "*.vdx");

        foreach (string vdxPath in vdxFiles)
        {
            try
            {
                // Load the Visio diagram
                Diagram diagram = new Diagram(vdxPath);

                // Base name for output image files
                string baseName = Path.GetFileNameWithoutExtension(vdxPath);
                int imageCounter = 1;

                // Iterate through all pages and shapes to find embedded images
                foreach (Page page in diagram.Pages)
                {
                    foreach (Shape shape in page.Shapes)
                    {
                        // Identify foreign (image) shapes
                        if (shape.Type == TypeValue.Foreign && shape.ForeignData != null && shape.ForeignData.Value != null)
                        {
                            // Build output image file path
                            string imageFileName = $"{baseName}_image_{imageCounter}.png";
                            string imagePath = Path.Combine(outputFolder, imageFileName);

                            // Write the image bytes to disk
                            File.WriteAllBytes(imagePath, shape.ForeignData.Value);
                            imageCounter++;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Log any errors that occur while processing a file
                Console.Error.WriteLine($"Error processing file '{vdxPath}': {ex.Message}");
            }
        }
    }
}