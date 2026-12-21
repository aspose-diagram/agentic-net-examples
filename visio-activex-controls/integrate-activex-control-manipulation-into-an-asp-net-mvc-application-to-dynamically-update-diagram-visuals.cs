using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.ActiveXControls;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input and output file paths.
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify that the input diagram exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block.
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Ensure the diagram contains at least one page.
                if (diagram.Pages.Count == 0)
                {
                    Console.Error.WriteLine("The diagram contains no pages.");
                    return;
                }

                // Work with the first page.
                Page page = diagram.Pages[0];

                // ------------------------------------------------------------
                // Insert a CommandButton ActiveX control onto the page.
                // ------------------------------------------------------------
                double buttonX = 2.0;      // X position in inches.
                double buttonY = 2.0;      // Y position in inches.
                double buttonWidth = 1.5;  // Width in inches.
                double buttonHeight = 0.5; // Height in inches.

                // AddActiveXControl returns the shape ID (long).
                long buttonShapeId = page.AddActiveXControl(ControlType.CommandButton, buttonX, buttonY, buttonWidth, buttonHeight);

                // Retrieve the created shape using its ID.
                Shape buttonShape = page.Shapes.GetShape(buttonShapeId);

                // Verify the shape actually contains an ActiveX control of the expected type.
                if (buttonShape.ActiveXControl != null && buttonShape.ActiveXControl.Type == ControlType.CommandButton)
                {
                    // Cast to the specific control class.
                    CommandButtonActiveXControl cmdButton = (CommandButtonActiveXControl)buttonShape.ActiveXControl;

                    // Set visual properties.
                    cmdButton.Caption = "Click Me";
                    cmdButton.Width = buttonWidth;
                    cmdButton.Height = buttonHeight;

                    // Enable the control using a native bool (BOOL enum is not required here).
                    cmdButton.IsEnabled = true; // Changed from BOOL.True to bool.
                }

                // ------------------------------------------------------------
                // Retrieve existing CommandButton controls and modify them.
                // ------------------------------------------------------------
                foreach (Shape shape in page.Shapes)
                {
                    if (shape.ActiveXControl != null && shape.ActiveXControl.Type == ControlType.CommandButton)
                    {
                        CommandButtonActiveXControl existingButton = (CommandButtonActiveXControl)shape.ActiveXControl;

                        // Update caption and disable the control as an example.
                        existingButton.Caption = "Updated Caption";
                        existingButton.IsEnabled = false; // Changed from BOOL.False to bool.
                    }
                }

                // ------------------------------------------------------------
                // Save the modified diagram to a new file.
                // ------------------------------------------------------------
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
                Console.WriteLine($"Diagram saved successfully to {outputPath}");
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error stream.
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}
