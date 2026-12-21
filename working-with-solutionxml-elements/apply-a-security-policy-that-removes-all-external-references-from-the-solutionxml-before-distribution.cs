using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths.
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram from the input file.
            Diagram diagram = new Diagram(inputPath);

            // Collect all SolutionXML elements to remove.
            List<SolutionXML> toRemove = new List<SolutionXML>();
            foreach (SolutionXML solXml in diagram.SolutionXMLs)
            {
                toRemove.Add(solXml);
            }

            // Remove each SolutionXML element from the diagram.
            foreach (SolutionXML solXml in toRemove)
            {
                diagram.SolutionXMLs.Remove(solXml);
            }

            // Save the modified diagram to the output file.
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Write any errors to the error console.
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}