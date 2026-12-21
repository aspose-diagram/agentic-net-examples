using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;
using Aspose.Diagram.Printing;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram within a using block for proper disposal
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Capture original PrintProps for each page
                var originalSnapshots = new List<PrintPropsSnapshot>();

                foreach (Page page in diagram.Pages)
                {
                    var pp = page.PageSheet.PrintProps;
                    var snapshot = new PrintPropsSnapshot
                    {
                        Orientation = pp.PrintPageOrientation.Value,
                        ScaleX = pp.ScaleX.Value,
                        ScaleY = pp.ScaleY.Value,
                        OnPage = pp.OnPage.Value,
                        PagesX = pp.PagesX.Value,
                        PagesY = pp.PagesY.Value,
                        TopMargin = pp.PageTopMargin.Value,
                        BottomMargin = pp.PageBottomMargin.Value,
                        LeftMargin = pp.PageLeftMargin.Value,
                        RightMargin = pp.PageRightMargin.Value
                    };
                    originalSnapshots.Add(snapshot);
                }

                // Apply new print settings to each page
                foreach (Page page in diagram.Pages)
                {
                    var pp = page.PageSheet.PrintProps;
                    // Set orientation to Landscape
                    pp.PrintPageOrientation.Value = PrintPageOrientationValue.Landscape;
                    // Set scaling to 50% (Visio expects integer percentage, but the API uses double)
                    pp.ScaleX.Value = 50.0;
                    pp.ScaleY.Value = 50.0;
                    // Enable Fit to Sheet across 2x2 pages
                    pp.OnPage.Value = BOOL.True;
                    pp.PagesX.Value = 2;
                    pp.PagesY.Value = 2;
                    // Set margins to 0.5 inches
                    pp.PageTopMargin.Value = 0.5;
                    pp.PageBottomMargin.Value = 0.5;
                    pp.PageLeftMargin.Value = 0.5;
                    pp.PageRightMargin.Value = 0.5;
                }

                // Validation: ensure scaling does not exceed 100%
                bool validationFailed = false;
                foreach (Page page in diagram.Pages)
                {
                    var pp = page.PageSheet.PrintProps;
                    if (pp.ScaleX.Value > 100 || pp.ScaleY.Value > 100)
                    {
                        validationFailed = true;
                        Console.Error.WriteLine("Validation failed: Scale exceeds allowed maximum.");
                        break;
                    }
                }

                // Rollback to original settings if validation failed
                if (validationFailed)
                {
                    for (int i = 0; i < diagram.Pages.Count; i++)
                    {
                        Page page = diagram.Pages[i];
                        var pp = page.PageSheet.PrintProps;
                        var snap = originalSnapshots[i];

                        pp.PrintPageOrientation.Value = snap.Orientation;
                        pp.ScaleX.Value = snap.ScaleX;
                        pp.ScaleY.Value = snap.ScaleY;
                        pp.OnPage.Value = snap.OnPage;
                        pp.PagesX.Value = snap.PagesX;
                        pp.PagesY.Value = snap.PagesY;
                        pp.PageTopMargin.Value = snap.TopMargin;
                        pp.PageBottomMargin.Value = snap.BottomMargin;
                        pp.PageLeftMargin.Value = snap.LeftMargin;
                        pp.PageRightMargin.Value = snap.RightMargin;
                    }
                }

                // Save the diagram (with either new or rolled‑back settings)
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }

    // Helper class to store a snapshot of PrintProps values
    private class PrintPropsSnapshot
    {
        public PrintPageOrientationValue Orientation { get; set; }
        public double ScaleX { get; set; }
        public double ScaleY { get; set; }
        public BOOL OnPage { get; set; }
        public int PagesX { get; set; }
        public int PagesY { get; set; }
        public double TopMargin { get; set; }
        public double BottomMargin { get; set; }
        public double LeftMargin { get; set; }
        public double RightMargin { get; set; }
    }
}
