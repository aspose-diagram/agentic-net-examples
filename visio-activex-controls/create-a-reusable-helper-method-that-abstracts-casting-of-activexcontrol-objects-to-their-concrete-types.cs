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

            // Iterate pages to find a shape with an ActiveX control
            foreach (Page page in diagram.Pages)
            {
                foreach (Shape shape in page.Shapes)
                {
                    if (shape.ActiveXControl != null)
                    {
                        // Use the helper to obtain the concrete ActiveX control instance
                        object concreteCtrl = GetConcreteActiveXControl(shape);
                        if (concreteCtrl == null)
                        {
                            Console.WriteLine("ActiveX control could not be resolved.");
                            continue;
                        }

                        // Example: modify a property based on the concrete type
                        if (concreteCtrl is CommandButtonActiveXControl btn)
                        {
                            // Set the caption of a command button
                            btn.Caption = "Clicked!";
                            Console.WriteLine("CommandButton caption updated.");
                        }
                        else if (concreteCtrl is CheckBoxActiveXControl chk)
                        {
                            // Set the check state
                            chk.Value = CheckValueType.Checked;
                            Console.WriteLine("CheckBox set to Checked.");
                        }
                        else if (concreteCtrl is TextBoxActiveXControl txt)
                        {
                            // Set the text content
                            txt.Text = "Hello World";
                            Console.WriteLine("TextBox text updated.");
                        }
                        else if (concreteCtrl is ImageActiveXControl img)
                        {
                            // Assign an image to the control (example uses a placeholder image file)
                            string imagePath = "image.png";
                            if (File.Exists(imagePath))
                            {
                                img.Picture = File.ReadAllBytes(imagePath);
                                Console.WriteLine("ImageActiveXControl picture set.");
                            }
                            else
                            {
                                Console.WriteLine($"Image file not found: {imagePath}");
                            }
                        }
                        // Additional control types can be handled similarly

                        // For demonstration, stop after processing the first control
                        break;
                    }
                }
            }

            // Optionally save the modified diagram
            string outputPath = "output.vsdx";
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
            Console.WriteLine($"Diagram saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }

    /// <summary>
    /// Returns the concrete ActiveX control instance based on its ControlType.
    /// </summary>
    /// <param name="shape">Shape containing the ActiveX control.</param>
    /// <returns>Concrete ActiveX control object or null if none.</returns>
    static object GetConcreteActiveXControl(Shape shape)
    {
        if (shape == null) throw new ArgumentNullException(nameof(shape));

        ActiveXControl baseCtrl = shape.ActiveXControl;
        if (baseCtrl == null) return null;

        // Cast to the specific control class according to its type
        switch (baseCtrl.Type)
        {
            case ControlType.CommandButton:
                return (CommandButtonActiveXControl)baseCtrl;
            case ControlType.Image:
                return (ImageActiveXControl)baseCtrl;
            case ControlType.CheckBox:
                return (CheckBoxActiveXControl)baseCtrl;
            case ControlType.TextBox:
                return (TextBoxActiveXControl)baseCtrl;
            case ControlType.ComboBox:
                return (ComboBoxActiveXControl)baseCtrl;
            case ControlType.ListBox:
                return (ListBoxActiveXControl)baseCtrl;
            case ControlType.SpinButton:
                return (SpinButtonActiveXControl)baseCtrl;
            case ControlType.ScrollBar:
                return (ScrollBarActiveXControl)baseCtrl;
            case ControlType.RadioButton:
                return (RadioButtonActiveXControl)baseCtrl;
            case ControlType.Label:
                return (LabelActiveXControl)baseCtrl;
            case ControlType.ToggleButton:
                return (ToggleButtonActiveXControl)baseCtrl;
            default:
                // Return the base control if the type is unrecognized
                return baseCtrl;
        }
    }
}