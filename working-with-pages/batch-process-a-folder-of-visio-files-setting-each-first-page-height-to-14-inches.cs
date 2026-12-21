using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input folder containing Visio files
        string inputFolder = "input";

        // Verify the input folder exists
        if (!Directory.Exists(inputFolder))
        {
            Console.Error.WriteLine($"Input folder does not exist: {inputFolder}");
            return;
        }

        // Get all Visio files (VSDX) in the folder
        string[] visioFiles = Directory.GetFiles(inputFolder, "*.vsdx");

        // Process each file
        foreach (string filePath in visioFiles)
        {
            try
            {
                // Load the Visio diagram
                Diagram diagram = new Diagram(filePath);

                // Ensure the diagram has at least one page
                if (diagram.Pages.Count > 0)
                {
                    // Access the first page
                    Page firstPage = diagram.Pages[0];

                    // Set the page height to 14 inches
                    firstPage.PageSheet.PageProps.PageHeight.Value = 14.0;
                }

                // Save the modified diagram back to the same file
                diagram.Save(filePath, SaveFileFormat.Vsdx);
            }
            catch (Exception ex)
            {
                // Report any errors for the current file
                Console.Error.WriteLine($"Error processing file '{filePath}': {ex.Message}");
            }
        }
    }
}