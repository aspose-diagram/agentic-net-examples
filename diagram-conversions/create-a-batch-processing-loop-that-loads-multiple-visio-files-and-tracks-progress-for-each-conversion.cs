using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input folder containing Visio files
        string inputFolder = "input";
        // Output folder for converted PDFs
        string outputFolder = "output";

        // Verify the input folder exists
        if (!Directory.Exists(inputFolder))
        {
            Console.Error.WriteLine($"Input folder does not exist: {inputFolder}");
            return;
        }

        // Ensure the output folder exists
        Directory.CreateDirectory(outputFolder);

        // Retrieve all .vsdx files from the input folder
        string[] visioFiles = Directory.GetFiles(inputFolder, "*.vsdx");
        int totalFiles = visioFiles.Length;
        if (totalFiles == 0)
        {
            Console.WriteLine("No Visio files found to process.");
            return;
        }

        // Process each Visio file sequentially
        for (int i = 0; i < totalFiles; i++)
        {
            string inputPath = visioFiles[i];
            string fileName = Path.GetFileName(inputPath);
            Console.WriteLine($"Processing ({i + 1}/{totalFiles}): {fileName}");

            try
            {
                // Load the Visio diagram
                Diagram diagram = new Diagram(inputPath);

                // Configure PDF save options with a page‑saving callback for progress tracking
                PdfSaveOptions pdfOptions = new PdfSaveOptions();
                pdfOptions.PageSavingCallback = new ProgressCallback(fileName);

                // Determine the output PDF path
                string outputPath = Path.Combine(outputFolder, Path.GetFileNameWithoutExtension(fileName) + ".pdf");

                // Save the diagram as PDF using the configured options
                diagram.Save(outputPath, pdfOptions);
                Console.WriteLine($"Saved PDF: {outputPath}");
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error processing file '{fileName}': {ex.Message}");
            }
        }

        Console.WriteLine("Batch processing completed.");
    }
}

// Implements IPageSavingCallback to report per‑page progress during PDF conversion
class ProgressCallback : IPageSavingCallback
{
    private readonly string _fileName;

    public ProgressCallback(string fileName)
    {
        _fileName = fileName;
    }

    // Called before a page starts saving
    public void PageStartSaving(PageStartSavingArgs args)
    {
        Console.WriteLine($"[{_fileName}] Starting page {args.PageIndex + 1} of {args.PageCount}...");
    }

    // Called after a page has finished saving
    public void PageEndSaving(PageEndSavingArgs args)
    {
        Console.WriteLine($"[{_fileName}] Finished page {args.PageIndex + 1}.");
        // Continue processing remaining pages
        args.HasMorePages = true; // Property expects a bool, not Aspose BOOL
    }
}