using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Check if the VBA project is signed
            bool isSigned = diagram.VbaProject.IsSigned;
            Console.WriteLine($"VBA project signed: {isSigned}");

            if (isSigned)
            {
                // Remove all macros (including the VBA project) to eliminate the signature
                diagram.RemoveMacro();
                Console.WriteLine("VBA project removed to clear the digital signature.");
            }
            else
            {
                Console.WriteLine("VBA project is not signed; no removal needed.");
            }

            // Save the diagram without macros (non‑macro format)
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
            Console.WriteLine($"Diagram saved without macros to: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}