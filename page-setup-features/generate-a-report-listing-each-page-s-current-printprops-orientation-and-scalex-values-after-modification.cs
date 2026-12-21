using System;
using System.IO;
using System.Text;
using Aspose.Diagram;
using Aspose.Diagram.Printing;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";
        string outputReportPath = "outputReport.txt";

        // Verify that the input file exists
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
                // Modify each page's print properties
                foreach (Aspose.Diagram.Page page in diagram.Pages)
                {
                    // Set page orientation to Landscape
                    page.PageSheet.PrintProps.PrintPageOrientation.Value = PrintPageOrientationValue.Landscape;
                    // Set horizontal scaling factor to 75%
                    page.PageSheet.PrintProps.ScaleX.Value = 0.75;
                }

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);

                // Build a report of the current print properties
                StringBuilder reportBuilder = new StringBuilder();
                reportBuilder.AppendLine("Page Print Properties Report");
                reportBuilder.AppendLine("-----------------------------");

                int pageNumber = 1;
                foreach (Aspose.Diagram.Page page in diagram.Pages)
                {
                    var orientation = page.PageSheet.PrintProps.PrintPageOrientation.Value;
                    var scaleX = page.PageSheet.PrintProps.ScaleX.Value;
                    reportBuilder.AppendLine($"Page {pageNumber}: Orientation = {orientation}, ScaleX = {scaleX}");
                    pageNumber++;
                }

                // Write the report to a text file
                File.WriteAllText(outputReportPath, reportBuilder.ToString());

                // Also output the report to the console
                Console.WriteLine(reportBuilder.ToString());
            }
        }
        catch (Exception ex)
        {
            // Log any errors that occur during processing
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}