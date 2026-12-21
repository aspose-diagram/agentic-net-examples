using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Properties;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file
        string inputPath = "input.vsdx";

        // Ensure the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram
            Diagram diagram = new Diagram(inputPath);

            // Read the built‑in Author (Creator) property
            string author = diagram.DocumentProps.Creator;

            // Log the author value
            Console.WriteLine($"Author: {author}");
        }
        catch (Exception ex)
        {
            // Output any errors encountered
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}