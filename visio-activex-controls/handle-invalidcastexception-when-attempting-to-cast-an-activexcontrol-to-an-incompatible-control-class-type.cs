using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.ActiveXControls;

class Program
{
    static void Main(string[] args)
    {
        // Input and output file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Ensure the diagram has at least one page
            if (diagram.Pages.Count == 0)
            {
                Console.Error.WriteLine("The diagram contains no pages.");
                return;
            }

            // Work with the first page
            Page page = diagram.Pages[0];

            // Iterate through all shapes on the page
            foreach (Shape shape in page.Shapes)
            {
                // Check if the shape contains an ActiveX control
                if (shape.ActiveXControl != null)
                {
                    try
                    {
                        // Attempt to cast to CommandButtonActiveXControl
                        CommandButtonActiveXControl button = (CommandButtonActiveXControl)shape.ActiveXControl;

                        // Modify a property of the command button
                        button.Caption = "Updated Caption";

                        Console.WriteLine($"Shape ID {shape.ID}: CommandButton caption updated.");
                    }
                    catch (InvalidCastException)
                    {
                        // Handle the case where the control is not a CommandButtonActiveXControl
                        Console.WriteLine($"Shape ID {shape.ID}: ActiveX control is not a CommandButton. Skipping.");
                    }
                }
            }

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
            Console.WriteLine($"Diagram saved to {outputPath}");
        }
        catch (Exception ex)
        {
            // Log any unexpected errors
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}