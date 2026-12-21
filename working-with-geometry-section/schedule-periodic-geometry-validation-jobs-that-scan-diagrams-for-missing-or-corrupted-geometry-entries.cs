using System;
using System.IO;
using System.Threading;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input diagram path
        string inputPath = "input.vsdx";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Set validation interval (e.g., every 5 minutes)
        TimeSpan interval = TimeSpan.FromMinutes(5);

        // Create a timer that triggers the validation job periodically
        Timer timer = new Timer(state => ValidateDiagramGeometry(inputPath), null, TimeSpan.Zero, interval);

        // Keep the application running indefinitely
        Thread.Sleep(Timeout.Infinite);
    }

    // Performs geometry validation on the diagram at the specified path
    private static void ValidateDiagramGeometry(string diagramPath)
    {
        try
        {
            // Load diagram inside a using block as required
            using (Diagram diagram = new Diagram(diagramPath))
            {
                Console.WriteLine($"[{DateTime.Now}] Starting geometry validation for '{diagramPath}'.");

                // Iterate through each page
                for (int pageIndex = 0; pageIndex < diagram.Pages.Count; pageIndex++)
                {
                    Page page = diagram.Pages[pageIndex];

                    // Iterate through each shape on the page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip deleted shapes
                        if (shape.Del == BOOL.True)
                            continue;

                        // Check if geometry collection exists
                        if (shape.Geoms == null || shape.Geoms.Count == 0)
                        {
                            Console.WriteLine($"Shape ID {shape.ID} on page {pageIndex + 1} is missing geometry.");
                            continue;
                        }

                        // Validate each geometry section
                        foreach (Geom geom in shape.Geoms)
                        {
                            // Ensure coordinate collection exists
                            if (geom.CoordinateCol == null || geom.CoordinateCol.Count == 0)
                            {
                                Console.WriteLine($"Shape ID {shape.ID} on page {pageIndex + 1} has corrupted geometry (empty coordinates).");
                            }
                        }
                    }
                }

                Console.WriteLine($"[{DateTime.Now}] Geometry validation completed.");
            }
        }
        catch (Exception ex)
        {
            // Log any errors that occur during validation
            Console.Error.WriteLine($"Error during geometry validation: {ex.Message}");
        }
    }
}