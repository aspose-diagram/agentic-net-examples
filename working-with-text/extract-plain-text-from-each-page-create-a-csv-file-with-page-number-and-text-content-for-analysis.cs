using System;
using System.IO;
using System.Text;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // Output CSV file path
        string outputPath = "output.csv";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram inside a using block (required pattern)
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Prepare to write CSV output
                using (StreamWriter writer = new StreamWriter(outputPath, false, Encoding.UTF8))
                {
                    // Write CSV header
                    writer.WriteLine("PageNumber,Text");

                    int pageNumber = 0; // 1‑based page counter

                    // Iterate over each page in the diagram
                    foreach (Page page in diagram.Pages)
                    {
                        pageNumber++;

                        // Accumulate text from all shapes on the current page
                        StringBuilder pageTextBuilder = new StringBuilder();

                        // Iterate over each shape on the page
                        foreach (Shape shape in page.Shapes)
                        {
                            // Retrieve plain text from the shape
                            string shapeText = shape.Text.Value.Text;

                            // Skip empty or whitespace‑only text
                            if (!string.IsNullOrWhiteSpace(shapeText))
                            {
                                // Append a space separator if needed
                                if (pageTextBuilder.Length > 0)
                                    pageTextBuilder.Append(' ');
                                pageTextBuilder.Append(shapeText);
                            }
                        }

                        // Get the concatenated text for the page
                        string pageText = pageTextBuilder.ToString();

                        // Escape double quotes for CSV compliance
                        string escapedText = pageText.Replace("\"", "\"\"");

                        // Write the CSV line: page number and escaped text
                        writer.WriteLine($"{pageNumber},\"{escapedText}\"");
                    }
                }

                Console.WriteLine($"Text extraction completed. CSV saved to: {outputPath}");
            }
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}