using System;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file containing SolutionXML elements
        string inputPath = "input.vsdx";

        // Verify that the input file exists before proceeding
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram inside a using block as required by the API
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate over each SolutionXML element stored in the diagram
                foreach (SolutionXML solutionXml in diagram.SolutionXMLs)
                {
                    // Skip empty or null XML content
                    if (string.IsNullOrWhiteSpace(solutionXml.XmlValue))
                        continue;

                    // Parse the XML string into an XDocument for LINQ to XML queries
                    XDocument xDoc = XDocument.Parse(solutionXml.XmlValue);

                    // Example query: retrieve all <Shape> elements that have a "Name" attribute
                    var shapeInfo = xDoc.Descendants("Shape")
                                        .Where(e => e.Attribute("Name") != null)
                                        .Select(e => new
                                        {
                                            Name = e.Attribute("Name")?.Value,
                                            Id = e.Attribute("ID")?.Value
                                        });

                    // Output the queried shape information
                    foreach (var info in shapeInfo)
                    {
                        Console.WriteLine($"Shape ID: {info.Id}, Name: {info.Name}");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            // Write any errors that occur during processing to the error stream
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}