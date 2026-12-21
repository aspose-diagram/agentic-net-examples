using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Printing;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file
        string inputPath = "input.vsdx";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram
            Diagram diagram = new Diagram(inputPath);

            // Access the first page (index 0)
            Page page = diagram.Pages[0];

            // Retrieve original page dimensions (in inches)
            double pageWidth = page.PageSheet.PageProps.PageWidth.Value;
            double pageHeight = page.PageSheet.PageProps.PageHeight.Value;

            // ---- Scenario 1: ScaleX = 1.0 ----
            page.PageSheet.PrintProps.ScaleX.Value = 1.0;
            double printedWidth1 = pageWidth * page.PageSheet.PrintProps.ScaleX.Value;
            double printedHeight1 = pageHeight; // ScaleY remains default (1.0)

            Console.WriteLine($"ScaleX = 1.0 -> Printed Width: {printedWidth1:F2} in, Printed Height: {printedHeight1:F2} in");

            // ---- Scenario 2: ScaleX = 0.5 ----
            page.PageSheet.PrintProps.ScaleX.Value = 0.5;
            double printedWidth05 = pageWidth * page.PageSheet.PrintProps.ScaleX.Value;
            double printedHeight05 = pageHeight; // ScaleY unchanged

            Console.WriteLine($"ScaleX = 0.5 -> Printed Width: {printedWidth05:F2} in, Printed Height: {printedHeight05:F2} in");

            // ---- Comparison ----
            if (printedWidth05 < printedWidth1)
            {
                double reduction = printedWidth1 - printedWidth05;
                Console.WriteLine($"Printed width reduced by {reduction:F2} inches when ScaleX changed from 1.0 to 0.5.");
            }
            else
            {
                Console.WriteLine("No reduction in printed width detected.");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}