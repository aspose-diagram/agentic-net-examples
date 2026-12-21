using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";

        // Output folder for PNG pages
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
            // Load the diagram inside a using block as required
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate over each page in the diagram
                int pageIndex = 0;
                foreach (Page page in diagram.Pages)
                {
                    // Construct output file name for the current page
                    string outputPath = Path.Combine(outputFolder, $"page_{pageIndex + 1}.png");

                    // Configure image save options for PNG export
                    ImageSaveOptions saveOptions = new ImageSaveOptions(SaveFileFormat.Png);
                    // Export only the current page
                    saveOptions.PageIndex = pageIndex;
                    saveOptions.PageCount = 1;
                    // Note: Transparent background is not directly supported by ImageSaveOptions.
                    // The exported PNG will retain the default background as rendered by Aspose.Diagram.

                    // Save the current page as a PNG file
                    diagram.Save(outputPath, saveOptions);

                    pageIndex++;
                }
            }
        }
        catch (Exception ex)
        {
            // Write any Aspose or IO errors to the error console
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}