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
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Define the custom footer text
            string footerText = "Custom Footer";

            // Iterate through each page to calculate a vertical offset based on page height
            // The offset is set as 5% of the page height (in inches)
            double lastOffset = 0.0;
            foreach (Page page in diagram.Pages)
            {
                double pageHeight = page.PageSheet.PageProps.PageHeight.Value;
                double offset = pageHeight * 0.05; // 5% from bottom
                lastOffset = offset; // store the last calculated offset
            }

            // Apply the footer text and calculated margin to the diagram's HeaderFooter
            diagram.HeaderFooter.FooterCenter = footerText;
            diagram.HeaderFooter.FooterMargin.Value = lastOffset;

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}