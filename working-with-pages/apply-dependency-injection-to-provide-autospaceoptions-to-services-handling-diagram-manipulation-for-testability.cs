using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.AutoLayout;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths.
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Configure auto-space options (could be injected from elsewhere).
        AutoSpaceOptions autoSpaceOptions = new AutoSpaceOptions();
        autoSpaceOptions.DistanceInHorizontal = 0.5;
        autoSpaceOptions.DistanceInVertical = 0.5;

        // Instantiate the diagram service with DI.
        IDiagramService diagramService = new DiagramService(autoSpaceOptions);

        // Process the diagram.
        diagramService.ProcessDiagram(inputPath, outputPath);
    }
}

// Service interface for diagram manipulation.
interface IDiagramService
{
    void ProcessDiagram(string inputPath, string outputPath);
}

// Concrete implementation that uses injected AutoSpaceOptions.
class DiagramService : IDiagramService
{
    private readonly AutoSpaceOptions _options;

    // Constructor injection of AutoSpaceOptions.
    public DiagramService(AutoSpaceOptions options)
    {
        _options = options ?? throw new ArgumentNullException(nameof(options));
    }

    public void ProcessDiagram(string inputPath, string outputPath)
    {
        try
        {
            // Load the diagram inside a using block.
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Apply auto-spacing to each page.
                foreach (Page page in diagram.Pages)
                {
                    page.AutoSpaceShapes(page.Shapes, _options);
                }

                // Save the modified diagram.
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console.
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}