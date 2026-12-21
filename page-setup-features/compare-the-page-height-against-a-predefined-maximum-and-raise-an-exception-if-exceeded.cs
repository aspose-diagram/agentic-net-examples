using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";

        // Verify the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Define the maximum allowed page height (in inches)
        double maxPageHeight = 15.0;

        try
        {
            // Load the diagram using a using block as required
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate through each page in the diagram
                foreach (Page page in diagram.Pages)
                {
                    // Retrieve the page height from PageProps
                    double pageHeight = page.PageSheet.PageProps.PageHeight.Value;

                    // Compare against the predefined maximum and raise an exception if exceeded
                    if (pageHeight > maxPageHeight)
                    {
                        throw new Exception($"Page ID {page.ID} height {pageHeight} exceeds the maximum allowed height of {maxPageHeight} inches.");
                    }
                }
            }

            // If execution reaches here, all pages are within the allowed height
            Console.WriteLine("All pages are within the allowed height limit.");
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}