using System;
using System.IO;
using System.Threading.Tasks;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output folders.
        string inputFolder = "input";
        string outputFolder = "output";

        // Verify the input folder exists.
        if (!Directory.Exists(inputFolder))
        {
            Console.Error.WriteLine($"Input folder does not exist: {inputFolder}");
            return;
        }

        // Ensure the output folder exists.
        Directory.CreateDirectory(outputFolder);

        // Get all Visio files in the input folder.
        string[] visioFiles = Directory.GetFiles(inputFolder, "*.vsdx");

        // Object used for thread‑safe console logging.
        object consoleLock = new object();

        // Convert each file in parallel.
        Parallel.ForEach(visioFiles, filePath =>
        {
            string fileName = Path.GetFileNameWithoutExtension(filePath);
            string outputPath = Path.Combine(outputFolder, fileName + ".pdf");

            try
            {
                // Log start of conversion.
                lock (consoleLock)
                {
                    Console.WriteLine($"Starting conversion: {fileName}");
                }

                // Load the Visio diagram.
                Diagram diagram = new Diagram(filePath);

                // Prepare PDF save options (example: include hidden pages).
                PdfSaveOptions pdfOptions = new PdfSaveOptions();
                pdfOptions.ExportHiddenPage = true;

                // Save the diagram as PDF.
                diagram.Save(outputPath, pdfOptions);

                // Log successful conversion.
                lock (consoleLock)
                {
                    Console.WriteLine($"Successfully converted: {fileName} -> {outputPath}");
                }
            }
            catch (Exception ex)
            {
                // Log any errors that occur during conversion.
                lock (consoleLock)
                {
                    Console.Error.WriteLine($"Error converting file '{filePath}': {ex.Message}");
                }
            }
        });
    }
}