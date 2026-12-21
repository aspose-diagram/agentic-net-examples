using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsd";

        // Guard: ensure the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Create an InterruptMonitor to allow cancellation
            InterruptMonitor monitor = new InterruptMonitor();

            // Set up LoadOptions with the monitor
            LoadOptions loadOptions = new LoadOptions();
            loadOptions.InterruptMonitor = monitor;

            // Load the diagram using the custom LoadOptions
            Diagram diagram = new Diagram(inputPath, loadOptions);

            // Indicate successful loading
            Console.WriteLine("Diagram loaded successfully.");
        }
        catch (Exception ex)
        {
            // Output any errors that occur during loading
            Console.Error.WriteLine($"Error loading diagram: {ex.Message}");
        }
    }
}