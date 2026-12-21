using System;
using System.IO;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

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
            // Load the diagram inside a using block (Diagram implements IDisposable)
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Collect warnings during a dummy save
                var warningCollector = new WarningCollector();

                // Prepare save options with warning callback (use concrete DiagramSaveOptions)
                var saveOptions = new DiagramSaveOptions(SaveFileFormat.Vsdx);
                saveOptions.WarningCallback = warningCollector;

                // Perform a dummy save to a memory stream to capture warnings
                using (var ms = new MemoryStream())
                {
                    diagram.Save(ms, saveOptions);
                }

                // Extract shape IDs from warning descriptions
                var shapeIdsWithWarnings = new HashSet<long>();
                foreach (WarningInfo warning in warningCollector.Warnings)
                {
                    if (warning?.Description == null) continue;

                    // Find all integer numbers in the description (possible shape IDs)
                    foreach (Match match in Regex.Matches(warning.Description, @"\b\d+\b"))
                    {
                        if (long.TryParse(match.Value, out long id))
                        {
                            shapeIdsWithWarnings.Add(id);
                        }
                    }
                }

                // Apply transparent background to shapes that have warnings
                foreach (Page page in diagram.Pages)
                {
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip deleted shapes
                        if (shape.Del == BOOL.True) continue;

                        // Shape.ID provides the unique identifier of the shape
                        if (shapeIdsWithWarnings.Contains(shape.ID))
                        {
                            // Ensure solid fill pattern
                            shape.Fill.FillPattern.Value = 1; // Solid fill

                            // Set foreground transparency to 50% (0.5)
                            shape.Fill.FillForegndTrans.Value = 0.5;
                        }
                    }
                }

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}

// Implementation of IWarningCallback to collect warnings
class WarningCollector : IWarningCallback
{
    public List<WarningInfo> Warnings { get; } = new List<WarningInfo>();

    // Called by Aspose.Diagram for each warning
    public void Warning(WarningInfo info)
    {
        if (info != null)
        {
            Warnings.Add(info);
        }
    }
}
