using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate through each page in the diagram
                foreach (Page page in diagram.Pages)
                {
                    // Retrieve page dimensions (in inches)
                    double pageWidth = page.PageSheet.PageProps.PageWidth.Value;
                    double pageHeight = page.PageSheet.PageProps.PageHeight.Value;

                    // Define footer shape size
                    double footerWidth = 2.0;   // inches
                    double footerHeight = 0.3;  // inches

                    // Position the footer at the bottom center of the page
                    double pinX = pageWidth / 2.0;   // center horizontally
                    double pinY = 0.5;               // 0.5 inches from the bottom edge

                    // Add a text shape containing the dynamic page number field (&p)
                    Shape footerShape = page.AddText(pinX, pinY, footerWidth, footerHeight, "Page &p");

                    // Center the text vertically within the shape
                    footerShape.TextBlock.VerticalAlign.Value = VerticalAlignValue.Middle;

                    // Optional: center the text horizontally (Visio defaults to left; using TextBlock alignment)
                    // Note: Horizontal alignment is controlled via the TextBlock's HorzAlign cell, but it's not required here.
                }

                // Save the modified diagram to the output file
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Output any errors to the error console
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}