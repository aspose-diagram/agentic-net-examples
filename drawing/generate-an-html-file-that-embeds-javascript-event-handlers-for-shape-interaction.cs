using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file
        string inputPath = "input.vsdx";
        // Output HTML file
        string outputPath = "output.html";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        Diagram diagram;
        try
        {
            // Load the Visio diagram
            diagram = new Diagram(inputPath);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to load diagram: {ex.Message}");
            return;
        }

        try
        {
            // Create HTML file with basic structure and JavaScript
            using (StreamWriter writer = new StreamWriter(outputPath))
            {
                // Write HTML header
                writer.WriteLine("<!DOCTYPE html>");
                writer.WriteLine("<html lang=\"en\">");
                writer.WriteLine("<head>");
                writer.WriteLine("    <meta charset=\"UTF-8\">");
                writer.WriteLine("    <title>Visio Shapes Interaction</title>");
                writer.WriteLine("    <style>");
                writer.WriteLine("        .shape { cursor: pointer; display: inline-block; }");
                writer.WriteLine("    </style>");
                writer.WriteLine("    <script>");
                writer.WriteLine("        function onShapeClick(id) {");
                writer.WriteLine("            console.log('Shape clicked: ' + id);");
                writer.WriteLine("            alert('Shape clicked: ' + id);");
                writer.WriteLine("        }");
                writer.WriteLine("    </script>");
                writer.WriteLine("</head>");
                writer.WriteLine("<body>");
                writer.WriteLine("    <h1>Visio Shapes</h1>");

                // Iterate through pages and shapes
                foreach (Page page in diagram.Pages)
                {
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip deleted shapes
                        if (shape.Del == BOOL.False)
                        {
                            string shapeId = shape.ID.ToString();
                            string shapeName = shape.NameU ?? $"Shape_{shapeId}";
                            // Write a div representing the shape with an onclick handler
                            writer.WriteLine($"    <div id=\"shape_{shapeId}\" class=\"shape\" onclick=\"onShapeClick('{shapeId}')\" style=\"border:1px solid #000; padding:5px; margin:5px;\">{shapeName}</div>");
                        }
                    }
                }

                // Close HTML body
                writer.WriteLine("</body>");
                writer.WriteLine("</html>");
            }

            Console.WriteLine($"HTML file generated successfully: {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to generate HTML: {ex.Message}");
        }
    }
}