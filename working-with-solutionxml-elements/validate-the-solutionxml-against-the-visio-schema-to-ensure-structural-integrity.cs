using System;
using System.IO;
using System.Xml;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file containing SolutionXML elements
        string inputPath = "input.vsdx";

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

            // Iterate over each SolutionXML element in the document
            foreach (SolutionXML solXml in diagram.SolutionXMLs)
            {
                Console.WriteLine($"Validating SolutionXML: {solXml.Name}");

                // Check for empty XML content
                if (string.IsNullOrWhiteSpace(solXml.XmlValue))
                {
                    Console.WriteLine("  XML content is empty.");
                    continue;
                }

                try
                {
                    // Attempt to parse the XML to ensure it is well‑formed
                    XmlDocument xmlDoc = new XmlDocument();
                    xmlDoc.LoadXml(solXml.XmlValue);
                    Console.WriteLine("  XML is well‑formed.");
                }
                catch (XmlException xe)
                {
                    // Report any parsing errors as validation failures
                    Console.Error.WriteLine($"  Invalid XML in SolutionXML '{solXml.Name}': {xe.Message}");
                }
            }
        }
        catch (Exception ex)
        {
            // Handle any unexpected errors during processing
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}