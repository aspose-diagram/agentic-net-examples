using System;
using System.IO;
using System.Text.Json;
using Aspose.Diagram;

class Program
{
    // DTO for default hyperlink settings read from JSON.
    private class HyperlinkDefaults
    {
        public string? Name { get; set; }
        public string? Address { get; set; }
        public string? SubAddress { get; set; }
        public string? Description { get; set; }
        public bool? NewWindow { get; set; }
    }

    static void Main(string[] args)
    {
        // Input Visio diagram.
        string inputPath = "input.vsdx";
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Configuration file with default hyperlink values.
        string configPath = "hyperlinkConfig.json";
        if (!File.Exists(configPath))
        {
            Console.Error.WriteLine($"Configuration file does not exist: {configPath}");
            return;
        }

        // Output Visio diagram.
        string outputPath = "output.vsdx";

        // Load default hyperlink settings from JSON.
        HyperlinkDefaults defaults;
        try
        {
            string json = File.ReadAllText(configPath);
            defaults = JsonSerializer.Deserialize<HyperlinkDefaults>(json);
            if (defaults == null)
            {
                Console.Error.WriteLine("Failed to deserialize hyperlink configuration.");
                return;
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error reading configuration: {ex.Message}");
            return;
        }

        // Load the source diagram.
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

        // Ensure at least one page exists.
        if (diagram.Pages.Count == 0)
        {
            Console.Error.WriteLine("The diagram contains no pages.");
            return;
        }

        // Work with the first page.
        Page page = diagram.Pages[0];

        // Add a rectangle shape to the page.
        long shapeId;
        try
        {
            // Overload: AddShape(pinX, pinY, width, height, masterName)
            shapeId = page.AddShape(1.0, 1.0, 2.0, 1.0, "Rectangle");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error adding shape: {ex.Message}");
            return;
        }

        // Retrieve the newly added shape.
        Shape shape = page.Shapes.GetShape(shapeId);
        if (shape == null)
        {
            Console.Error.WriteLine("Failed to retrieve the newly added shape.");
            return;
        }

        // Create a new hyperlink and apply defaults.
        Hyperlink link = new Hyperlink();

        if (!string.IsNullOrEmpty(defaults.Name))
            link.Name = defaults.Name;

        if (!string.IsNullOrEmpty(defaults.Address))
            link.Address.Value = defaults.Address;

        if (!string.IsNullOrEmpty(defaults.SubAddress))
            link.SubAddress.Value = defaults.SubAddress;

        if (!string.IsNullOrEmpty(defaults.Description))
            link.Description.Value = defaults.Description;

        if (defaults.NewWindow.HasValue)
            link.NewWindow.Value = defaults.NewWindow.Value ? BOOL.True : BOOL.False;

        // Add the hyperlink to the shape.
        try
        {
            shape.Hyperlinks.Add(link);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error adding hyperlink to shape: {ex.Message}");
            return;
        }

        // Save the modified diagram.
        try
        {
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
            Console.WriteLine($"Diagram saved successfully to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error saving diagram: {ex.Message}");
        }
    }
}