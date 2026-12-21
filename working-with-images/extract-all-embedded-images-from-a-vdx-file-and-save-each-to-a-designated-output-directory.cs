using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file (VDX) and output folder for extracted images
        string inputPath = "input.vdx";
        string outputFolder = "output";

        // Verify the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Ensure the output directory exists
        Directory.CreateDirectory(outputFolder);

        try
        {
            // Load the Visio diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                int imageIndex = 1;

                // Iterate through all pages in the diagram
                foreach (Page page in diagram.Pages)
                {
                    // Iterate through all shapes on the current page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip deleted shapes
                        if (shape.Del == BOOL.True)
                            continue;

                        // Identify foreign (image) shapes
                        if (shape.Type == TypeValue.Foreign)
                        {
                            // Retrieve the raw image bytes
                            byte[] imageData = shape.ForeignData?.Value;

                            // If image data is present, write it to a file
                            if (imageData != null && imageData.Length > 0)
                            {
                                string outputPath = Path.Combine(outputFolder, $"image_{imageIndex}.png");
                                File.WriteAllBytes(outputPath, imageData);
                                imageIndex++;
                            }
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}