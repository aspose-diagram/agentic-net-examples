using System;
using System.IO;
using System.Diagnostics;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file
        string inputPath = "input.vsdx";
        // Output PDF files
        string outputPathWithoutMonitor = "output_without_monitor.pdf";
        string outputPathWithMonitor = "output_with_monitor.pdf";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Stopwatch for timing
        Stopwatch sw = new Stopwatch();

        // ------------------------------
        // Conversion without InterruptMonitor
        // ------------------------------
        try
        {
            using (Diagram diagram = new Diagram(inputPath))
            {
                sw.Start();
                diagram.Save(outputPathWithoutMonitor, SaveFileFormat.Pdf);
                sw.Stop();
            }

            Console.WriteLine($"Conversion without InterruptMonitor took: {sw.Elapsed.TotalSeconds} seconds");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during conversion without InterruptMonitor: {ex.Message}");
            return;
        }

        // ------------------------------
        // Conversion with InterruptMonitor
        // ------------------------------
        try
        {
            // Create an InterruptMonitor instance
            InterruptMonitor monitor = new InterruptMonitor();

            // Set up load options with the monitor
            LoadOptions loadOptions = new LoadOptions(LoadFileFormat.Vsdx);
            loadOptions.InterruptMonitor = monitor;

            using (Diagram diagram = new Diagram(inputPath, loadOptions))
            {
                sw.Reset();
                sw.Start();
                diagram.Save(outputPathWithMonitor, SaveFileFormat.Pdf);
                sw.Stop();
            }

            Console.WriteLine($"Conversion with InterruptMonitor took: {sw.Elapsed.TotalSeconds} seconds");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during conversion with InterruptMonitor: {ex.Message}");
            return;
        }
    }
}