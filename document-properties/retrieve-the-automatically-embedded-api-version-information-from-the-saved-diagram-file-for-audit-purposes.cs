using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Properties;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Retrieve the embedded API version information
                string version = diagram.Version;
                Console.WriteLine($"Diagram API Version: {version}");

                // Retrieve built‑in document properties for audit purposes
                DocumentProperties props = diagram.DocumentProps; // Correct type
                Console.WriteLine($"Build Number Created: {props.BuildNumberCreated}");
                Console.WriteLine($"Build Number Edited: {props.BuildNumberEdited}");
                Console.WriteLine($"Time Created: {props.TimeCreated}");
                Console.WriteLine($"Time Edited: {props.TimeEdited}");
                Console.WriteLine($"Creator: {props.Creator}");
                Console.WriteLine($"Title: {props.Title}");
            }
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}
