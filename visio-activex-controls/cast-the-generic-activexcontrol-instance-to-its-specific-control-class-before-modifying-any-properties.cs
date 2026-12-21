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

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Iterate through all pages and shapes to find ActiveX controls
            foreach (Page page in diagram.Pages)
            {
                // Use GetShape to retrieve shapes by their unique ID
                foreach (Shape shape in page.Shapes)
                {
                    // Check if the shape contains an ActiveX control
                    if (shape.ActiveXControl == null)
                        continue;

                    // Determine the specific control type
                    ControlType ctrlType = shape.ActiveXControl.Type;

                    // Cast to the appropriate specific control class and modify properties
                    if (ctrlType == ControlType.CommandButton)
                    {
                        // Cast to CommandButtonActiveXControl
                        CommandButtonActiveXControl btn = (CommandButtonActiveXControl)shape.ActiveXControl;
                        // Modify the caption of the command button
                        btn.Caption = "Clicked";
                    }
                    else if (ctrlType == ControlType.CheckBox)
                    {
                        // Cast to CheckBoxActiveXControl
                        CheckBoxActiveXControl chk = (CheckBoxActiveXControl)shape.ActiveXControl;
                        // Set the check value to Checked
                        chk.Value = CheckValueType.Checked;
                    }
                    else if (ctrlType == ControlType.Image)
                    {
                        // Cast to ImageActiveXControl
                        ImageActiveXControl img = (ImageActiveXControl)shape.ActiveXControl;
                        // Assign an image to the control (example uses a placeholder image file)
                        string imagePath = "image.png";
                        if (File.Exists(imagePath))
                        {
                            img.Picture = File.ReadAllBytes(imagePath);
                        }
                    }
                    // Add handling for other control types as needed
                }
            }

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Output any errors that occur during processing
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}