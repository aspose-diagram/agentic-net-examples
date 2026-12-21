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
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Ensure there is at least one page and one shape
                if (diagram.Pages.Count == 0)
                {
                    Console.Error.WriteLine("The diagram contains no pages.");
                    return;
                }

                var page = diagram.Pages[0];
                if (page.Shapes.Count == 0)
                {
                    Console.Error.WriteLine("The first page contains no shapes.");
                    return;
                }

                // Select the first shape on the page
                Shape shape = page.Shapes[0];

                // Add new connection points to the shape
                Connection conn1 = new Connection();
                conn1.X.Ufe.F = "Width*0.25";
                conn1.Y.Ufe.F = "Height*0";
                shape.Connections.Add(conn1);

                Connection conn2 = new Connection();
                conn2.X.Ufe.F = "Width*0.75";
                conn2.Y.Ufe.F = "Height*0";
                shape.Connections.Add(conn2);

                // Verify that all connection points exist and are correctly typed
                int index = 0;
                foreach (Connection conn in shape.Connections)
                {
                    index++;

                    // Check that the connection object and its X/Y expressions are not null or empty
                    if (conn == null)
                    {
                        throw new Exception($"Connection #{index} is null.");
                    }

                    if (conn.X == null || conn.Y == null)
                    {
                        throw new Exception($"Connection #{index} has null X or Y property.");
                    }

                    string xExpr = conn.X.Ufe.F;
                    string yExpr = conn.Y.Ufe.F;

                    if (string.IsNullOrWhiteSpace(xExpr) || string.IsNullOrWhiteSpace(yExpr))
                    {
                        throw new Exception($"Connection #{index} has empty X or Y expression.");
                    }

                    // Output verification result for this connection point
                    Console.WriteLine($"Connection #{index}: X = \"{xExpr}\", Y = \"{yExpr}\"");
                }

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
                Console.WriteLine($"Diagram saved to {outputPath}");
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}