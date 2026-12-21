using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input folder containing Visio files
        string inputFolder = "input";
        // Output CSV summary file
        string outputCsvPath = "summary.csv";

        // Verify input folder exists
        if (!Directory.Exists(inputFolder))
        {
            Console.Error.WriteLine($"Input folder does not exist: {inputFolder}");
            return;
        }

        // Get all Visio files in the input folder (VSDX format)
        string[] diagramFiles = Directory.GetFiles(inputFolder, "*.vsdx");

        // Prepare CSV writer
        try
        {
            using (StreamWriter writer = new StreamWriter(outputCsvPath, false))
            {
                // Write CSV header
                writer.WriteLine("FileName,HeaderMargin,FooterMargin,FooterFontSize");

                // Process each diagram file
                foreach (string filePath in diagramFiles)
                {
                    try
                    {
                        // Load the diagram
                        Diagram diagram = new Diagram(filePath);

                        // Retrieve header margin (in inches)
                        double headerMargin = diagram.HeaderFooter.HeaderMargin.Value;
                        // Retrieve footer margin (in inches)
                        double footerMargin = diagram.HeaderFooter.FooterMargin.Value;
                        // Retrieve footer font size (height property, integer)
                        int footerFontSize = diagram.HeaderFooter.HeaderFooterFont.Height;

                        // Write summary line to CSV
                        string fileName = Path.GetFileName(filePath);
                        writer.WriteLine($"{fileName},{headerMargin},{footerMargin},{footerFontSize}");
                    }
                    catch (Exception ex)
                    {
                        Console.Error.WriteLine($"Error processing file '{filePath}': {ex.Message}");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to write CSV file '{outputCsvPath}': {ex.Message}");
        }
    }
}