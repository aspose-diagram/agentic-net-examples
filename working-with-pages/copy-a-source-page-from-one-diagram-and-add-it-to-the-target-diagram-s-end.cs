using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input diagram containing the page to copy
        string inputPath = "input.vsdx";
        // Target diagram that will receive the copied page
        string secondPath = "target.vsdx";
        // Output diagram after the page has been added
        string outputPath = "output.vsdx";

        // Verify source files exist
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }
        if (!File.Exists(secondPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {secondPath}");
            return;
        }

        try
        {
            // Load source diagram
            using (Diagram sourceDiagram = new Diagram(inputPath))
            {
                // Load target diagram
                using (Diagram targetDiagram = new Diagram(secondPath))
                {
                    // Copy masters from source to target (avoid duplicates by simple add)
                    foreach (Master srcMaster in sourceDiagram.Masters)
                    {
                        // Add master; if a master with same name exists, Aspose will handle it internally
                        targetDiagram.Masters.Add(srcMaster);
                    }

                    // Retrieve the first page from the source diagram
                    Page sourcePage = sourceDiagram.Pages[0];

                    // Create a new page in the target diagram and copy the source page content
                    Page newPage = new Page();
                    newPage.Copy(sourcePage);

                    // Add the copied page to the end of the target diagram's pages collection
                    targetDiagram.Pages.Add(newPage);

                    // Save the modified target diagram to the output file
                    targetDiagram.Save(outputPath, SaveFileFormat.Vsdx);
                }
            }

            Console.WriteLine("Page copied successfully.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}