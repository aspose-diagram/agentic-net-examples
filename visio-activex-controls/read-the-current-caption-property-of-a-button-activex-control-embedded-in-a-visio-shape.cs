using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.ActiveXControls;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file containing the shape with a Button ActiveX control.
        string inputPath = "input.vsdx";

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram.
            Diagram diagram = new Diagram(inputPath);

            bool captionFound = false;

            // Iterate through all pages.
            foreach (Page page in diagram.Pages)
            {
                // Iterate through all shapes on the page.
                foreach (Shape shape in page.Shapes)
                {
                    // Skip deleted shapes.
                    if (shape.Del == BOOL.True)
                        continue;

                    // Ensure the shape contains an ActiveX control.
                    if (shape.ActiveXControl == null)
                        continue;

                    // Check if the control is a CommandButton (Button).
                    if (shape.ActiveXControl.Type == ControlType.CommandButton)
                    {
                        // Cast to the specific CommandButtonActiveXControl type.
                        CommandButtonActiveXControl button = (CommandButtonActiveXControl)shape.ActiveXControl;

                        // Retrieve the Caption property.
                        string caption = button.Caption ?? string.Empty;

                        Console.WriteLine($"Button Caption: {caption}");
                        captionFound = true;
                        // If only the first button is needed, break out of loops.
                        break;
                    }
                }

                if (captionFound)
                    break;
            }

            if (!captionFound)
            {
                Console.WriteLine("No Button ActiveX control with a Caption was found in the diagram.");
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console.
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}