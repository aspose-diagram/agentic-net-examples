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

        // Load the diagram inside a using block
        using (Diagram diagram = new Diagram(inputPath))
        {
            try
            {
                // Iterate through all pages
                foreach (Page page in diagram.Pages)
                {
                    // Iterate through all shapes on the page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip deleted shapes
                        if (shape.Del == BOOL.True)
                            continue;

                        // Identify rectangle shapes by master name
                        if (shape.Master != null && shape.Master.Name == "Rectangle")
                        {
                            // Add connection point at top‑left corner
                            Connection topLeft = new Connection();
                            topLeft.X.Ufe.F = "-LocPinX";
                            topLeft.Y.Ufe.F = "-LocPinY";
                            shape.Connections.Add(topLeft);

                            // Add connection point at top‑right corner
                            Connection topRight = new Connection();
                            topRight.X.Ufe.F = "Width-LocPinX";
                            topRight.Y.Ufe.F = "-LocPinY";
                            shape.Connections.Add(topRight);

                            // Add connection point at bottom‑left corner
                            Connection bottomLeft = new Connection();
                            bottomLeft.X.Ufe.F = "-LocPinX";
                            bottomLeft.Y.Ufe.F = "Height-LocPinY";
                            shape.Connections.Add(bottomLeft);

                            // Add connection point at bottom‑right corner
                            Connection bottomRight = new Connection();
                            bottomRight.X.Ufe.F = "Width-LocPinX";
                            bottomRight.Y.Ufe.F = "Height-LocPinY";
                            shape.Connections.Add(bottomRight);

                            // Assuming only one rectangle needs processing; exit loops
                            goto SaveDiagram;
                        }
                    }
                }

            SaveDiagram:
                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
            }
        }
    }
}