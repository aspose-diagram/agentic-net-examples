using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Printing;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths.
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram from the input file.
            Diagram diagram = new Diagram(inputPath);

            // Iterate over each page in the diagram.
            foreach (Aspose.Diagram.Page page in diagram.Pages)
            {
                // Access the PrintProps of the current page.
                PrintProps printProps = page.PageSheet.PrintProps;

                // Log original PrintProps values.
                Console.WriteLine($"Page ID: {page.ID}");
                Console.WriteLine("Original PrintProps:");
                Console.WriteLine($"  Left Margin: {printProps.PageLeftMargin.Value}");
                Console.WriteLine($"  Right Margin: {printProps.PageRightMargin.Value}");
                Console.WriteLine($"  Top Margin: {printProps.PageTopMargin.Value}");
                Console.WriteLine($"  Bottom Margin: {printProps.PageBottomMargin.Value}");
                Console.WriteLine($"  Orientation: {printProps.PrintPageOrientation.Value}");
                Console.WriteLine($"  Fit To Sheet (OnPage): {printProps.OnPage.Value}");
                Console.WriteLine($"  Pages Across (PagesX): {printProps.PagesX.Value}");
                Console.WriteLine($"  Pages Down (PagesY): {printProps.PagesY.Value}");

                // Modify PrintProps: set margins to 0.5 inches, orientation to Landscape, enable fit to sheet.
                printProps.PageLeftMargin.Value = 0.5;
                printProps.PageRightMargin.Value = 0.5;
                printProps.PageTopMargin.Value = 0.5;
                printProps.PageBottomMargin.Value = 0.5;
                printProps.PrintPageOrientation.Value = PrintPageOrientationValue.Landscape;
                printProps.OnPage.Value = BOOL.True;
                printProps.PagesX.Value = 1;
                printProps.PagesY.Value = 1;

                // Log updated PrintProps values.
                Console.WriteLine("Updated PrintProps:");
                Console.WriteLine($"  Left Margin: {printProps.PageLeftMargin.Value}");
                Console.WriteLine($"  Right Margin: {printProps.PageRightMargin.Value}");
                Console.WriteLine($"  Top Margin: {printProps.PageTopMargin.Value}");
                Console.WriteLine($"  Bottom Margin: {printProps.PageBottomMargin.Value}");
                Console.WriteLine($"  Orientation: {printProps.PrintPageOrientation.Value}");
                Console.WriteLine($"  Fit To Sheet (OnPage): {printProps.OnPage.Value}");
                Console.WriteLine($"  Pages Across (PagesX): {printProps.PagesX.Value}");
                Console.WriteLine($"  Pages Down (PagesY): {printProps.PagesY.Value}");
                Console.WriteLine(); // Blank line for readability between pages.
            }

            // Save the modified diagram to the output file.
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Write any errors to the error console.
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}