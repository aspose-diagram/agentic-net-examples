using System;
using System.IO;
using System.Threading;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths.
        string inputPath = "input.vsdx";
        string outputPath = "output.pdf";

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Create an InterruptMonitor to allow cancellation after a timeout.
        InterruptMonitor interruptMonitor = new InterruptMonitor();

        // Start a background thread that will trigger the interrupt after 5 seconds.
        Thread interruptThread = new Thread(() =>
        {
            // Wait for five seconds.
            Thread.Sleep(5000);
            // Signal the interrupt to stop the conversion if it is still running.
            interruptMonitor.Interrupt();
        });
        interruptThread.IsBackground = true;
        interruptThread.Start();

        try
        {
            // Configure load options to use the interrupt monitor.
            LoadOptions loadOptions = new LoadOptions();
            loadOptions.InterruptMonitor = interruptMonitor;

            // Load the diagram with the specified load options.
            Diagram diagram = new Diagram(inputPath, loadOptions);

            // Prepare PDF save options (default settings are sufficient for this example).
            PdfSaveOptions pdfOptions = new PdfSaveOptions();

            // Perform the PDF conversion. The interrupt monitor will abort if the timeout elapses.
            diagram.Save(outputPath, pdfOptions);
            Console.WriteLine($"PDF conversion completed successfully: {outputPath}");
        }
        catch (Exception ex)
        {
            // Output any errors that occurred during loading or saving.
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}