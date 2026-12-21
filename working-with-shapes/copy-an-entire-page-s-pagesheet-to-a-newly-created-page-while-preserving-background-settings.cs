using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file containing the source page.
        string inputPath = "input.vsdx";
        // Output Visio file with the copied page added.
        string outputPath = "output.vsdx";

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the source diagram inside a using block.
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Ensure the diagram has at least one page to copy.
                if (diagram.Pages.Count == 0)
                {
                    Console.Error.WriteLine("The diagram contains no pages to copy.");
                    return;
                }

                // Get the first page (or any specific page) to be copied.
                Page sourcePage = diagram.Pages[0];

                // Create a new blank page instance.
                Page newPage = new Page();

                // Copy the entire PageSheet (including background settings) from the source page.
                newPage.Copy(sourcePage);

                // Optionally give the new page a distinct name.
                newPage.Name = "CopiedPage";

                // Add the newly created page to the diagram's page collection.
                diagram.Pages.Add(newPage);

                // Save the modified diagram to the output file.
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Write any errors that occur during processing.
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}