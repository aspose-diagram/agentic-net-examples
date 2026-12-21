using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Printing;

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

        // Define expected print property values
        BOOL expectedOnPage = BOOL.True;
        int expectedPagesX = 2;
        int expectedPagesY = 2;
        double expectedScaleX = 0.75;
        double expectedScaleY = 0.75;
        double expectedTopMargin = 0.5;    // inches
        double expectedBottomMargin = 0.5;
        double expectedLeftMargin = 0.5;
        double expectedRightMargin = 0.5;

        try
        {
            // Load the source diagram
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Access the first page
                Page page = diagram.Pages[0];

                // Modify print properties
                page.PageSheet.PrintProps.OnPage.Value = expectedOnPage;
                page.PageSheet.PrintProps.PagesX.Value = expectedPagesX;
                page.PageSheet.PrintProps.PagesY.Value = expectedPagesY;
                page.PageSheet.PrintProps.ScaleX.Value = expectedScaleX;
                page.PageSheet.PrintProps.ScaleY.Value = expectedScaleY;
                page.PageSheet.PrintProps.PageTopMargin.Value = expectedTopMargin;
                page.PageSheet.PrintProps.PageBottomMargin.Value = expectedBottomMargin;
                page.PageSheet.PrintProps.PageLeftMargin.Value = expectedLeftMargin;
                page.PageSheet.PrintProps.PageRightMargin.Value = expectedRightMargin;

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }

            // Reopen the saved diagram to validate retained properties
            using (Diagram reopened = new Diagram(outputPath))
            {
                Page reopenedPage = reopened.Pages[0];
                PrintProps props = reopenedPage.PageSheet.PrintProps;

                // Validate boolean property
                if (props.OnPage.Value != expectedOnPage)
                {
                    throw new Exception("OnPage property was not retained after saving.");
                }

                // Validate integer properties
                if (props.PagesX.Value != expectedPagesX || props.PagesY.Value != expectedPagesY)
                {
                    throw new Exception("PagesX/PagesY properties were not retained after saving.");
                }

                // Validate scaling factors with tolerance
                const double tolerance = 0.0001;
                if (Math.Abs(props.ScaleX.Value - expectedScaleX) > tolerance ||
                    Math.Abs(props.ScaleY.Value - expectedScaleY) > tolerance)
                {
                    throw new Exception("ScaleX/ScaleY properties were not retained after saving.");
                }

                // Validate margins with tolerance
                if (Math.Abs(props.PageTopMargin.Value - expectedTopMargin) > tolerance ||
                    Math.Abs(props.PageBottomMargin.Value - expectedBottomMargin) > tolerance ||
                    Math.Abs(props.PageLeftMargin.Value - expectedLeftMargin) > tolerance ||
                    Math.Abs(props.PageRightMargin.Value - expectedRightMargin) > tolerance)
                {
                    throw new Exception("Margin properties were not retained after saving.");
                }

                // All validations passed
                Console.WriteLine("PrintProps retained successfully after saving and reloading.");
            }
        }
        catch (Exception ex)
        {
            // Output any errors encountered during processing
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}