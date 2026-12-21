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

        // Guard to ensure the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Keyword to search for inside SolutionXML elements
        string keyword = "KeywordToFind";

        try
        {
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Flag to indicate if any matching shapes were found
            bool anyMatch = false;

            // Iterate over all SolutionXML elements in the document
            foreach (SolutionXML solutionXml in diagram.SolutionXMLs)
            {
                // Check if the XML content contains the keyword (case‑insensitive)
                if (solutionXml.XmlValue != null && solutionXml.XmlValue.IndexOf(keyword, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    // Attempt to parse the XML to extract shape IDs
                    try
                    {
                        XDocument xDoc = XDocument.Parse(solutionXml.XmlValue);
                        // Look for any attribute named "ShapeID" or "ID" that can be parsed as a long
                        foreach (XElement elem in xDoc.Descendants())
                        {
                            XAttribute shapeIdAttr = elem.Attribute("ShapeID") ?? elem.Attribute("ID");
                            if (shapeIdAttr != null && long.TryParse(shapeIdAttr.Value, out long shapeId))
                            {
                                Console.WriteLine($"Found shape ID {shapeId} in SolutionXML \"{solutionXml.Name}\" containing the keyword.");
                                anyMatch = true;
                            }
                        }
                    }
                    catch (Exception parseEx)
                    {
                        // If XML parsing fails, report the issue but continue processing other SolutionXMLs
                        Console.Error.WriteLine($"Failed to parse SolutionXML \"{solutionXml.Name}\": {parseEx.Message}");
                    }
                }
            }

            if (!anyMatch)
            {
                Console.WriteLine("No shapes containing the specified keyword were found in any SolutionXML elements.");
            }
        }
        catch (Exception ex)
        {
            // Report any errors that occur during loading or processing
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}