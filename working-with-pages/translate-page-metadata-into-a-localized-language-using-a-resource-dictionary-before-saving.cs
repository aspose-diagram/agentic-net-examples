using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // Output Visio file path
        string outputPath = "output.vsdx";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Define a simple resource dictionary for localization (e.g., English to Spanish)
        var translations = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { "Home", "Inicio" },
            { "Overview", "Resumen" },
            { "Details", "Detalles" },
            { "Summary", "Sumario" },
            { "Report", "Informe" }
            // Add more key/value pairs as needed
        };

        try
        {
            // Load the diagram inside a using block as required
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate over each page in the diagram
                foreach (Page page in diagram.Pages)
                {
                    // Translate the page name if a translation exists
                    if (!string.IsNullOrEmpty(page.Name) && translations.TryGetValue(page.Name, out string localizedName))
                    {
                        page.Name = localizedName;
                    }

                    // If the page has a comment (metadata), translate it as well
                    // Note: The Comment property may not exist in all versions; guard with reflection if needed.
                    // Here we assume a Comment property of type string is available.
                    // Uncomment the following block if such a property exists:
                    /*
                    if (!string.IsNullOrEmpty(page.Comment) && translations.TryGetValue(page.Comment, out string localizedComment))
                    {
                        page.Comment = localizedComment;
                    }
                    */
                }

                // Save the modified diagram to the output path in VSDX format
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