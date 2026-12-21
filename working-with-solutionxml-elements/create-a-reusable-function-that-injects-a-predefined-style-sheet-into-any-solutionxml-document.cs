using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths.
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram from the input file.
            Diagram diagram = new Diagram(inputPath);

            // Inject the predefined style sheet into the diagram.
            InjectPredefinedStyleSheet(diagram);

            // Save the modified diagram to the output file.
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Write any errors that occur during processing.
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }

    /// <summary>
    /// Adds a predefined StyleSheet to the diagram and stores its definition
    /// inside a SolutionXML element.
    /// </summary>
    /// <param name="diagram">The diagram to modify.</param>
    static void InjectPredefinedStyleSheet(Diagram diagram)
    {
        // Create a new StyleSheet with a predefined name.
        StyleSheet styleSheet = new StyleSheet();
        styleSheet.Name = "MyPredefinedStyle";

        // Add the StyleSheet to the diagram's collection.
        diagram.StyleSheets.Add(styleSheet);

        // Create a SolutionXML element that contains the style sheet definition.
        SolutionXML solutionXml = new SolutionXML();
        solutionXml.Name = "PredefinedStyleSheet";
        solutionXml.XmlValue = "<StyleSheet name=\"MyPredefinedStyle\" />";

        // Add the SolutionXML element to the diagram.
        diagram.SolutionXMLs.Add(solutionXml);
    }
}