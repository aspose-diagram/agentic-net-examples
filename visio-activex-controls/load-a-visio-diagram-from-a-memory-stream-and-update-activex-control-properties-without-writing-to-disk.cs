using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.ActiveXControls;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path (loaded into memory)
        string inputPath = "input.vsdx";
        // Output Visio file path (saved after modifications)
        string outputPath = "output.vsdx";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram into a memory stream
            byte[] fileBytes = File.ReadAllBytes(inputPath);
            using (MemoryStream memoryStream = new MemoryStream(fileBytes))
            {
                // Create Diagram from the memory stream
                using (Diagram diagram = new Diagram(memoryStream))
                {
                    // Iterate through all pages
                    foreach (Page page in diagram.Pages)
                    {
                        // Iterate through all shapes on the page
                        for (int i = 0; i < page.Shapes.Count; i++)
                        {
                            Shape shape = page.Shapes[i];

                            // Check if the shape contains an ActiveX control
                            if (shape.ActiveXControl != null)
                            {
                                // Example: Update TextBox ActiveX control text
                                if (shape.ActiveXControl.Type == ControlType.TextBox)
                                {
                                    TextBoxActiveXControl txtCtrl = (TextBoxActiveXControl)shape.ActiveXControl;
                                    txtCtrl.Text = "Updated Text";
                                }

                                // Example: Enable a CheckBox ActiveX control (if present)
                                if (shape.ActiveXControl.Type == ControlType.CheckBox)
                                {
                                    // The IsEnabled property is a plain bool
                                    shape.ActiveXControl.IsEnabled = true;
                                }

                                // Example: Disable any other ActiveX control
                                // (demonstrates use of the generic IsEnabled property)
                                if (shape.ActiveXControl.Type != ControlType.TextBox && shape.ActiveXControl.Type != ControlType.CheckBox)
                                {
                                    shape.ActiveXControl.IsEnabled = false;
                                }
                            }
                        }
                    }

                    // Save the modified diagram to the output file
                    diagram.Save(outputPath, SaveFileFormat.Vsdx);
                }
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}