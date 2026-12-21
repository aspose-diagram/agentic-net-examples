using System;
using System.IO;
using System.Diagnostics;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Define input Visio file path.
        string inputPath = "input.vsdx";

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Helper method to get current private memory size.
        long GetMemoryUsage()
        {
            Process current = Process.GetCurrentProcess();
            current.Refresh();
            return current.PrivateMemorySize64;
        }

        // Force garbage collection before measuring baseline memory.
        GC.Collect();
        GC.WaitForPendingFinalizers();
        long memoryBeforeLoad = GetMemoryUsage();

        try
        {
            // Load the Visio diagram inside a using block to ensure proper disposal.
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Refresh the diagram to ensure any linked data is processed.
                diagram.Refresh();

                // Force garbage collection after loading.
                GC.Collect();
                GC.WaitForPendingFinalizers();
                long memoryAfterLoad = GetMemoryUsage();

                // Output memory usage information.
                Console.WriteLine($"Memory before loading: {memoryBeforeLoad / 1024 / 1024} MB");
                Console.WriteLine($"Memory after loading and refresh: {memoryAfterLoad / 1024 / 1024} MB");
                Console.WriteLine($"Memory increase: {(memoryAfterLoad - memoryBeforeLoad) / 1024 / 1024} MB");
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error stream.
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}