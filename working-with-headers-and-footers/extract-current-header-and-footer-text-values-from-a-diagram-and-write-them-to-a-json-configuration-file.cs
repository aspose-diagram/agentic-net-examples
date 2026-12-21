using System;
using System.IO;
using Aspose.Diagram;
using System.Text.Json;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // Output JSON configuration file path
        string outputPath = "output.json";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Extract header and footer text values
                var config = new HeaderFooterConfig
                {
                    HeaderLeft = diagram.HeaderFooter.HeaderLeft,
                    HeaderCenter = diagram.HeaderFooter.HeaderCenter,
                    HeaderRight = diagram.HeaderFooter.HeaderRight,
                    FooterLeft = diagram.HeaderFooter.FooterLeft,
                    FooterCenter = diagram.HeaderFooter.FooterCenter,
                    FooterRight = diagram.HeaderFooter.FooterRight
                };

                // Serialize configuration to JSON with indentation
                var jsonOptions = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(config, jsonOptions);

                // Write JSON to the output file
                File.WriteAllText(outputPath, json);
            }
        }
        catch (Exception ex)
        {
            // Report any errors that occur during processing
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }

    // Simple DTO for header/footer configuration
    private class HeaderFooterConfig
    {
        public string HeaderLeft { get; set; }
        public string HeaderCenter { get; set; }
        public string HeaderRight { get; set; }
        public string FooterLeft { get; set; }
        public string FooterCenter { get; set; }
        public string FooterRight { get; set; }
    }
}