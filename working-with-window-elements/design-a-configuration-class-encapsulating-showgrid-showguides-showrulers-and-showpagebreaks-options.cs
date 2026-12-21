using System;
using System.IO;
using Aspose.Diagram;

class WindowConfiguration
{
    // Configuration properties using Aspose BOOL enum
    public BOOL ShowGrid { get; set; }
    public BOOL ShowGuides { get; set; }
    public BOOL ShowRulers { get; set; }
    public BOOL ShowPageBreaks { get; set; }

    // Apply the configuration to the first window of a diagram
    public void Apply(Diagram diagram)
    {
        if (diagram == null) throw new ArgumentNullException(nameof(diagram));

        // Ensure there is at least one window
        if (diagram.Windows == null || diagram.Windows.Count == 0)
            throw new InvalidOperationException("Diagram does not contain any windows.");

        // Set visibility options on the first window
        var window = diagram.Windows[0];
        window.ShowGrid = ShowGrid;
        window.ShowGuides = ShowGuides;
        window.ShowRulers = ShowRulers;
        window.ShowPageBreaks = ShowPageBreaks;
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Input and output file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Guard against missing input file
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram from the input file
            Diagram diagram = new Diagram(inputPath);

            // Create a configuration instance with desired settings
            var config = new WindowConfiguration
            {
                ShowGrid = BOOL.True,
                ShowGuides = BOOL.True,
                ShowRulers = BOOL.True,
                ShowPageBreaks = BOOL.True
            };

            // Apply the configuration to the diagram
            config.Apply(diagram);

            // Save the modified diagram to the output file
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Write any errors to the error stream
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}