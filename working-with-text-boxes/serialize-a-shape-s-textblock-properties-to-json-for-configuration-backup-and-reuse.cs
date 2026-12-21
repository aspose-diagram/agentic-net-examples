using System;
using System.IO;
using System.Text.Json;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // Output JSON configuration file path
        string outputPath = "output.json";

        // Verify the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block (Diagram implements IDisposable)
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Ensure the diagram contains at least one page and one shape
                if (diagram.Pages.Count == 0)
                {
                    Console.Error.WriteLine("The diagram contains no pages.");
                    return;
                }

                Page page = diagram.Pages[0];
                if (page.Shapes.Count == 0)
                {
                    Console.Error.WriteLine("The first page contains no shapes.");
                    return;
                }

                // Retrieve the first shape on the first page
                Shape shape = page.Shapes[0];

                // Access the TextBlock section of the shape
                TextBlock textBlock = shape.TextBlock;

                // Build a configuration object with the desired TextBlock properties
                var config = new TextBlockConfig
                {
                    LeftMargin = textBlock.LeftMargin.Value,
                    RightMargin = textBlock.RightMargin.Value,
                    TopMargin = textBlock.TopMargin.Value,
                    BottomMargin = textBlock.BottomMargin.Value,
                    VerticalAlign = textBlock.VerticalAlign.Value.ToString(),
                    TextBackgroundColor = textBlock.TextBkgnd.Ufe.F,
                    TextBackgroundTransparency = textBlock.TextBkgndTrans.Value,
                    DefaultTabStop = textBlock.DefaultTabStop.Value,
                    TextDirection = textBlock.TextDirection.Value.ToString()
                };

                // Serialize the configuration to JSON with indentation
                var jsonOptions = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(config, jsonOptions);

                // Write the JSON to the output file
                File.WriteAllText(outputPath, json);
                Console.WriteLine($"TextBlock configuration saved to {outputPath}");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }

    // DTO class representing the TextBlock configuration
    private class TextBlockConfig
    {
        public double LeftMargin { get; set; }
        public double RightMargin { get; set; }
        public double TopMargin { get; set; }
        public double BottomMargin { get; set; }
        public string VerticalAlign { get; set; }
        public string TextBackgroundColor { get; set; }
        public double TextBackgroundTransparency { get; set; }
        public double DefaultTabStop { get; set; }
        public string TextDirection { get; set; }
    }
}