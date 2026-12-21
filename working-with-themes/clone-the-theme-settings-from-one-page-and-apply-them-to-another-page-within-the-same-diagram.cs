using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input and output file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram from the input file
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Ensure there are at least two pages to copy the theme between
                if (diagram.Pages.Count < 2)
                {
                    Console.Error.WriteLine("The diagram must contain at least two pages.");
                    return;
                }

                // Get the source page (the page to copy the theme from)
                Page sourcePage = diagram.Pages[0];

                // Get the target page (the page to apply the copied theme to)
                Page targetPage = diagram.Pages[1];

                // Clone the entire page content, including theme settings, from source to target
                // The Copy method copies all page properties such as PresetTheme and PresetThemeVariant
                targetPage.Copy(sourcePage);

                // Save the modified diagram to the output file
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}