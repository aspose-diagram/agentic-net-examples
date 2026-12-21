using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths.
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block to ensure proper disposal.
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate through all pages using an index to determine odd/even numbering.
                for (int i = 0; i < diagram.Pages.Count; i++)
                {
                    // Retrieve the current page (1‑based page number is i + 1).
                    Page page = diagram.Pages[i];

                    // Apply a custom ScaleX value to odd‑numbered pages.
                    if ((i + 1) % 2 == 1) // odd page
                    {
                        // Example scaling factor; adjust as needed.
                        page.PageSheet.PrintProps.ScaleX.Value = 2.0;
                    }
                    else
                    {
                        // Even pages retain the default scaling (typically 1.0).
                        // Explicitly setting to 1.0 is optional; omitted to keep defaults.
                    }
                }

                // Save the modified diagram to the output file in VSDX format.
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing.
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}