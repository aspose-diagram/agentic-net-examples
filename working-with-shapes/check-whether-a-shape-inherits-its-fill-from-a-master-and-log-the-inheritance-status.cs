using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file
        string inputPath = "input.vsdx";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram
            Diagram diagram = new Diagram(inputPath);

            // Iterate through all pages
            foreach (Page page in diagram.Pages)
            {
                // Iterate through all shapes on the page
                foreach (Shape shape in page.Shapes)
                {
                    // Skip deleted shapes
                    if (shape.Del == BOOL.True)
                        continue;

                    // Determine if the shape has a master
                    bool hasMaster = shape.Master != null;

                    // Determine fill inheritance status
                    bool inheritsFill = false;
                    if (hasMaster)
                    {
                        // Compare foreground fill values of the shape and its inherited fill
                        string shapeFill = shape.Fill.FillForegnd.Value?.ToString();
                        string inheritFill = shape.InheritFill.FillForegnd.Value?.ToString();
                        inheritsFill = shapeFill == inheritFill;
                    }

                    // Log the inheritance status
                    if (hasMaster)
                    {
                        string status = inheritsFill ? "inherits fill from master" : "does NOT inherit fill from master";
                        Console.WriteLine($"Shape ID {shape.ID}, NameU '{shape.NameU}': {status}");
                    }
                    else
                    {
                        Console.WriteLine($"Shape ID {shape.ID}, NameU '{shape.NameU}': no master");
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}