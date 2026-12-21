using System;
using System.IO;
using System.Diagnostics;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Define the input diagram path.
        string inputPath = "input.vsdx";

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Capture memory usage before loading the diagram.
            long gcMemoryBefore = GC.GetTotalMemory(true);
            Process currentProcess = Process.GetCurrentProcess();
            long privateMemoryBefore = currentProcess.PrivateMemorySize64;

            Console.WriteLine($"Memory before loading: GC={gcMemoryBefore} bytes, Private={privateMemoryBefore} bytes");

            // Load the diagram inside a using block to ensure proper disposal.
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Capture memory usage after loading the diagram.
                long gcMemoryAfter = GC.GetTotalMemory(true);
                long privateMemoryAfter = currentProcess.PrivateMemorySize64;

                Console.WriteLine($"Memory after loading: GC={gcMemoryAfter} bytes, Private={privateMemoryAfter} bytes");

                // Output the number of windows in the loaded diagram.
                int windowCount = diagram.Windows.Count;
                Console.WriteLine($"Diagram contains {windowCount} window(s).");
            }
        }
        catch (Exception ex)
        {
            // Log any errors that occur during loading or measurement.
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}