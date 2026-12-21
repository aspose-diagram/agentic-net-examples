using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.ActiveXControls;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file containing ActiveX controls
        string inputPath = "input.vsdx";
        // Output Visio file after modifications
        string outputPath = "output.vsdx";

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
                // Iterate through all pages
                foreach (Page page in diagram.Pages)
                {
                    // Iterate through all shapes on the page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Check if the shape hosts an ActiveX control
                        if (shape.ActiveXControl != null)
                        {
                            // Determine the control type and cast accordingly
                            if (shape.ActiveXControl.Type == ControlType.CommandButton)
                            {
                                // Cast to CommandButtonActiveXControl
                                CommandButtonActiveXControl cmdBtn = (CommandButtonActiveXControl)shape.ActiveXControl;
                                // Update properties of the command button
                                cmdBtn.Caption = "Updated Button";
                                cmdBtn.Width = 2.0;   // Width in inches
                                cmdBtn.Height = 0.5;  // Height in inches
                            }
                            else if (shape.ActiveXControl.Type == ControlType.TextBox)
                            {
                                // Cast to TextBoxActiveXControl
                                TextBoxActiveXControl txtBox = (TextBoxActiveXControl)shape.ActiveXControl;
                                // Update the text content of the textbox
                                txtBox.Text = "New Text Content";
                            }
                            // Additional ActiveX control types can be handled here
                        }
                    }
                }

                // Save the modified diagram to a new file
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}