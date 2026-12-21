using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths.
        string inputPath = "input.vsdx";
        string outputPath = "output.json";

        // Verify that the input Visio file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram inside a using block.
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Prepare a list to hold the SolutionXML data.
                List<SolutionXmlDto> solutionData = new List<SolutionXmlDto>();

                // Iterate over all SolutionXML elements in the diagram.
                foreach (SolutionXML solutionXml in diagram.SolutionXMLs)
                {
                    // Add each element's name and XML value to the list.
                    solutionData.Add(new SolutionXmlDto
                    {
                        Name = solutionXml.Name,
                        XmlValue = solutionXml.XmlValue
                    });
                }

                // Configure JSON serialization options for formatted output.
                JsonSerializerOptions jsonOptions = new JsonSerializerOptions
                {
                    WriteIndented = true
                };

                // Serialize the list to a JSON string.
                string jsonContent = JsonSerializer.Serialize(solutionData, jsonOptions);

                // Write the JSON content to the output file.
                File.WriteAllText(outputPath, jsonContent);
            }
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing.
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}

// DTO class representing a SolutionXML element for JSON serialization.
class SolutionXmlDto
{
    public string Name { get; set; }
    public string XmlValue { get; set; }
}