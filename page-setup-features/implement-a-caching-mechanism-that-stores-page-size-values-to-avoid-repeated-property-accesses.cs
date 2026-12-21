using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;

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

        try
        {
            // Load the diagram
            Diagram diagram = new Diagram(inputPath);

            // Initialize the page size cache
            PageSizeCache cache = new PageSizeCache();

            // Iterate through all pages
            foreach (Page page in diagram.Pages)
            {
                // Retrieve cached size
                (double width, double height) = cache.GetSize(page);

                // Example usage: print original size
                Console.WriteLine($"Page ID {page.ID}: Width = {width} inches, Height = {height} inches");

                // Example modification: increase size by 10%
                double newWidth = width * 1.10;
                double newHeight = height * 1.10;

                // Apply new size to the page
                page.PageSheet.PageProps.PageWidth.Value = newWidth;
                page.PageSheet.PageProps.PageHeight.Value = newHeight;
            }

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Write any errors to the error stream
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}

// Helper class that caches page width and height values
class PageSizeCache
{
    // Dictionary key: Page ID, value: tuple of width and height
    private readonly Dictionary<long, (double width, double height)> _cache = new Dictionary<long, (double, double)>();

    // Retrieves the size from cache or reads from the page and stores it
    public (double width, double height) GetSize(Page page)
    {
        if (page == null)
            throw new ArgumentNullException(nameof(page));

        long pageId = page.ID;
        if (_cache.TryGetValue(pageId, out var size))
        {
            return size;
        }

        // Read size from the page properties (values are in inches)
        double width = page.PageSheet.PageProps.PageWidth.Value;
        double height = page.PageSheet.PageProps.PageHeight.Value;

        // Store in cache for future accesses
        _cache[pageId] = (width, height);
        return (width, height);
    }
}