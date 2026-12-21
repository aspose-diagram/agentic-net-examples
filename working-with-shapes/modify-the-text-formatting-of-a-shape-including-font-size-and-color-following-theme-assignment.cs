using System;
using System.IO;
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
            // Load the diagram from the input file
            Diagram diagram = new Diagram(inputPath);

            // Ensure the diagram has at least one page
            if (diagram.Pages.Count == 0)
            {
                Console.Error.WriteLine("The diagram contains no pages.");
                return;
            }

            // Work with the first page
            Page page = diagram.Pages[0];

            // Ensure the page has at least one shape
            if (page.Shapes.Count == 0)
            {
                Console.Error.WriteLine("The page contains no shapes.");
                return;
            }

            // Retrieve the first shape on the page
            Shape shape = page.Shapes[0];

            // Ensure the shape has a Text object; add sample text if empty
            if (shape.Text == null || string.IsNullOrWhiteSpace(shape.Text.Value.ToString()))
            {
                shape.Text = new Text();
                shape.Text.Value.Add(new Txt("Sample Text"));
            }

            // Modify character formatting: set font size (14 points) and color (red)
            // Font size in inches = points / 72
            double fontSizeInches = 14.0 / 72.0;
            // Apply formatting to each character in the shape
            for (int i = 0; i < shape.Chars.Count; i++)
            {
                shape.Chars[i].Size.Value = fontSizeInches;
                shape.Chars[i].Color.Value = "#FF0000"; // Red color in hex
            }

            // Assign a preset theme to the page (theme assignment)
            page.PresetTheme = PresetThemeValue.Bubble;

            // Save the modified diagram to the output file
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}