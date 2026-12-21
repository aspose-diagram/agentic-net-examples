using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.ActiveXControls;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file containing the Slider (treated as SpinButton) ActiveX control.
        string inputPath = "input.vsdx";
        // Output file – the diagram is saved unchanged after validation.
        string outputPath = "output.vsdx";

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram.
            Diagram diagram = new Diagram(inputPath);

            // Flag to indicate whether any validation errors were found.
            bool hasErrors = false;

            // Iterate through all pages and shapes.
            foreach (Page page in diagram.Pages)
            {
                foreach (Shape shape in page.Shapes)
                {
                    // Skip logically deleted shapes.
                    if (shape.Del == BOOL.True)
                        continue;

                    // Check if the shape hosts an ActiveX control.
                    if (shape.ActiveXControl == null)
                        continue;

                    // Retrieve the control.
                    var control = shape.ActiveXControl;

                    // The task mentions a Slider control; in Aspose.Diagram the closest type is SpinButton.
                    if (control.Type == ControlType.SpinButton)
                    {
                        // Cast to the specific SpinButton control to access its properties.
                        var spinButton = (SpinButtonActiveXControl)control;

                        // Retrieve the current position/value.
                        int position = spinButton.Position;

                        // NOTE: Aspose.Diagram's SpinButtonActiveXControl does not expose Minimum/Maximum
                        // range properties directly. As a closest alternative, we assume the valid range
                        // is non‑negative and limited by a reasonable upper bound (e.g., 1000). Adjust as needed.
                        int assumedMinimum = 0;
                        int assumedMaximum = 1000;

                        // Validate that the position lies within the assumed range.
                        if (position < assumedMinimum || position > assumedMaximum)
                        {
                            Console.Error.WriteLine($"Validation error on page {page.ID}, shape {shape.ID}: " +
                                $"Position ({position}) is outside the assumed range [{assumedMinimum}, {assumedMaximum}].");
                            hasErrors = true;
                        }
                    }
                }
            }

            // Report overall validation result.
            if (!hasErrors)
            {
                Console.WriteLine("All Slider (SpinButton) controls have values within the assumed range.");
            }

            // Save the diagram (unchanged) to the output path.
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Write any unexpected errors to the error stream.
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}