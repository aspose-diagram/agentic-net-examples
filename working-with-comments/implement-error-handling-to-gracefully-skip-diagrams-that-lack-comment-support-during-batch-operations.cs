using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input folder containing diagrams to process
        string inputFolder = "input";
        // Output folder where processed files will be saved
        string outputFolder = "output";

        // Verify input folder exists
        if (!Directory.Exists(inputFolder))
        {
            Console.Error.WriteLine($"Input folder does not exist: {inputFolder}");
            return;
        }

        // Ensure output folder exists
        Directory.CreateDirectory(outputFolder);

        // Get all Visio files in the input folder (VSDX format)
        string[] diagramFiles = Directory.GetFiles(inputFolder, "*.vsdx");

        // Iterate over each diagram file
        foreach (string filePath in diagramFiles)
        {
            try
            {
                // Load diagram inside a using block as required
                using (Diagram diagram = new Diagram(filePath))
                {
                    bool hasComments = false;

                    // Check each page for the presence of annotations (comments)
                    foreach (Page page in diagram.Pages)
                    {
                        if (page.PageSheet != null &&
                            page.PageSheet.Annotations != null &&
                            page.PageSheet.Annotations.Count > 0)
                        {
                            hasComments = true;
                            break;
                        }
                    }

                    // If no comments are found, skip this diagram gracefully
                    if (!hasComments)
                    {
                        Console.WriteLine($"Skipping file (no comments): {Path.GetFileName(filePath)}");
                        continue;
                    }

                    // Prepare output file path (PDF format)
                    string outputPath = Path.Combine(outputFolder, Path.GetFileNameWithoutExtension(filePath) + ".pdf");

                    // Create PDF save options (default settings)
                    PdfSaveOptions pdfOptions = new PdfSaveOptions();

                    // Save the diagram as PDF
                    diagram.Save(outputPath, pdfOptions);

                    Console.WriteLine($"Processed and saved: {outputPath}");
                }
            }
            catch (Exception ex)
            {
                // Log any errors and continue with the next file
                Console.Error.WriteLine($"Error processing {Path.GetFileName(filePath)}: {ex.Message}");
            }
        }
    }
}