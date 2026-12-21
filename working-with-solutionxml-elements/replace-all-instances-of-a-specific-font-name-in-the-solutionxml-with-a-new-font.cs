using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths and font names.
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";
        string oldFontName = "OldFont";
        string newFontName = "NewFont";

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram.
            Diagram diagram = new Diagram(inputPath);

            // Iterate through all SolutionXML elements and replace the font name.
            foreach (SolutionXML solXml in diagram.SolutionXMLs)
            {
                if (solXml.XmlValue != null && solXml.XmlValue.Contains(oldFontName))
                {
                    solXml.XmlValue = solXml.XmlValue.Replace(oldFontName, newFontName);
                }
            }

            // Save the modified diagram.
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing.
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}