using System;
using System.IO;
using System.Text;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file
        string inputPath = "input.vsdx";
        // Output report file
        string outputReportPath = "outputReport.txt";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block as required
            using (Diagram diagram = new Diagram(inputPath))
            {
                // StringBuilder to compose the report
                StringBuilder reportBuilder = new StringBuilder();

                // Total area accumulator (square centimeters)
                double totalAreaCm2 = 0.0;

                // Iterate through each page in the diagram
                foreach (Page page in diagram.Pages)
                {
                    // Retrieve page dimensions in inches
                    double widthInches = page.PageSheet.PageProps.PageWidth.Value;
                    double heightInches = page.PageSheet.PageProps.PageHeight.Value;

                    // Convert dimensions to centimeters (1 inch = 2.54 cm)
                    double widthCm = widthInches * 2.54;
                    double heightCm = heightInches * 2.54;

                    // Calculate area for the current page
                    double areaCm2 = widthCm * heightCm;

                    // Accumulate total area
                    totalAreaCm2 += areaCm2;

                    // Append page information to the report
                    reportBuilder.AppendLine($"Page {page.ID}: Width = {widthCm:F2} cm, Height = {heightCm:F2} cm, Area = {areaCm2:F2} cm²");
                }

                // Append total area summary
                reportBuilder.AppendLine($"Total Diagram Area: {totalAreaCm2:F2} cm²");

                // Write the report to the output file
                File.WriteAllText(outputReportPath, reportBuilder.ToString());

                // Inform the user that the report was generated
                Console.WriteLine($"Report generated successfully at: {outputReportPath}");
            }
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}