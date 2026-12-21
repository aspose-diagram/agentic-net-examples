using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // JSON file containing diagram elements to merge
        string jsonPath = "elements.json";
        // Output Visio file path
        string outputPath = "output.vsdx";

        // Verify input Visio file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Verify JSON file exists
        if (!File.Exists(jsonPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {jsonPath}");
            return;
        }

        // Load the diagram inside a using block
        try
        {
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Read and deserialize JSON content
                string jsonContent = File.ReadAllText(jsonPath);
                List<SolutionXmlItem> items = JsonSerializer.Deserialize<List<SolutionXmlItem>>(jsonContent);

                if (items != null)
                {
                    // Iterate over each JSON item and merge into SolutionXML collection
                    foreach (SolutionXmlItem item in items)
                    {
                        bool found = false;
                        // Search for existing SolutionXML with the same Name
                        foreach (SolutionXML existing in diagram.SolutionXMLs)
                        {
                            if (existing.Name == item.Name)
                            {
                                // Update existing XML value
                                existing.XmlValue = item.XmlValue;
                                found = true;
                                break;
                            }
                        }

                        // If not found, add a new SolutionXML element
                        if (!found)
                        {
                            SolutionXML newSol = new SolutionXML();
                            newSol.Name = item.Name;
                            newSol.XmlValue = item.XmlValue;
                            diagram.SolutionXMLs.Add(newSol);
                        }
                    }
                }

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }

    // Helper class matching the expected JSON structure
    private class SolutionXmlItem
    {
        public string Name { get; set; }
        public string XmlValue { get; set; }
    }
}