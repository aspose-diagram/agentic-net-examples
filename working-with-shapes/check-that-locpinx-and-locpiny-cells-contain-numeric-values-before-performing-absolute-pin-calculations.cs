using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file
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
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate through all pages
                foreach (Page page in diagram.Pages)
                {
                    // Iterate through all shapes on the page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Process only group shapes
                        if (shape.Type == TypeValue.Group)
                        {
                            // Skip deleted group shapes
                            if (shape.Del == BOOL.True)
                                continue;

                            // Validate group's LocPinX and LocPinY are numeric
                            bool groupLocPinXValid = !double.IsNaN(shape.XForm.LocPinX.Value);
                            bool groupLocPinYValid = !double.IsNaN(shape.XForm.LocPinY.Value);

                            // Iterate child shapes of the group
                            foreach (Shape child in shape.Shapes)
                            {
                                // Skip deleted child shapes
                                if (child.Del == BOOL.True)
                                    continue;

                                // Validate child's LocPinX and LocPinY are numeric
                                bool childLocPinXValid = !double.IsNaN(child.XForm.LocPinX.Value);
                                bool childLocPinYValid = !double.IsNaN(child.XForm.LocPinY.Value);

                                if (groupLocPinXValid && groupLocPinYValid && childLocPinXValid && childLocPinYValid)
                                {
                                    // Calculate absolute PinX and PinY for the child shape
                                    double absolutePinX = shape.XForm.PinX.Value + child.XForm.PinX.Value - shape.XForm.LocPinX.Value;
                                    double absolutePinY = shape.XForm.PinY.Value + child.XForm.PinY.Value - shape.XForm.LocPinY.Value;

                                    // Output the calculated absolute coordinates
                                    Console.WriteLine($"Page: {page.Name}, Group Shape ID: {shape.ID}, Child Shape ID: {child.ID}");
                                    Console.WriteLine($"Absolute PinX: {absolutePinX}, Absolute PinY: {absolutePinY}");
                                }
                                else
                                {
                                    // Report non-numeric LocPin values
                                    Console.WriteLine($"Page: {page.Name}, Group Shape ID: {shape.ID}, Child Shape ID: {child.ID}");
                                    Console.WriteLine("LocPinX or LocPinY contains non-numeric values; skipping absolute pin calculation.");
                                }
                            }
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}