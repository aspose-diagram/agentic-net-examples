using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths.
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify that the input Visio file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the existing Visio diagram.
            Diagram diagram = new Diagram(inputPath);

            // Create a custom XML namespace mapping to avoid naming collisions.
            // The XML includes a custom namespace declaration (xmlns:custom).
            string customXml = @"<customRoot xmlns:custom=""http://example.com/custom""><custom:Data>SampleValue</custom:Data></customRoot>";

            // Add a new SolutionXML element with a unique name and the custom XML content.
            SolutionXML solutionXml = new SolutionXML();
            solutionXml.Name = "CustomSolutionData";
            solutionXml.XmlValue = customXml;
            diagram.SolutionXMLs.Add(solutionXml);

            // Optional: List all SolutionXML elements to verify addition.
            Console.WriteLine("Current SolutionXML elements in the diagram:");
            foreach (SolutionXML sXml in diagram.SolutionXMLs)
            {
                Console.WriteLine($"- Name: {sXml.Name}");
                Console.WriteLine($"  XmlValue: {sXml.XmlValue}");
            }

            // Save the modified diagram back to a VSDX file.
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
            Console.WriteLine($"Diagram saved successfully to {outputPath}");
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing.
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}