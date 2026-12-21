using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.ActiveXControls;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths.
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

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

            // Iterate through all pages and shapes.
            foreach (Page page in diagram.Pages)
            {
                foreach (Shape shape in page.Shapes)
                {
                    // Check if the shape contains an ActiveX control before accessing it.
                    if (shape.ActiveXControl != null)
                    {
                        // Access members safely after null check.
                        var control = shape.ActiveXControl;
                        // Output basic information about the control.
                        Console.WriteLine($"Shape ID {shape.ID} contains ActiveX control of type {control.Type}");
                        
                        // Example of accessing a specific property based on control type.
                        // Here we demonstrate handling a CheckBox control.
                        if (control.Type == ControlType.CheckBox)
                        {
                            // Cast to the concrete CheckBox control class.
                            CheckBoxActiveXControl checkBox = (CheckBoxActiveXControl)control;
                            // Output the current value of the checkbox.
                            Console.WriteLine($"  CheckBox value: {checkBox.Value}");
                        }
                    }
                }
            }

            // Save the diagram (unchanged) to the output path.
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Write any errors to the error console.
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}