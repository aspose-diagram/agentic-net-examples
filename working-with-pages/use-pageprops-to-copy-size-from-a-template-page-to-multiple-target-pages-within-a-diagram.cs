using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file containing the template page and target pages
        string inputPath = "input.vsdx";
        // Output Visio file after copying page sizes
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
            Diagram diagram = new Diagram(inputPath);

            // Find the template page by name (e.g., "Template")
            Page templatePage = null;
            foreach (Page page in diagram.Pages)
            {
                if (string.Equals(page.Name, "Template", StringComparison.OrdinalIgnoreCase))
                {
                    templatePage = page;
                    break;
                }
            }

            if (templatePage == null)
            {
                Console.Error.WriteLine("Template page named 'Template' was not found in the diagram.");
                return;
            }

            // Retrieve width and height from the template page
            double templateWidth = templatePage.PageSheet.PageProps.PageWidth.Value;
            double templateHeight = templatePage.PageSheet.PageProps.PageHeight.Value;

            // Copy the size to all other pages
            foreach (Page page in diagram.Pages)
            {
                // Skip the template page itself
                if (page == templatePage)
                    continue;

                // Set the page width and height to match the template
                page.PageSheet.PageProps.PageWidth.Value = templateWidth;
                page.PageSheet.PageProps.PageHeight.Value = templateHeight;
            }

            // Save the modified diagram to the output file
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}