using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file containing SolutionXML elements.
        string inputPath = "input.vsdx";
        // Output CSV file that will contain the extracted data.
        string outputPath = "output.csv";

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram inside a using block as required by the API.
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Open a StreamWriter for the CSV output.
                using (StreamWriter writer = new StreamWriter(outputPath, false))
                {
                    // Write CSV header.
                    writer.WriteLine("Name,XmlValue");

                    // Iterate over all SolutionXML elements in the document.
                    foreach (SolutionXML solutionXml in diagram.SolutionXMLs)
                    {
                        // Retrieve the name and XML content.
                        string name = solutionXml.Name ?? string.Empty;
                        string xml = solutionXml.XmlValue ?? string.Empty;

                        // Escape double quotes by doubling them.
                        string escapedName = name.Replace("\"", "\"\"");
                        string escapedXml = xml.Replace("\"", "\"\"");

                        // Enclose fields in double quotes to handle commas and newlines.
                        writer.WriteLine($"\"{escapedName}\",\"{escapedXml}\"");
                    }
                }
            }

            Console.WriteLine($"Extraction completed successfully. CSV saved to: {outputPath}");
        }
        catch (Exception ex)
        {
            // Write any errors that occur during processing.
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}