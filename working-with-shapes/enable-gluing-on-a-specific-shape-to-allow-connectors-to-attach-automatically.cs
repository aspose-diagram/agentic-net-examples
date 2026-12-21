using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Manipulation;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // Output Visio file path
        string outputPath = "output.vsdx";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram from the input file
            Diagram diagram = new Diagram(inputPath);

            // Retrieve the page where the shapes reside (using a known page name)
            Page page = diagram.Pages.GetPage("Page-1");

            // IDs of the shapes to be glued (example IDs from documentation)
            long shape1Id = 7;   // Shape that will receive the glue
            long shape2Id = 494; // Shape that will be glued to shape1

            // Enable gluing by attaching shape2 to shape1 at the center connection point
            page.GlueShapes(shape1Id, ConnectionPointPlace.Center, shape2Id);

            // Save the modified diagram to the output file
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}