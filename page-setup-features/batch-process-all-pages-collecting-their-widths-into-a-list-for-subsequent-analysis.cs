using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Path to the input Visio file
        string inputPath = "input.vsdx";

        // Verify that the input file exists before proceeding
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // List to store the width of each page (in inches)
        List<double> pageWidths = new List<double>();

        try
        {
            // Load the diagram inside a using block to ensure proper disposal
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate over all pages in the diagram
                foreach (Page page in diagram.Pages)
                {
                    // Retrieve the page width from the PageSheet's PageProps
                    double width = page.PageSheet.PageProps.PageWidth.Value;
                    pageWidths.Add(width);
                }
            }
        }
        catch (Exception ex)
        {
            // Write any errors that occur during processing to the error stream
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
            return;
        }

        // Output the collected page widths for further analysis
        Console.WriteLine("Collected page widths (in inches):");
        foreach (double width in pageWidths)
        {
            Console.WriteLine(width);
        }
    }
}