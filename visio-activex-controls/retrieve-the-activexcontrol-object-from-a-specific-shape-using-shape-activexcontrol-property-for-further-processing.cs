using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.ActiveXControls;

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
            // Load the diagram
            Diagram diagram = new Diagram(inputPath);

            // Ensure there is at least one page and one shape
            if (diagram.Pages.Count == 0)
            {
                Console.Error.WriteLine("The diagram contains no pages.");
                return;
            }

            Page firstPage = diagram.Pages[0];
            if (firstPage.Shapes.Count == 0)
            {
                Console.Error.WriteLine("The first page contains no shapes.");
                return;
            }

            // Retrieve the first shape on the first page
            Shape shape = firstPage.Shapes[0];

            // Access the ActiveX control attached to the shape
            ActiveXControl activeX = shape.ActiveXControl;
            if (activeX == null)
            {
                Console.WriteLine("The selected shape does not contain an ActiveX control.");
            }
            else
            {
                // Output basic information about the control
                Console.WriteLine($"ActiveX Control Type: {activeX.Type}");

                // Example: if the control is a CommandButton, cast and modify its Caption
                if (activeX.Type == ControlType.CommandButton)
                {
                    CommandButtonActiveXControl button = (CommandButtonActiveXControl)activeX;
                    Console.WriteLine($"Original Caption: {button.Caption}");
                    // Modify the caption
                    button.Caption = "Updated Caption";
                    Console.WriteLine($"Updated Caption: {button.Caption}");
                }
                // Additional processing for other control types can be added here
            }

            // Save the diagram (with any modifications) to the output file
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
            Console.WriteLine($"Diagram saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}