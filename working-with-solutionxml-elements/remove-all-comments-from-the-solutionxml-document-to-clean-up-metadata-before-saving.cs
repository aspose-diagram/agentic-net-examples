using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Aspose.Diagram;
using System.Xml.Linq;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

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

            // Iterate over each SolutionXML element in the diagram
            foreach (SolutionXML solXml in diagram.SolutionXMLs)
            {
                // Skip if there is no XML content
                if (string.IsNullOrEmpty(solXml.XmlValue))
                    continue;

                try
                {
                    // Parse the XML value
                    XDocument xDoc = XDocument.Parse(solXml.XmlValue);

                    // Find and remove all XML comment nodes
                    List<XComment> comments = xDoc.DescendantNodes().OfType<XComment>().ToList();
                    foreach (XComment comment in comments)
                    {
                        comment.Remove();
                    }

                    // Update the SolutionXML with the cleaned XML
                    solXml.XmlValue = xDoc.ToString();
                }
                catch (Exception ex)
                {
                    // Log parsing errors but continue processing other SolutionXML elements
                    Console.Error.WriteLine($"Failed to process SolutionXML '{solXml.Name}': {ex.Message}");
                }
            }

            // Save the cleaned diagram to the output file
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Log any unexpected errors
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}