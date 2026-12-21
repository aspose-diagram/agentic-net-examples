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
            // Load the diagram from the input file.
            Diagram diagram = new Diagram(inputPath);

            // Iterate through all pages and shapes to find ActiveX controls.
            foreach (Page page in diagram.Pages)
            {
                // Shapes collection is zero‑based.
                for (int i = 0; i < page.Shapes.Count; i++)
                {
                    Shape shape = page.Shapes[i];
                    // Retrieve the ActiveX control attached to the shape, if any.
                    ActiveXControl? activeX = shape.ActiveXControl;
                    if (activeX == null)
                        continue;

                    // Prepare a description for logging purposes.
                    string controlDesc = $"Shape ID {shape.ID}, Control Type {activeX.Type}";

                    // Attempt to modify properties based on the specific control type.
                    switch (activeX.Type)
                    {
                        case ControlType.CommandButton:
                            // Cast to the specific control class.
                            var cmdBtn = (CommandButtonActiveXControl)activeX;
                            // Example: modify the Caption property.
                            SetPropertySafely(
                                () => { cmdBtn.Caption = "New Caption"; },
                                "Caption",
                                controlDesc);
                            break;

                        case ControlType.TextBox:
                            var txtBox = (TextBoxActiveXControl)activeX;
                            // Example: modify the Text property.
                            SetPropertySafely(
                                () => { txtBox.Text = "New Text"; },
                                "Text",
                                controlDesc);
                            break;

                        case ControlType.CheckBox:
                            var chkBox = (CheckBoxActiveXControl)activeX;
                            // Example: modify the IsChecked property (may be read‑only).
                            // Changed to use bool literal as IsChecked expects a bool, not BOOL.
                            SetPropertySafely(
                                () => { chkBox.IsChecked = true; },
                                "IsChecked",
                                controlDesc);
                            break;

                        case ControlType.Image:
                            var imgCtrl = (ImageActiveXControl)activeX;
                            // Example: modify the Picture property with an empty byte array.
                            SetPropertySafely(
                                () => { imgCtrl.Picture = new byte[0]; },
                                "Picture",
                                controlDesc);
                            break;

                        // Add handling for other control types as needed.
                        default:
                            // For unsupported control types, log that no modification is attempted.
                            Console.WriteLine($"[Info] No modification logic for {controlDesc}.");
                            break;
                    }
                }
            }

            // Save the modified diagram to the output file.
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Log any unexpected errors.
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }

    /// <summary>
    /// Attempts to set a property and logs a warning if the property is read‑only or an error occurs.
    /// </summary>
    /// <param name="setAction">The action that sets the property.</param>
    /// <param name="propertyName">Name of the property being set.</param>
    /// <param name="controlDescription">Description of the control for logging.</param>
    private static void SetPropertySafely(Action setAction, string propertyName, string controlDescription)
    {
        try
        {
            setAction();
            Console.WriteLine($"[Info] Successfully set {propertyName} on {controlDescription}.");
        }
        catch (Exception ex)
        {
            // Log a warning instead of throwing, indicating the property may be read‑only.
            Console.WriteLine($"[Warning] Could not set {propertyName} on {controlDescription}: {ex.Message}");
        }
    }
}
