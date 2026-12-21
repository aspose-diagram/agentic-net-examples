using System;
using System.IO;
using System.Threading;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // Output Visio file path (used to verify successful load)
        string outputPath = "output.vsdx";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Create an InterruptMonitor instance
            InterruptMonitor monitor = new InterruptMonitor();

            // Set up a timer thread that will interrupt after 10 seconds
            Thread interruptThread = new Thread(() =>
            {
                // Wait for 10,000 milliseconds (10 seconds)
                Thread.Sleep(10000);
                // Trigger the interrupt
                monitor.Interrupt();
            });
            interruptThread.IsBackground = true;
            interruptThread.Start();

            // Configure LoadOptions with the interrupt monitor
            LoadOptions loadOptions = new LoadOptions();
            loadOptions.InterruptMonitor = monitor;

            // Load the diagram using the configured LoadOptions
            Diagram diagram = new Diagram(inputPath, loadOptions);

            // Save the diagram to verify successful loading (optional)
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Output any errors, including interruption due to timeout
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}