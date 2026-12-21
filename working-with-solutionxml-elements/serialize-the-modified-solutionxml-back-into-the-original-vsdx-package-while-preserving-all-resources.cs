using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // Output Visio file path (preserves original resources)
        string outputPath = "output.vsdx";

        // Verify the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Define the SolutionXML element to add or update
                string targetName = "MySolutionData";
                string newXml = "<data><value>123</value></data>";

                // Check if an element with the same name already exists
                bool found = false;
                foreach (SolutionXML s in diagram.SolutionXMLs)
                {
                    if (s.Name == targetName)
                    {
                        // Update existing element
                        s.XmlValue = newXml;
                        found = true;
                        break;
                    }
                }

                // If not found, create and add a new SolutionXML element
                if (!found)
                {
                    SolutionXML sol = new SolutionXML();
                    sol.Name = targetName;
                    sol.XmlValue = newXml;
                    diagram.SolutionXMLs.Add(sol);
                }

                // Save the modified diagram back to a VSDX package, preserving all resources
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}