using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input diagram path
        string inputPath = "input.vsdx";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram
            Diagram diagram = new Diagram(inputPath);

            // NOTE: The EventCalc cell is not supported in the Aspose.Diagram API.
            // Therefore, we cannot validate formulas in that cell.
            // Instead, we inform the user that this validation cannot be performed.
            Console.WriteLine("EventCalc event is not supported by Aspose.Diagram. Validation of its formulas cannot be performed.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}