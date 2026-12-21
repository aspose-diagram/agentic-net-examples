using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input folder containing VSDX files
        string inputFolder = "input";
        // Output folder for modified VSDX files
        string outputFolder = "output";
        // Source PNG image to replace placeholders
        string imagePath = "placeholder.png";

        // Verify input folder exists
        if (!Directory.Exists(inputFolder))
        {
            Console.Error.WriteLine($"Input folder does not exist: {inputFolder}");
            return;
        }

        // Verify output folder (create if missing)
        Directory.CreateDirectory(outputFolder);

        // Verify source image exists
        if (!File.Exists(imagePath))
        {
            Console.Error.WriteLine($"Image file does not exist: {imagePath}");
            return;
        }

        // Load source image bytes once
        byte[] newImageBytes;
        try
        {
            newImageBytes = File.ReadAllBytes(imagePath);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to read image file: {ex.Message}");
            return;
        }

        // Get all VSDX files in the input folder
        string[] files = Directory.GetFiles(inputFolder, "*.vsdx");

        foreach (string filePath in files)
        {
            try
            {
                // Load diagram inside a using block
                using (Diagram diagram = new Diagram(filePath))
                {
                    // Iterate through all pages
                    foreach (Page page in diagram.Pages)
                    {
                        // Iterate through all shapes on the page
                        foreach (Shape shape in page.Shapes)
                        {
                            // Identify picture shapes (foreign images)
                            if (shape.Type == TypeValue.Foreign)
                            {
                                // Replace the image data with the new PNG bytes
                                shape.ForeignData.Value = newImageBytes;
                                // Ensure the image stays behind other content
                                shape.SendToBack();
                            }
                        }
                    }

                    // Determine output file path
                    string outputPath = Path.Combine(outputFolder, Path.GetFileName(filePath));

                    // Save the modified diagram
                    diagram.Save(outputPath, SaveFileFormat.Vsdx);
                }

                Console.WriteLine($"Processed and saved: {Path.GetFileName(filePath)}");
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error processing file '{filePath}': {ex.Message}");
            }
        }
    }
}