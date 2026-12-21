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
        string imagePath = "image.png";

        // Guard against missing input files
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }
        if (!File.Exists(imagePath))
        {
            Console.Error.WriteLine($"Image file does not exist: {imagePath}");
            return;
        }

        try
        {
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Iterate through all pages and shapes
            foreach (Page page in diagram.Pages)
            {
                foreach (Shape shape in page.Shapes)
                {
                    // Check if the shape contains an ActiveX control
                    if (shape.ActiveXControl == null)
                        continue;

                    // Determine the type of ActiveX control
                    ControlType controlType = shape.ActiveXControl.Type;

                    // Process CommandButton controls
                    if (controlType == ControlType.CommandButton)
                    {
                        CommandButtonActiveXControl btn = (CommandButtonActiveXControl)shape.ActiveXControl;

                        // Log and update Caption
                        string oldCaption = btn.Caption;
                        string newCaption = "New Caption";
                        btn.Caption = newCaption;
                        Console.WriteLine($"Shape ID {shape.ID}: Caption changed from '{oldCaption}' to '{newCaption}'");

                        // Log and update Width
                        double oldWidth = btn.Width;
                        double newWidth = oldWidth + 0.5;
                        btn.Width = newWidth;
                        Console.WriteLine($"Shape ID {shape.ID}: Width changed from {oldWidth} to {newWidth}");

                        // Log and update Height
                        double oldHeight = btn.Height;
                        double newHeight = oldHeight + 0.5;
                        btn.Height = newHeight;
                        Console.WriteLine($"Shape ID {shape.ID}: Height changed from {oldHeight} to {newHeight}");
                    }
                    // Process TextBox controls
                    else if (controlType == ControlType.TextBox)
                    {
                        TextBoxActiveXControl txt = (TextBoxActiveXControl)shape.ActiveXControl;

                        // Log and update Text
                        string oldText = txt.Text;
                        string newText = "Updated Text";
                        txt.Text = newText;
                        Console.WriteLine($"Shape ID {shape.ID}: Text changed from '{oldText}' to '{newText}'");
                    }
                    // Process Image controls
                    else if (controlType == ControlType.Image)
                    {
                        ImageActiveXControl img = (ImageActiveXControl)shape.ActiveXControl;

                        // Log and update Picture
                        int oldSize = img.Picture?.Length ?? 0;
                        byte[] newPicture = File.ReadAllBytes(imagePath);
                        img.Picture = newPicture;
                        int newSize = newPicture.Length;
                        Console.WriteLine($"Shape ID {shape.ID}: Picture size changed from {oldSize} bytes to {newSize} bytes");
                    }
                    // Add handling for other control types as needed
                }
            }

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
            Console.WriteLine($"Diagram saved to {outputPath}");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}