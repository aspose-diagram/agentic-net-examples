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

        // Output folder for EPS files
        string outputFolder = "output";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Ensure output directory exists
        Directory.CreateDirectory(outputFolder);

        try
        {
            // Load the Visio diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate through each page in the diagram
                for (int i = 0; i < diagram.Pages.Count; i++)
                {
                    // Prepare save options for a single page export
                    ImageSaveOptions saveOptions = new ImageSaveOptions(SaveFileFormat.Emf);
                    saveOptions.PageIndex = i;      // Export only the current page
                    saveOptions.PageCount = 1;

                    // Construct output file name (EPS not directly supported; using EMF as a vector alternative)
                    string outputPath = Path.Combine(outputFolder, $"Page_{i + 1}.emf");
                    
                    // Save the page as a vector file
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