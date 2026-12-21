using System;
using System.IO;
using System.Text.RegularExpressions;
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

        // Define the required footer pattern
        string requiredPattern = @"Report - &p of &P";

        try
        {
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Modify the right footer text
                diagram.HeaderFooter.FooterRight = "Report - &p of &P";

                // Validate that the footer matches the required pattern
                string actualFooter = diagram.HeaderFooter.FooterRight ?? string.Empty;
                if (!Regex.IsMatch(actualFooter, "^" + Regex.Escape(requiredPattern) + "$"))
                {
                    throw new Exception("Footer text does not match the required pattern.");
                }

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}