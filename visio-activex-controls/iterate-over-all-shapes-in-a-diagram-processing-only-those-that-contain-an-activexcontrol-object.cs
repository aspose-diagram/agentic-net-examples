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

        // Verify that the input file exists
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
                // Iterate through each page in the diagram
                foreach (Page page in diagram.Pages)
                {
                    // Iterate through each shape on the current page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Check if the shape contains an ActiveX control
                        if (shape.ActiveXControl != null)
                        {
                            // Output basic information about the shape and its ActiveX control
                            Console.WriteLine($"Shape ID: {shape.ID}, NameU: {shape.NameU}");

                            // Determine the type of ActiveX control and perform type‑specific processing
                            ControlType ctrlType = shape.ActiveXControl.Type;

                            Console.WriteLine($"  ActiveX Control Type: {ctrlType}");

                            // Example processing for a CommandButton control
                            if (ctrlType == ControlType.CommandButton)
                            {
                                // Cast to the specific control class
                                CommandButtonActiveXControl button = (CommandButtonActiveXControl)shape.ActiveXControl;
                                // Modify the caption property as a demonstration
                                button.Caption = "Processed Button";
                                Console.WriteLine($"  Updated Caption: {button.Caption}");
                            }
                            // Example processing for an Image control
                            else if (ctrlType == ControlType.Image)
                            {
                                ImageActiveXControl imgCtrl = (ImageActiveXControl)shape.ActiveXControl;
                                // Example: assign a placeholder image byte array (empty in this demo)
                                imgCtrl.Picture = new byte[0];
                                Console.WriteLine("  Image control picture cleared.");
                            }
                            // Add additional control type handling as needed
                        }
                    }
                }

                // Optionally, save the modified diagram to a new file
                string outputPath = "output.vsdx";
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
                Console.WriteLine($"Diagram saved to {outputPath}");
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}