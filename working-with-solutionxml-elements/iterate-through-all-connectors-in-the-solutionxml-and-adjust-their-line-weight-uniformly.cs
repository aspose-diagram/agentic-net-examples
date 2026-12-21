using System;
using System.IO;
using Aspose.Diagram;
using System.Xml.Linq;

class Program
{
    static void Main(string[] args)
    {
        // Input and output file paths, and desired uniform line weight
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";
        double lineWeight = 0.02;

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
                // Iterate over each SolutionXML element in the diagram
                foreach (SolutionXML solXml in diagram.SolutionXMLs)
                {
                    // Parse the XML content of the SolutionXML
                    XDocument doc;
                    try
                    {
                        doc = XDocument.Parse(solXml.XmlValue);
                    }
                    catch (Exception ex)
                    {
                        Console.Error.WriteLine($"Failed to parse SolutionXML '{solXml.Name}': {ex.Message}");
                        continue;
                    }

                    // Locate all connector elements (assumed to be named "Connector")
                    foreach (var connector in doc.Descendants("Connector"))
                    {
                        // Set the LineWeight attribute to the uniform value
                        connector.SetAttributeValue("LineWeight", lineWeight);
                    }

                    // Write the modified XML back to the SolutionXML element
                    solXml.XmlValue = doc.ToString(SaveOptions.DisableFormatting);
                }

                // Save the updated diagram to the output file
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}