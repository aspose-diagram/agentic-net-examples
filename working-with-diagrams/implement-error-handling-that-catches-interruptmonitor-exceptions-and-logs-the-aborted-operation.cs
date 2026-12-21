using System;
using System.IO;
using System.Threading;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output paths.
        string inputPath = "input.vsdx";
        string outputPath = "output.pdf";

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Create an InterruptMonitor to allow aborting long operations.
        InterruptMonitor monitor = new InterruptMonitor();

        // Start a background thread that will interrupt the operation after a short delay.
        Thread interruptThread = new Thread(() =>
        {
            // Wait briefly before triggering the interrupt.
            Thread.Sleep(500);
            monitor.Interrupt();
        });
        interruptThread.Start();

        try
        {
            // Prepare load options and assign the interrupt monitor.
            LoadOptions loadOptions = new LoadOptions(LoadFileFormat.Vsdx);
            loadOptions.InterruptMonitor = monitor;

            // Load the diagram with monitoring enabled.
            Diagram diagram = new Diagram(inputPath, loadOptions);

            // Prepare PDF save options (no special settings needed here).
            PdfSaveOptions saveOptions = new PdfSaveOptions();

            // Save the diagram to PDF. The interrupt monitor can also be assigned here if needed.
            diagram.Save(outputPath, saveOptions);
        }
        catch (Exception ex)
        {
            // Log that the operation was aborted due to an interrupt.
            Console.Error.WriteLine($"Operation aborted: {ex.Message}");
        }
        finally
        {
            // Ensure the interrupt thread has finished.
            interruptThread.Join();
        }
    }
}