using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio files
        string inputPath = "input.vsdx";
        string secondPath = "second.vsdx";

        // Verify input files exist
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }
        if (!File.Exists(secondPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {secondPath}");
            return;
        }

        try
        {
            // Load both diagrams
            Diagram diagram1 = new Diagram(inputPath);
            Diagram diagram2 = new Diagram(secondPath);

            // Compare page counts
            int pageCount1 = diagram1.Pages.Count;
            int pageCount2 = diagram2.Pages.Count;
            int minPageCount = Math.Min(pageCount1, pageCount2);

            if (pageCount1 != pageCount2)
            {
                Console.WriteLine($"Page count differs: {inputPath} has {pageCount1} pages, {secondPath} has {pageCount2} pages.");
            }

            // Iterate through pages present in both diagrams
            for (int i = 0; i < minPageCount; i++)
            {
                // Retrieve pages
                Page page1 = diagram1.Pages[i];
                Page page2 = diagram2.Pages[i];

                // Get dimensions (in inches)
                double width1 = page1.PageSheet.PageProps.PageWidth.Value;
                double height1 = page1.PageSheet.PageProps.PageHeight.Value;
                double width2 = page2.PageSheet.PageProps.PageWidth.Value;
                double height2 = page2.PageSheet.PageProps.PageHeight.Value;

                // Compare dimensions
                bool widthEqual = Math.Abs(width1 - width2) < 0.0001;
                bool heightEqual = Math.Abs(height1 - height2) < 0.0001;

                if (widthEqual && heightEqual)
                {
                    Console.WriteLine($"Page {i + 1}: Dimensions match (Width={width1}, Height={height1}).");
                }
                else
                {
                    Console.WriteLine($"Page {i + 1}: Dimensions differ.");
                    Console.WriteLine($"  {inputPath}  -> Width={width1}, Height={height1}");
                    Console.WriteLine($"  {secondPath} -> Width={width2}, Height={height2}");
                }
            }

            // Report any extra pages in either file
            if (pageCount1 > minPageCount)
            {
                Console.WriteLine($"Additional pages in {inputPath} starting from page {minPageCount + 1}.");
            }
            if (pageCount2 > minPageCount)
            {
                Console.WriteLine($"Additional pages in {secondPath} starting from page {minPageCount + 1}.");
            }
        }
        catch (Exception ex)
        {
            // Output any errors encountered during processing
            Console.Error.WriteLine($"Error processing diagrams: {ex.Message}");
        }
    }
}