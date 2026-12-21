using System;
using System.IO;
using System.Xml;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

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

        Diagram diagram = null;

        // Load the Visio diagram with error handling.
        try
        {
            diagram = new Diagram(inputPath);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to load diagram: {ex.Message}");
            return;
        }

        // Iterate through all SolutionXML elements to validate their XML content.
        foreach (SolutionXML solutionXml in diagram.SolutionXMLs)
        {
            try
            {
                // Attempt to parse the stored XML value.
                XmlDocument xmlDoc = new XmlDocument();
                xmlDoc.LoadXml(solutionXml.XmlValue);
                // If parsing succeeds, optionally log success (commented out to keep output clean).
                // Console.WriteLine($"SolutionXML '{solutionXml.Name}' is well-formed.");
            }
            catch (XmlException xmlEx)
            {
                // Log detailed diagnostics for malformed XML.
                Console.Error.WriteLine($"Malformed SolutionXML detected. Name: '{solutionXml.Name}'. Error: {xmlEx.Message}");
            }
            catch (Exception ex)
            {
                // Catch any other unexpected errors during XML processing.
                Console.Error.WriteLine($"Error processing SolutionXML '{solutionXml.Name}': {ex.Message}");
            }
        }

        // Save the diagram (even if some SolutionXML entries were malformed) with error handling.
        try
        {
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to save diagram: {ex.Message}");
        }
    }
}