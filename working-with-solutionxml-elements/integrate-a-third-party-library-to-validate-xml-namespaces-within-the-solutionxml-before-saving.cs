using System;
using System.IO;
using Aspose.Diagram;
using System.Xml.Linq;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // Output Visio file path
        string outputPath = "output.vsdx";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Validate each SolutionXML element's namespaces
            foreach (SolutionXML solXml in diagram.SolutionXMLs)
            {
                if (!ValidateXmlNamespaces(solXml.XmlValue))
                {
                    Console.Error.WriteLine($"Namespace validation failed for SolutionXML named '{solXml.Name}'.");
                    // Abort saving if validation fails
                    return;
                }
            }

            // Save the diagram after successful validation
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }

    // Validates that the XML is well‑formed and that every element has a namespace defined
    private static bool ValidateXmlNamespaces(string xmlContent)
    {
        if (string.IsNullOrWhiteSpace(xmlContent))
        {
            Console.Error.WriteLine("SolutionXML content is empty.");
            return false;
        }

        try
        {
            XDocument doc = XDocument.Parse(xmlContent);
            foreach (XElement element in doc.Descendants())
            {
                // Check that the element belongs to a namespace
                if (string.IsNullOrEmpty(element.Name.NamespaceName))
                {
                    Console.Error.WriteLine($"Element '{element.Name.LocalName}' lacks a namespace.");
                    return false;
                }
            }
            return true;
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"XML parsing error: {ex.Message}");
            return false;
        }
    }
}