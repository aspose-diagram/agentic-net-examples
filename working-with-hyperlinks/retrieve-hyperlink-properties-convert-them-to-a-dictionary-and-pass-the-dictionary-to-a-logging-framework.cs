using System;
using System.IO;
using System.Collections.Generic;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file
        string inputPath = "input.vsdx";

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

            // Iterate through all pages
            foreach (Page page in diagram.Pages)
            {
                // Iterate through all shapes on the current page
                foreach (Shape shape in page.Shapes)
                {
                    // Ensure the shape has a hyperlink collection
                    if (shape.Hyperlinks != null)
                    {
                        // Iterate through each hyperlink of the shape
                        foreach (Hyperlink link in shape.Hyperlinks)
                        {
                            // Build a dictionary with hyperlink details
                            var hyperlinkData = new Dictionary<string, string>
                            {
                                // Use page name as identifier (PageIndex property does not exist)
                                { "PageName", page.NameU ?? string.Empty },
                                { "ShapeId", shape.ID.ToString() },
                                { "ShapeNameU", shape.NameU ?? string.Empty },
                                { "HyperlinkName", link.Name ?? string.Empty },
                                { "Address", link.Address?.Value ?? string.Empty },
                                { "SubAddress", link.SubAddress?.Value ?? string.Empty },
                                { "Description", link.Description?.Value ?? string.Empty },
                                { "NewWindow", (link.NewWindow?.Value == BOOL.True).ToString() }
                            };

                            // Pass the dictionary to the logging framework (simulated here)
                            LogDictionary(hyperlinkData);
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            // Log any errors that occur during processing
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }

    // Simple logger that writes dictionary contents to the console
    static void LogDictionary(Dictionary<string, string> data)
    {
        foreach (var kvp in data)
        {
            Console.WriteLine($"{kvp.Key}: {kvp.Value}");
        }
        Console.WriteLine("---");
    }
}