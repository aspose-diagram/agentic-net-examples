using System;
using System.IO;
using System.Text.Json;
using System.Collections.Generic;
using Aspose.Diagram;

class Program
{
    // Model representing saved page dimensions from JSON
    private class PageDimension
    {
        public int Id { get; set; }
        public double Width { get; set; }
        public double Height { get; set; }
    }

    static void Main(string[] args)
    {
        // Input Visio file and JSON file containing saved dimensions
        string inputPath = "input.vsdx";
        string jsonPath = "pageDimensions.json";

        // Verify input files exist
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }
        if (!File.Exists(jsonPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {jsonPath}");
            return;
        }

        // Read and deserialize JSON file
        List<PageDimension> savedDimensions;
        try
        {
            string jsonContent = File.ReadAllText(jsonPath);
            savedDimensions = JsonSerializer.Deserialize<List<PageDimension>>(jsonContent);
            if (savedDimensions == null)
            {
                Console.Error.WriteLine("Failed to deserialize JSON page dimensions.");
                return;
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error reading JSON file: {ex.Message}");
            return;
        }

        // Load diagram and compare dimensions
        try
        {
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate through each page in the diagram
                foreach (Page page in diagram.Pages)
                {
                    int pageId = page.ID;
                    double currentWidth = page.PageSheet.PageProps.PageWidth.Value;
                    double currentHeight = page.PageSheet.PageProps.PageHeight.Value;

                    // Find matching saved dimension by page ID
                    PageDimension saved = savedDimensions.Find(d => d.Id == pageId);
                    if (saved == null)
                    {
                        Console.WriteLine($"No saved dimensions found for page ID {pageId}.");
                        continue;
                    }

                    // Compare width and height with a small tolerance
                    const double tolerance = 0.001;
                    bool widthMatch = Math.Abs(currentWidth - saved.Width) <= tolerance;
                    bool heightMatch = Math.Abs(currentHeight - saved.Height) <= tolerance;

                    if (widthMatch && heightMatch)
                    {
                        Console.WriteLine($"Page ID {pageId}: dimensions match (Width={currentWidth}, Height={currentHeight}).");
                    }
                    else
                    {
                        Console.WriteLine($"Page ID {pageId}: dimension mismatch.");
                        if (!widthMatch)
                            Console.WriteLine($"  Width - Current: {currentWidth}, Saved: {saved.Width}");
                        if (!heightMatch)
                            Console.WriteLine($"  Height - Current: {currentHeight}, Saved: {saved.Height}");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}