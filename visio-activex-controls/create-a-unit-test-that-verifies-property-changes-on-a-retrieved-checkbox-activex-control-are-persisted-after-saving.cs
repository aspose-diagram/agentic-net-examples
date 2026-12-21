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

        // Verify the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Load the diagram, add a CheckBox ActiveX control, modify its properties, and save.
        try
        {
            // Load the diagram from the input file.
            Diagram diagram = new Diagram(inputPath);

            // Ensure there is at least one page.
            if (diagram.Pages.Count == 0)
            {
                Console.Error.WriteLine("The diagram contains no pages.");
                return;
            }

            // Use the first page.
            Page page = diagram.Pages[0];

            // Add a CheckBox ActiveX control to the page.
            // The AddActiveXControl method returns the shape ID (long), not a Shape object.
            long checkBoxShapeId = page.AddActiveXControl(ControlType.CheckBox, 2.0, 2.0, 1.0, 0.5);
            Shape checkBoxShape = page.Shapes.GetShape(checkBoxShapeId); // Retrieve the Shape by its ID.

            // Retrieve the ActiveX control from the shape and cast it.
            CheckBoxActiveXControl checkBox = (CheckBoxActiveXControl)checkBoxShape.ActiveXControl;

            // Modify properties of the CheckBox control.
            checkBox.Caption = "Test CheckBox";
            checkBox.Value = CheckValueType.Checked;

            // Save the modified diagram.
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during diagram modification or saving: {ex.Message}");
            return;
        }

        // Reload the saved diagram and verify that the properties persisted.
        try
        {
            // Load the diagram that was just saved.
            Diagram loadedDiagram = new Diagram(outputPath);

            // Ensure the diagram has at least one page.
            if (loadedDiagram.Pages.Count == 0)
            {
                Console.Error.WriteLine("The loaded diagram contains no pages.");
                return;
            }

            // Use the first page.
            Page loadedPage = loadedDiagram.Pages[0];

            // Locate the first CheckBox ActiveX control on the page.
            CheckBoxActiveXControl loadedCheckBox = null;
            foreach (Shape shape in loadedPage.Shapes)
            {
                if (shape.ActiveXControl != null && shape.ActiveXControl.Type == ControlType.CheckBox)
                {
                    loadedCheckBox = (CheckBoxActiveXControl)shape.ActiveXControl;
                    break;
                }
            }

            if (loadedCheckBox == null)
            {
                throw new Exception("CheckBox ActiveX control not found after reload.");
            }

            // Verify that the Caption persisted.
            if (loadedCheckBox.Caption != "Test CheckBox")
            {
                throw new Exception($"Caption mismatch. Expected 'Test CheckBox', got '{loadedCheckBox.Caption}'.");
            }

            // Verify that the Value persisted.
            if (loadedCheckBox.Value != CheckValueType.Checked)
            {
                throw new Exception($"Value mismatch. Expected 'Checked', got '{loadedCheckBox.Value}'.");
            }

            Console.WriteLine("CheckBox ActiveX control properties persisted successfully.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during verification: {ex.Message}");
        }
    }
}
