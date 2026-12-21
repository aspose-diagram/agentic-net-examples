using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Dictionary to hold page name -> (width, height) mapping
        var pageDimensions = new Dictionary<string, (double Width, double Height)>();

        try
        {
            // Load the diagram inside a using block (ensures proper disposal)
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate over each page in the diagram
                foreach (Page page in diagram.Pages)
                {
                    // Retrieve page name (no .Value needed, Name is a string)
                    string pageName = page.Name ?? string.Empty;

                    // Retrieve page width and height (in inches) from PageProps
                    double width = page.PageSheet.PageProps.PageWidth.Value;
                    double height = page.PageSheet.PageProps.PageHeight.Value;

                    // Store the dimensions in the dictionary
                    pageDimensions[pageName] = (width, height);
                }
            }

            // Example usage: print the collected dimensions
            foreach (var kvp in pageDimensions)
            {
                Console.WriteLine($"Page: {kvp.Key}, Width: {kvp.Value.Width} in, Height: {kvp.Value.Height} in");
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}