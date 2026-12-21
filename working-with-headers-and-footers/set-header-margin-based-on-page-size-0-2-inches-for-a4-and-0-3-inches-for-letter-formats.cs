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

            // Determine page size (use the first page as reference)
            if (diagram.Pages.Count > 0)
            {
                Page firstPage = diagram.Pages[0];
                double pageWidth = firstPage.PageSheet.PageProps.PageWidth.Value;
                double pageHeight = firstPage.PageSheet.PageProps.PageHeight.Value;

                // Approximate A4 size: 8.27 x 11.69 inches
                // Approximate Letter size: 8.5 x 11 inches
                bool isA4 = Math.Abs(pageWidth - 8.27) < 0.1 && Math.Abs(pageHeight - 11.69) < 0.1;
                bool isLetter = Math.Abs(pageWidth - 8.5) < 0.1 && Math.Abs(pageHeight - 11.0) < 0.1;

                // Set header margin based on detected page size
                if (isA4)
                {
                    diagram.HeaderFooter.HeaderMargin.Value = 0.2; // 0.2 inches for A4
                }
                else if (isLetter)
                {
                    diagram.HeaderFooter.HeaderMargin.Value = 0.3; // 0.3 inches for Letter
                }
                else
                {
                    // Default margin if size is neither A4 nor Letter
                    diagram.HeaderFooter.HeaderMargin.Value = 0.2;
                }
            }

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}