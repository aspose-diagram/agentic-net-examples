using System;
using System.IO;
using System.Text;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // Output Visio file path after modification
        string outputPath = "output.vsdx";
        // Report file path listing original and new page dimensions
        string reportPath = "outputReport.txt";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // StringBuilder to accumulate report content
        StringBuilder reportBuilder = new StringBuilder();

        try
        {
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate over each page in the diagram
                foreach (Aspose.Diagram.Page page in diagram.Pages)
                {
                    // Retrieve original dimensions (in inches)
                    double originalWidth = page.PageSheet.PageProps.PageWidth.Value;
                    double originalHeight = page.PageSheet.PageProps.PageHeight.Value;

                    // Define scaling factor (e.g., increase size by 50%)
                    double scaleFactor = 1.5;

                    // Calculate new dimensions
                    double newWidth = originalWidth * scaleFactor;
                    double newHeight = originalHeight * scaleFactor;

                    // Apply new dimensions to the page
                    page.PageSheet.PageProps.PageWidth.Value = newWidth;
                    page.PageSheet.PageProps.PageHeight.Value = newHeight;

                    // Append information to the report
                    reportBuilder.AppendLine($"Page ID {page.ID}: Original Width = {originalWidth:F2} in, Original Height = {originalHeight:F2} in; New Width = {newWidth:F2} in, New Height = {newHeight:F2} in");
                }

                // Save the modified diagram to the output file
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Write any errors that occur during processing to the error console
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
            return;
        }

        try
        {
            // Write the report to the specified file
            File.WriteAllText(reportPath, reportBuilder.ToString());
        }
        catch (Exception ex)
        {
            // Write any errors that occur while writing the report
            Console.Error.WriteLine($"Error writing report: {ex.Message}");
        }
    }
}