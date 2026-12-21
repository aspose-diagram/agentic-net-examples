using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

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
            // Load the Visio diagram inside a using block (Diagram implements IDisposable)
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Define the conditional formatting rule as XML
                string conditionalXml = @"
<ConditionalFormatting>
    <Rule>
        <Condition>DataValue &gt; 100</Condition>
        <HighlightColor>#FF0000</HighlightColor>
    </Rule>
</ConditionalFormatting>";

                // Create a SolutionXML instance and set its name and XML content
                SolutionXML solXml = new SolutionXML();
                solXml.Name = "ConditionalFormatting";
                solXml.XmlValue = conditionalXml;

                // Add the SolutionXML element to the diagram
                diagram.SolutionXMLs.Add(solXml);

                // Save the modified diagram in VSDX format
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error stream
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}