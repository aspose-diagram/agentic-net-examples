using System;
using System.IO;
using System.Runtime.InteropServices;
using Aspose.Diagram;
using Aspose.Diagram.ActiveXControls;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths.
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";
        string imagePath = "image.png";

        // Verify that required input files exist.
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
            // Load the Visio diagram.
            Diagram diagram = new Diagram(inputPath);

            // Iterate through pages and shapes to find an Image ActiveX control.
            foreach (Page page in diagram.Pages)
            {
                for (int i = 0; i < page.Shapes.Count; i++)
                {
                    Shape shape = page.Shapes[i];
                    if (shape.ActiveXControl != null && shape.ActiveXControl.Type == ControlType.Image)
                    {
                        // Cast to the specific ImageActiveXControl type.
                        ImageActiveXControl imgCtrl = (ImageActiveXControl)shape.ActiveXControl;
                        try
                        {
                            // Attempt to set the picture data; this may require specific permissions.
                            imgCtrl.Picture = File.ReadAllBytes(imagePath);
                        }
                        catch (COMException comEx)
                        {
                            // Handle permission-related COM exceptions.
                            Console.Error.WriteLine($"COMException while setting image for shape ID {shape.ID}: {comEx.Message}");
                        }
                        // Assuming only one image control is needed; break after handling.
                        break;
                    }
                }
            }

            // Save the modified diagram.
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Log any unexpected errors.
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}