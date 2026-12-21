using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input and output file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load diagram inside a using block as required
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate through all pages
                foreach (Page page in diagram.Pages)
                {
                    // Iterate through all shapes on the page
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip logically deleted shapes
                        if (shape.Del == BOOL.True)
                            continue;

                        // Identify group shapes
                        if (shape.Type == TypeValue.Group)
                        {
                            // Iterate through child shapes of the group
                            foreach (Shape child in shape.Shapes)
                            {
                                // Skip deleted child shapes
                                if (child.Del == BOOL.True)
                                    continue;

                                // Calculate absolute PinX and PinY for the child shape
                                double absolutePinX = shape.XForm.PinX.Value + child.XForm.PinX.Value - shape.XForm.LocPinX.Value;
                                double absolutePinY = shape.XForm.PinY.Value + child.XForm.PinY.Value - shape.XForm.LocPinY.Value;

                                // Log the results to the console
                                Console.WriteLine($"Page \"{page.Name}\": Group Shape ID {shape.ID}, Child Shape ID {child.ID} - Absolute PinX: {absolutePinX}, PinY: {absolutePinY}");
                            }
                        }
                    }
                }

                // Save the diagram unchanged (optional)
                try
                {
                    diagram.Save(outputPath, SaveFileFormat.Vsdx);
                }
                catch (Exception saveEx)
                {
                    Console.Error.WriteLine($"Error saving diagram: {saveEx.Message}");
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}