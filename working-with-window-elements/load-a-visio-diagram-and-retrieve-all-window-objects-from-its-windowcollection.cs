using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Define the input Visio file path
        string inputPath = "input.vsdx";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Check whether the diagram contains any windows
                if (diagram.Windows == null || diagram.Windows.Count == 0)
                {
                    Console.WriteLine("No windows found in the diagram.");
                    return;
                }

                // Iterate through each Window object and output its properties
                foreach (Window window in diagram.Windows)
                {
                    Console.WriteLine($"Window ID: {window.ID}");
                    Console.WriteLine($"Window Type: {window.WindowType}");
                    Console.WriteLine($"Window State: {window.WindowState}");
                    Console.WriteLine($"Width: {window.WindowWidth}");
                    Console.WriteLine($"Height: {window.WindowHeight}");
                    Console.WriteLine(new string('-', 20));
                }
            }
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}