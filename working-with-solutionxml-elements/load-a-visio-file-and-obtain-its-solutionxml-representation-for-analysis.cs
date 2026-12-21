using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Define the input Visio file path.
        string inputPath = "input.vsdx";

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram from the specified file.
            Diagram diagram = new Diagram(inputPath);

            // Iterate over all SolutionXML elements in the diagram.
            foreach (SolutionXML solutionXml in diagram.SolutionXMLs)
            {
                // Output the name of the SolutionXML element.
                Console.WriteLine($"Name: {solutionXml.Name}");
                // Output the XML content stored in the element.
                Console.WriteLine($"XML Value: {solutionXml.XmlValue}");
                Console.WriteLine(); // Add an empty line for readability.
            }
        }
        catch (Exception ex)
        {
            // Write any errors that occur during processing to the error stream.
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}