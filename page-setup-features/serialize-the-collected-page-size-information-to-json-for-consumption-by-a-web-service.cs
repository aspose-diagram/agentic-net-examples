using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // Output JSON file path
        string outputPath = "output.json";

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

            // Prepare a list to hold page size information
            List<PageInfo> pagesInfo = new List<PageInfo>();

            // Iterate through each page in the diagram
            foreach (Page page in diagram.Pages)
            {
                // Retrieve page identifier and name
                int pageId = page.ID;
                string pageName = page.NameU;

                // Retrieve page width and height (values are in inches)
                double width = page.PageSheet.PageProps.PageWidth.Value;
                double height = page.PageSheet.PageProps.PageHeight.Value;

                // Add the collected information to the list
                pagesInfo.Add(new PageInfo
                {
                    Id = pageId,
                    Name = pageName,
                    WidthInches = width,
                    HeightInches = height
                });
            }

            // Serialize the list to JSON with indentation for readability
            string json = JsonSerializer.Serialize(pagesInfo, new JsonSerializerOptions { WriteIndented = true });

            // Write JSON to the output file
            File.WriteAllText(outputPath, json);
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }

    // Helper class representing page size details
    private class PageInfo
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double WidthInches { get; set; }
        public double HeightInches { get; set; }
    }
}