using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.AutoLayout;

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
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Prepare auto‑spacing options (default distances)
                AutoSpaceOptions spaceOptions = new AutoSpaceOptions();

                // Apply auto‑spacing to each page
                foreach (Page page in diagram.Pages)
                {
                    page.AutoSpaceShapes(page.Shapes, spaceOptions);
                }

                // Verify that every connector remains attached to existing source and target shapes
                bool allConnectorsValid = true;

                foreach (Page page in diagram.Pages)
                {
                    // Iterate over all connections on the page
                    foreach (Connect connect in page.Connects)
                    {
                        long sourceId = connect.FromSheet;
                        long targetId = connect.ToSheet;

                        // Retrieve source and target shapes
                        Shape sourceShape = page.Shapes.GetShape(sourceId);
                        Shape targetShape = page.Shapes.GetShape(targetId);

                        // Check existence and non‑deletion of source shape
                        if (sourceShape == null || sourceShape.Del == BOOL.True)
                        {
                            Console.Error.WriteLine($"Connector (FromSheet ID {sourceId}) has an invalid source shape.");
                            allConnectorsValid = false;
                        }

                        // Check existence and non‑deletion of target shape
                        if (targetShape == null || targetShape.Del == BOOL.True)
                        {
                            Console.Error.WriteLine($"Connector (ToSheet ID {targetId}) has an invalid target shape.");
                            allConnectorsValid = false;
                        }
                    }
                }

                if (!allConnectorsValid)
                {
                    throw new Exception("One or more connectors are not correctly attached after spacing.");
                }

                Console.WriteLine("All connectors are correctly attached after spacing.");

                // Save the updated diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}