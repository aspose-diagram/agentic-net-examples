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
        // Output text file path
        string outputPath = "output.txt";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Load the diagram inside a try/catch block
        Diagram diagram;
        try
        {
            diagram = new Diagram(inputPath);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error loading diagram: {ex.Message}");
            return;
        }

        // Collect plain text from each shape
        List<string> texts = new List<string>();
        try
        {
            // Iterate through all pages
            foreach (Page page in diagram.Pages)
            {
                // Iterate through all shapes on the page
                foreach (Shape shape in page.Shapes)
                {
                    // Ensure the shape has a Text object
                    if (shape.Text != null && shape.Text.Value != null)
                    {
                        // Retrieve concatenated plain text
                        string text = shape.Text.Value.Text;
                        // Skip empty or whitespace-only texts
                        if (!string.IsNullOrWhiteSpace(text))
                        {
                            texts.Add(text);
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error extracting text: {ex.Message}");
            return;
        }

        // Sort the collected texts alphabetically (case-insensitive)
        texts.Sort(StringComparer.OrdinalIgnoreCase);

        // Write the sorted list to the output file
        try
        {
            File.WriteAllLines(outputPath, texts);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error writing output file: {ex.Message}");
            return;
        }

        // Indicate successful completion
        Console.WriteLine($"Extracted {texts.Count} text items and saved to {outputPath}");
    }
}