using System;
using System.IO;
using Aspose.Diagram;

struct PageSize
{
    public double Width;
    public double Height;
}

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

        try
        {
            // Load the diagram from the input file
            Diagram diagram = new Diagram(inputPath);

            // Access the first page of the diagram
            Page page = diagram.Pages[0];

            // Retrieve page width and height (values are in inches)
            double width = page.PageSheet.PageProps.PageWidth.Value;
            double height = page.PageSheet.PageProps.PageHeight.Value;

            // Store the dimensions in a custom PageSize structure
            PageSize pageSize = new PageSize
            {
                Width = width,
                Height = height
            };

            // Output the stored page size for verification
            Console.WriteLine($"Page size: Width = {pageSize.Width} inches, Height = {pageSize.Height} inches");
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}