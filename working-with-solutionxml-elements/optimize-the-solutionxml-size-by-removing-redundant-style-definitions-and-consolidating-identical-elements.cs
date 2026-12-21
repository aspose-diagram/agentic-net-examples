using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // Output Visio file path
        string outputPath = "output.vsdx";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram from the input file
            Diagram diagram = new Diagram(inputPath);

            // HashSet to track unique XML values of SolutionXML elements
            HashSet<string> uniqueXml = new HashSet<string>();
            // List to collect duplicate SolutionXML elements for removal
            List<SolutionXML> duplicates = new List<SolutionXML>();

            // Iterate over a snapshot of the SolutionXML collection
            foreach (SolutionXML solXml in diagram.SolutionXMLs)
            {
                // If the XML value has been seen before, mark it as duplicate
                if (!uniqueXml.Add(solXml.XmlValue))
                {
                    duplicates.Add(solXml);
                }
            }

            // Remove all identified duplicate SolutionXML elements
            foreach (SolutionXML dup in duplicates)
            {
                diagram.SolutionXMLs.Remove(dup);
            }

            // Save the optimized diagram to the output file
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}