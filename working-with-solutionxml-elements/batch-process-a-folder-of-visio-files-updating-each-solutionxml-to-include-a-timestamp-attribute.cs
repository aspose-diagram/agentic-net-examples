using System;
using System.IO;
using System.Xml.Linq;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input folder containing Visio files
        string inputFolder = "input";
        // Output folder for processed Visio files
        string outputFolder = "output";

        // Verify input folder exists
        if (!Directory.Exists(inputFolder))
        {
            Console.Error.WriteLine($"Input folder does not exist: {inputFolder}");
            return;
        }

        // Ensure output folder exists
        Directory.CreateDirectory(outputFolder);

        // Get all Visio files in the input folder (using .vsdx extension)
        string[] visioFiles = Directory.GetFiles(inputFolder, "*.vsdx");

        foreach (string inputPath in visioFiles)
        {
            // Build output file path preserving the original file name
            string outputPath = Path.Combine(outputFolder, Path.GetFileName(inputPath));

            try
            {
                // Load the Visio diagram
                Diagram diagram = new Diagram(inputPath);

                // Iterate over each SolutionXML element
                foreach (SolutionXML solXml in diagram.SolutionXMLs)
                {
                    // Parse the existing XML value
                    XDocument xmlDoc;
                    try
                    {
                        xmlDoc = XDocument.Parse(solXml.XmlValue);
                    }
                    catch (Exception ex)
                    {
                        Console.Error.WriteLine($"Failed to parse SolutionXML '{solXml.Name}' in file '{inputPath}': {ex.Message}");
                        continue;
                    }

                    // Add or update the timestamp attribute with current UTC time
                    XElement root = xmlDoc.Root;
                    if (root != null)
                    {
                        root.SetAttributeValue("timestamp", DateTime.UtcNow.ToString("o"));
                        // Save the modified XML back to the SolutionXML element
                        solXml.XmlValue = xmlDoc.ToString();
                    }
                }

                // Save the modified diagram to the output path
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error processing file '{inputPath}': {ex.Message}");
            }
        }
    }
}