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

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram within a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate through each SolutionXML element stored in the document
                foreach (SolutionXML solutionXml in diagram.SolutionXMLs)
                {
                    // Skip empty XML values
                    if (string.IsNullOrEmpty(solutionXml.XmlValue))
                    {
                        continue;
                    }

                    // Parse the XML content of the SolutionXML element
                    XDocument xDoc = XDocument.Parse(solutionXml.XmlValue);

                    // Find all Shape nodes and extract their ID and Name attributes
                    foreach (XElement shapeElement in xDoc.Descendants("Shape"))
                    {
                        XAttribute idAttribute = shapeElement.Attribute("ID");
                        XAttribute nameAttribute = shapeElement.Attribute("Name");

                        // Ensure both attributes are present
                        if (idAttribute == null || nameAttribute == null)
                        {
                            continue;
                        }

                        // Output the shape ID and name
                        Console.WriteLine($"Shape ID: {idAttribute.Value}, Name: {nameAttribute.Value}");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            // Report any errors that occur during processing
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}