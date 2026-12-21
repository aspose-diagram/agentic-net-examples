using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // Output Visio file path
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

            // Define version information to store
            string versionInfo = "1.0.0";
            // Build simple XML content for the SolutionXML element
            string xmlContent = $"<Version>{versionInfo}</Version>";

            // Try to find an existing SolutionXML element with the target name
            bool found = false;
            foreach (SolutionXML sol in diagram.SolutionXMLs)
            {
                if (sol.Name == "VersionInfo")
                {
                    // Update the existing element's XML value
                    sol.XmlValue = xmlContent;
                    found = true;
                    break;
                }
            }

            // If not found, create a new SolutionXML element and add it to the diagram
            if (!found)
            {
                SolutionXML solXml = new SolutionXML();
                solXml.Name = "VersionInfo";
                solXml.XmlValue = xmlContent;
                diagram.SolutionXMLs.Add(solXml);
            }

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}