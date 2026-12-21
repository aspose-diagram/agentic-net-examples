using System;
using System.IO;
using System.Text.Json;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file and output JSON file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.json";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Ensure the diagram has at least one page
            if (diagram.Pages.Count == 0)
            {
                Console.Error.WriteLine("The diagram contains no pages.");
                return;
            }

            // Get the first page
            Page page = diagram.Pages[0];

            // Ensure the page has at least one shape
            if (page.Shapes.Count == 0)
            {
                Console.Error.WriteLine("The page contains no shapes.");
                return;
            }

            // Retrieve the first shape (ID 1 is typical for the first shape)
            Shape shape = page.Shapes.GetShape(1);

            // Extract line definition
            var lineDef = new LineDefinition
            {
                Color = shape.Line.LineColor.Value,
                Weight = shape.Line.LineWeight.Value,
                Pattern = shape.Line.LinePattern.Value.ToString(),
                BeginArrow = shape.Line.BeginArrow.Value,
                EndArrow = shape.Line.EndArrow.Value
            };

            // Extract fill definition
            var fillDef = new FillDefinition
            {
                Pattern = shape.Fill.FillPattern.Value,
                ForegroundColor = shape.Fill.FillForegnd.Value,
                BackgroundColor = shape.Fill.FillBkgnd.Value,
                ForegroundTransparency = shape.Fill.FillForegndTrans.Value,
                BackgroundTransparency = shape.Fill.FillBkgndTrans.Value
            };

            // Combine into a single export object
            var export = new ShapeStyleExport
            {
                Line = lineDef,
                Fill = fillDef
            };

            // Serialize to JSON with indentation
            var jsonOptions = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(export, jsonOptions);

            // Write JSON to the output file
            File.WriteAllText(outputPath, json);
            Console.WriteLine($"Shape style exported successfully to {outputPath}");
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }

    // Class representing line properties for JSON export
    class LineDefinition
    {
        public string Color { get; set; }
        public double Weight { get; set; }
        public string Pattern { get; set; }
        public int BeginArrow { get; set; }
        public int EndArrow { get; set; }
    }

    // Class representing fill properties for JSON export
    class FillDefinition
    {
        public int Pattern { get; set; }
        public string ForegroundColor { get; set; }
        public string BackgroundColor { get; set; }
        public double ForegroundTransparency { get; set; }
        public double BackgroundTransparency { get; set; }
    }

    // Root class combining line and fill definitions
    class ShapeStyleExport
    {
        public LineDefinition Line { get; set; }
        public FillDefinition Fill { get; set; }
    }
}