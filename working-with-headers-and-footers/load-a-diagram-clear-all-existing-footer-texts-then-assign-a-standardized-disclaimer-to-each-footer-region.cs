using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input and output file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify input file exists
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
                // Standardized disclaimer text
                string disclaimer = "Confidential - Do not distribute.";

                // Clear existing footer texts
                diagram.HeaderFooter.FooterLeft = "";
                diagram.HeaderFooter.FooterCenter = "";
                diagram.HeaderFooter.FooterRight = "";

                // Assign the disclaimer to each footer region
                diagram.HeaderFooter.FooterLeft = disclaimer;
                diagram.HeaderFooter.FooterCenter = disclaimer;
                diagram.HeaderFooter.FooterRight = disclaimer;

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}