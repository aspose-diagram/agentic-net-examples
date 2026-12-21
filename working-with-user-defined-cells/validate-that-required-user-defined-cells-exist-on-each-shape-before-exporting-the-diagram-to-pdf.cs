using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file and output PDF file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.pdf";

        // Guard against missing input file
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Define the list of required user-defined cell names
        string[] requiredCellNames = new string[] { "CellA", "CellB" };

        try
        {
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                bool validationFailed = false;

                // Iterate through all pages
                foreach (Page page in diagram.Pages)
                {
                    // Iterate through all shapes on the page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip deleted shapes
                        if (shape.Del == BOOL.True)
                            continue;

                        // Check each required cell for the current shape
                        foreach (string requiredName in requiredCellNames)
                        {
                            bool cellExists = false;

                            // Iterate through user-defined cells of the shape
                            foreach (User userCell in shape.Users)
                            {
                                if (userCell.NameU == requiredName)
                                {
                                    cellExists = true;
                                    break;
                                }
                            }

                            // If a required cell is missing, report it
                            if (!cellExists)
                            {
                                Console.Error.WriteLine($"Shape ID {shape.ID} on page {page.ID} is missing required user-defined cell \"{requiredName}\".");
                                validationFailed = true;
                            }
                        }
                    }
                }

                // Abort export if validation failed
                if (validationFailed)
                {
                    Console.Error.WriteLine("Validation failed. Diagram will not be exported to PDF.");
                    return;
                }

                // Configure PDF save options (default settings)
                PdfSaveOptions pdfOptions = new PdfSaveOptions();

                // Export the diagram to PDF
                diagram.Save(outputPath, pdfOptions);
                Console.WriteLine($"Diagram successfully exported to PDF: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}